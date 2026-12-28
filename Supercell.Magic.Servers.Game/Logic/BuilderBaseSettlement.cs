namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Data.Common;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.DataStream;

    internal static class BuilderBaseSettlement
    {
        internal static bool Commit(GameAvatar attacker, GameAvatar defender, GameBuilderBaseAttackState match, BuilderBaseResultMessage result)
        {
            int attackingLeague = match.PlayerAvatar.GetBuilderBaseTrophies();
            int defendingLeague = match.HomeOwnerAvatar.GetBuilderBaseTrophies();
            int gain = BuilderBaseRewards.TrophyGain(match.PlayerAvatar.GetVillage2TownHallLevel(), result.Stars, result.Destruction);
            int previous = defender.LogicClientAvatar.GetBuilderBaseTrophies();
            int loss = Math.Min(previous, BuilderBaseRewards.TrophyLoss(defendingLeague, gain));
            int gold = BuilderBaseRewards.AttackGold(attackingLeague, result.Stars);
            int elixir = BuilderBaseRewards.DefenseElixir(defendingLeague, result.Stars);

            var attack = BuilderBaseRewards.Report(false, match.HomeOwnerAvatar, gain, gold, result.BattleLog);
            var defense = BuilderBaseRewards.Report(true, match.PlayerAvatar, -loss, elixir, result.DefenderBattleLog);
            var original = attacker.LogicClientAvatar;
            var credited = CreditAttack(attacker, attackingLeague, result.Stars);
            credited.SetBuilderBaseTrophies(original.GetBuilderBaseTrophies() + gain);

            // A reconnect can advance or replace the task before this battle settles.
            var progress = credited.GetAllianceGamesTaskProgress();
            if (credited.GetAllianceGamesTask() is { } task && task.InstanceId == result.GamesTaskId &&
                match.PlayerAvatar.GetAllianceGamesTask()?.InstanceId == result.GamesTaskId &&
                progress.GetProgress() == match.PlayerAvatar.GetAllianceGamesTaskProgress().GetProgress() &&
                result.GamesTaskProgress >= 0 && result.GamesTaskProgress <= task.Quantity)
                progress.SetProgress(result.GamesTaskProgress);

            foreach (var selection in result.ArmySelections)
            {
                if (selection.Type == 12 && selection.Data?.GetDataType() == LogicDataType.BB_UNIT_SLOT)
                    credited.SetBuilderBaseChangedUnitSlot(selection.Data, selection.Count);
                else if (selection.Type == 5 && selection.Data == LogicDataTables.GetBuilderBaseHeroSlot())
                    credited.SetSelectedBuilderBaseHero(LogicDataTables.GetDataById(selection.Count, LogicDataType.HERO) as LogicHeroData);
            }

            // Absolute scores start at the current balances. Other defenses may have
            // settled since this attack began, even while both players were fighting.
            long previousAttack = attacker.LastBuilderBaseAttackId;
            attacker.LastBuilderBaseAttackId = match.BattleId;
            attacker.LogicClientAvatar = credited;
            defender.LogicClientAvatar.SetBuilderBaseTrophies(previous - loss);
            attacker.QueueServerCommand(BuilderBaseRewards.Score(credited.GetBuilderBaseTrophies()));
            defender.QueueServerCommand(BuilderBaseRewards.Score(previous - loss));
            attacker.PendingBuilderBaseReports.Add((attack, 0));
            defender.PendingBuilderBaseReports.Add((defense, elixir));

            bool saved = false;
            try
            {
                // Bound lock waits so a blocked settlement can be retried by the match loop.
                using var connection = DatabaseStorage.OpenConnection(shortTimeout: true);
                using var write = connection.CreateCommand();
                using var transaction = connection.BeginWrite();
                write.Transaction = transaction;
                write.CommandText = @"INSERT INTO documents(bucket,doc_key,id_hi,id_lo,json)
                    VALUES('magic-players',@key,@hi,@lo,@json)
                    ON CONFLICT(bucket,doc_key) DO UPDATE SET json=excluded.json,cas=documents.cas+1";
                foreach (var player in new[] { attacker, defender })
                {
                    write.Parameters.Clear();
                    write.Bind("@key", ServerGame.GameDatabase.BuildKeyName(player.Id));
                    write.Bind("@hi", player.Id.GetHigherInt());
                    write.Bind("@lo", player.Id.GetLowerInt());
                    write.Bind("@json", ServerDocument.Save(player));
                    write.ExecuteNonQuery();
                }
                transaction.Commit();
                saved = true;
                return true;
            }
            catch (DbException exception)
            {
                Logging.Warning("Builder Base settlement failed: " + exception.Message);
                return false;
            }
            finally
            {
                if (!saved)
                {
                    attacker.LastBuilderBaseAttackId = previousAttack;
                    attacker.LogicClientAvatar = original;
                    defender.LogicClientAvatar.SetBuilderBaseTrophies(previous);
                    foreach (var player in new[] { attacker, defender })
                    {
                        player.ServerCommands.Remove(player.ServerCommands.Size() - 1);
                        player.PendingBuilderBaseReports.RemoveAt(player.PendingBuilderBaseReports.Count - 1);
                    }
                }
            }
        }

        private static LogicClientAvatar CreditAttack(GameAvatar player, int trophies, int stars)
        {
            // The combat avatar has spent troops and belongs to the defender's map.
            // Run the native delivery against a detached copy of the attacker's home.
            var copy = ServerDocument.Load<GameDocument>(ServerDocument.Save(player));
            var home = copy.LogicClientHome;
            home.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            home.GetEventsJSON().Set(ResourceManager.SERVER_SAVE_FILE_CALENDAR);
            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

            var stream = new ByteStream(4096);
            player.LogicClientAvatar.Encode(stream);
            stream.ResetOffset();
            var temporary = new LogicClientAvatar();
            temporary.Decode(stream);
            var mode = new LogicGameMode();
            try
            {
                temporary.SetChangeListener(new ServerTimeAvatarChangeListener(mode));
                mode.LoadHomeState(home, temporary, 0, -1, TimeUtil.GetTimestamp(), 0, 0);
                temporary.SetChangeListener(new BuilderBaseRewardListener(copy.LogicClientAvatar, mode.GetCurrentTime()));
                BuilderBaseRewards.AttackLoot(trophies, stars).Deliver(mode.GetLevel(), new LogicDeliveryResult());
                return copy.LogicClientAvatar;
            }
            finally
            {
                mode.Destruct();
            }
        }
    }
}
