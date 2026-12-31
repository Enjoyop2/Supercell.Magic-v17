namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LogicJoinAllianceCommand : LogicServerCommand
    {
        private LogicLong m_allianceId;
        private LogicTask m_allianceGamesTask;

        private string m_allianceName;

        private int m_allianceBadgeId;
        private int m_allianceExpLevel;
        private int m_allianceGamesTaskProgress;
        private int m_allianceGamesTaskExpirationTime;

        private bool m_allianceCreate;
        private bool m_allianceLeader;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceGamesTask = null;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadString(900000);
            this.m_allianceBadgeId = stream.ReadInt();
            this.m_allianceCreate = stream.ReadBoolean();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_allianceLeader = stream.ReadBoolean();

            if (stream.ReadBoolean())
            {
                this.m_allianceGamesTask = new LogicTask();
                this.m_allianceGamesTask.Decode(stream);
                this.m_allianceGamesTaskProgress = stream.ReadInt();
                this.m_allianceGamesTaskExpirationTime = stream.ReadInt();
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_allianceId);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeId);
            encoder.WriteBoolean(this.m_allianceCreate);
            encoder.WriteInt(this.m_allianceExpLevel);
            encoder.WriteBoolean(this.m_allianceLeader);

            encoder.WriteBoolean(this.m_allianceGamesTask != null);

            if (this.m_allianceGamesTask != null)
            {
                this.m_allianceGamesTask.Encode(encoder);
                encoder.WriteInt(this.m_allianceGamesTaskProgress);
                encoder.WriteInt(this.m_allianceGamesTaskExpirationTime);
            }

            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null)
            {
                if (this.m_allianceCreate)
                {
                    LogicGlobals globals = LogicDataTables.GetGlobals();
                    LogicResourceData resource = globals.GetAllianceCreateResourceData();

                    int removeCount = LogicMath.Min(globals.GetAllianceCreateCost(), playerAvatar.GetResourceCap(resource));

                    playerAvatar.CommodityCountChangeHelper(0, resource, -removeCount);
                }

                playerAvatar.SetAllianceId(this.m_allianceId.Clone());
                playerAvatar.SetAllianceName(this.m_allianceName);
                playerAvatar.SetAllianceBadgeInfo(this.m_allianceBadgeId);
                playerAvatar.SetAllianceExpLevel(this.m_allianceExpLevel);
                playerAvatar.SetAllianceRole(this.m_allianceLeader || this.m_allianceCreate ? LogicAvatarAllianceRole.LEADER : LogicAvatarAllianceRole.MEMBER);
                playerAvatar.SetAllianceGamesTask(this.m_allianceGamesTask);

                if (playerAvatar.GetAllianceGamesTaskProgress() != null)
                {
                    playerAvatar.GetAllianceGamesTaskProgress().SetExpirationTime(this.m_allianceGamesTaskExpirationTime);
                    playerAvatar.GetAllianceGamesTaskProgress().SetProgress(this.m_allianceGamesTaskProgress);
                }

                playerAvatar.GetChangeListener().AllianceJoined(playerAvatar.GetAllianceId(), this.m_allianceName, this.m_allianceBadgeId, this.m_allianceExpLevel,
                                                                playerAvatar.GetAllianceRole());

                LogicGameListener gameListener = level.GetGameListener();

                if (gameListener != null)
                {
                    if (this.m_allianceCreate)
                    {
                        gameListener.AllianceCreated();
                    }
                    else
                    {
                        gameListener.AllianceJoined();
                    }
                }

                level.GetOfferManager().RefreshStatus();
                level.GetActionsTracker().RefreshStatus();
                playerAvatar.SetVariableByName("ClanChatRulesVersion", 0);
                playerAvatar.SetVariableByName("ClanChatRulesVersionTimestamp", 0);

                return 0;
            }

            this.m_allianceGamesTask = null;
            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.JOIN_ALLIANCE;
        }

        public void SetAllianceData(LogicLong allianceId, string allianceName, int allianceBadgeId, int allianceExpLevel, bool isNewAlliance)
        {
            this.m_allianceId = allianceId;
            this.m_allianceName = allianceName;
            this.m_allianceBadgeId = allianceBadgeId;
            this.m_allianceExpLevel = allianceExpLevel;
            this.m_allianceCreate = isNewAlliance;
        }

        public void SetAllianceGamesTask(LogicTask task) => this.m_allianceGamesTask = task;

        public void SetAllianceGamesTaskProgress(int progress) => this.m_allianceGamesTaskProgress = progress;

        public void SetAllianceGamesTaskExpirationTime(int time) => this.m_allianceGamesTaskExpirationTime = time;

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }
    }
}