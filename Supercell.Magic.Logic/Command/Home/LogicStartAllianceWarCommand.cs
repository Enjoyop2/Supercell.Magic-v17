namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicStartAllianceWarCommand : LogicCommand
    {
        private const int MAX_PLAYER_IDS = 50;

        private LogicArrayList<LogicLong> m_excludedPlayerIds;
        private LogicArrayList<LogicLong> m_includedPlayerIds;

        public LogicStartAllianceWarCommand()
        {
            this.m_excludedPlayerIds = new LogicArrayList<LogicLong>();
            this.m_includedPlayerIds = new LogicArrayList<LogicLong>();
        }

        internal static LogicArrayList<LogicLong> DecodePlayerIds(ByteStream stream, string tooHighMessage)
        {
            int count = stream.ReadInt();

            if (count > LogicStartAllianceWarCommand.MAX_PLAYER_IDS)
            {
                Debugger.Error(string.Format(tooHighMessage, count));
            }

            LogicArrayList<LogicLong> playerIds = new LogicArrayList<LogicLong>();

            for (int i = 0; i < count; i++)
            {
                playerIds.Add(stream.ReadLong());
            }

            return playerIds;
        }

        internal static void EncodePlayerIds(ChecksumEncoder encoder, LogicArrayList<LogicLong> playerIds)
        {
            encoder.WriteInt(playerIds.Size());

            for (int i = 0; i < playerIds.Size(); i++)
            {
                encoder.WriteLong(playerIds[i]);
            }
        }

        internal static bool HasTooManyPlayerIds(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
            return excludedPlayerIds.Size() > LogicDataTables.GetGlobals().GetWarMaxExcludeMembers() ||
                   includedPlayerIds.Size() > LogicStartAllianceWarCommand.MAX_PLAYER_IDS;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_excludedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of excluded players ({0}) is too high.");
            this.m_includedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of included players ({0}) is too high.");
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            LogicStartAllianceWarCommand.EncodePlayerIds(encoder, this.m_excludedPlayerIds);
            LogicStartAllianceWarCommand.EncodePlayerIds(encoder, this.m_includedPlayerIds);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_ALLIANCE_WAR;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_excludedPlayerIds = null;
            this.m_includedPlayerIds = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (LogicStartAllianceWarCommand.HasTooManyPlayerIds(this.m_excludedPlayerIds, this.m_includedPlayerIds))
            {
                return -1;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (!homeOwnerAvatar.IsInAlliance())
            {
                return -2;
            }

            if (homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.LEADER && homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.CO_LEADER)
            {
                return -3;
            }

            homeOwnerAvatar.GetChangeListener().StartWar(this.m_excludedPlayerIds, this.m_includedPlayerIds);
            return 0;
        }
    }
}