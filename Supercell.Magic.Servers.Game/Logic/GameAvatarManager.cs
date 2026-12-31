namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;

    using Supercell.Magic.Titan.Math;

    public static class GameAvatarManager
    {
        private static Dictionary<long, GameAvatar> m_documents;
        internal static GameDuelMatchmakingManager BuilderBase { get; private set; }

        public static void Init()
        {
            GameAvatarManager.m_documents = new Dictionary<long, GameAvatar>();
            BuilderBase = new GameDuelMatchmakingManager(m_documents);

            int[] higherIDs = ServerGame.GameDatabase.GetCounterHigherIDs();

            for (int i = 0; i < higherIDs.Length; i++)
            {
                int highId = i;

                Parallel.For(1, higherIDs[i] + 1, lowId =>
                {
                    LogicLong id = new LogicLong(highId, lowId);

                    if (ServerManager.GetDocumentSocket(ServerCore.Type, id) == ServerCore.Socket)
                    {
                        IOperationResult<string> document = ServerGame.GameDatabase.Get(id).Result;

                        if (document.Success)
                        {
                            lock (GameAvatarManager.m_documents)
                            {
                                GameAvatar gameDocument = ServerDocument.Load<GameAvatar>(document.Value);

                                WarDonationDelivery.Track(gameDocument);
                                BuilderBase.TrackReports(gameDocument);
                                GameAvatarManager.m_documents.Add(id, gameDocument);
                                GameMatchmakingManager.Enqueue(gameDocument);
                            }
                        }
                    }
                });
            }

        }
        
        public static void ExecuteServerCommandsInOfflineMode(GameAvatar document)
        {
            document.DetachAppliedCommands();
            if (document.ServerCommands.Size() != 0)
            {
                LogicLevel logicLevel = null;

                try
                {
                    for (int i = 0; i < document.ServerCommands.Size(); i++)
                    {
                        if (GameAvatar.IsPurchase(document.ServerCommands[i]) || GameAvatar.IsAdminCommand(document.ServerCommands[i]) || document.ServerCommands[i] is
                            LogicInitializeOfferStatesCommand or LogicContinueOfferPurchaseCommand or LogicOfferStateUpdatedCommand)
                            continue;
                        if (document.ServerCommands[i] is LogicWarLootAwardedCommand or LogicDonateAllianceWarUnitCommand
                            or LogicBuilderBaseDefenseLootAwardedCommand or LogicBuilderBaseScoreChangedCommand
                            or LogicSetMatchmakingTypeCommand or LogicBuyLegendShieldCommand or LogicBreakLegendShieldCommand
                            or LogicApplyCraftingTradeResultCommand or LogicApplyCollectionItemTradeResultCommand
                            or LogicSetLegendMatchmakingTimestampsCommand or LogicUpdateLeagueGroupCommand
                            or LogicUpdateLeagueGroupTimestampCommand or LogicUpdateLeagueSeasonResultCommand)
                            continue;

                        if (logicLevel == null)
                        {
                            logicLevel = new LogicGameMode().GetLevel();
                            logicLevel.SetVisitorAvatar(document.LogicClientAvatar);
                        }

                        var command = document.ServerCommands[i];
                        if (command is LogicAllianceUnitReceivedCommand && !document.DonationFits(command))
                        {
                            document.FinishDelivery(command, true);
                            document.ServerCommands.Remove(i--);
                            continue;
                        }
                        int result = command.Execute(logicLevel);
                        if (command is LogicAllianceUnitReceivedCommand && result == 0)
                            document.FinishDelivery(command, false);

                        if (result == 0)
                        {
                            if (document.CurrentSession != null && document.ServerCommands[i] is LogicChangeDefenderScoreCommand defense)
                                document.TrackOfflineDefense(defense);
                            document.ServerCommands.Remove(i--);
                        }
                    }

                    if (logicLevel != null)
                        GameAvatarManager.Save(document);
                }
                catch (Exception exception)
                {
                    Logging.Error("GameAvatarManager.executeServerCommandsInOfflineMode: server command execution in offline mode failed: " + exception);
                }
            }
        }

        public static bool TryGet(LogicLong id, out GameAvatar document)
        {
            if (ServerManager.GetDocumentSocket(ServerCore.Type, id) != ServerCore.Socket)
                throw new Exception("GameAvatarManager.get - invalid document id");
            return GameAvatarManager.m_documents.TryGetValue(id, out document);
        }

        public static GameAvatar Get(LogicLong id)
        {
            return GameAvatarManager.m_documents[id];
        }

        public static GameAvatar Create(LogicLong id)
        {
            if (ServerManager.GetDocumentSocket(ServerCore.Type, id) != ServerCore.Socket)
                throw new Exception("GameAvatarManager.create - invalid document id");

            GameAvatar document = new GameAvatar(id);
            document.LogicClientHome.GetCompressibleHomeJSON().Set(GameResourceManager.CompressedStartingHomeJSON);
            GameAvatarManager.m_documents.Add(id, document);
            Save(document);

            return document;
        }

        public static async void Save(GameAvatar document)
        {
            await ServerGame.GameDatabase.InsertOrUpdate(document.Id, ServerDocument.Save(document));
        }
    }
}