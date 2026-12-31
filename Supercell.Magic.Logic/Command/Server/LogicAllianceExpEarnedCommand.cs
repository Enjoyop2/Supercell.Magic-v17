namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAllianceExpEarnedCommand : LogicServerCommand
    {
        private int m_value24;
        private int m_value28;
        private int m_allianceExpLevel;
        private bool m_callListener;

        public LogicAllianceExpEarnedCommand()
        {
            // LogicAllianceExpEarnedCommand.
        }

        public LogicAllianceExpEarnedCommand(int expLevel)
        {
            this.m_allianceExpLevel = expLevel;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_value24 = stream.ReadInt();
            this.m_value28 = stream.ReadInt();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_callListener = stream.ReadBoolean();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_value24);
            encoder.WriteInt(this.m_value28);
            encoder.WriteInt(this.m_allianceExpLevel);
            encoder.WriteBoolean(this.m_callListener);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null && playerAvatar.IsInAlliance())
            {
                playerAvatar.SetAllianceExpLevel(this.m_allianceExpLevel);

                if (this.m_callListener)
                {
                    playerAvatar.GetChangeListener().AllianceLevelChanged(this.m_allianceExpLevel);
                }

                level.GetGameListener().AllianceExpEarned(this.m_value24, this.m_value28, this.m_allianceExpLevel, this.m_callListener);
                return 0;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_EXP_EARNED;
        }
    }
}