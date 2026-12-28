namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Brings the current state of the Clan Capital.</summary>
    public sealed class LogicUpdateCapitalInfoCommand : LogicServerCommand
    {
        private CapitalLoadingContext m_context;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_context = null;

            if (stream.ReadBoolean())
            {
                this.m_context = new CapitalLoadingContext();
                this.m_context.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_context != null);
            this.m_context?.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_CAPITAL_INFO;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpdateCapitalInfoCommand::execute (0x1009A5BA4)
            if (this.m_context == null)
            {
                return -1;
            }

            if (level == null)
            {
                return -2;
            }

            AllianceCapitalInfo capitalInfo = this.m_context.GetCapitalInfo();

            if (capitalInfo == null)
            {
                return -3;
            }

            level.ApplyContext(this.m_context.Clone());
            level.GetGameListener()?.Slot1928(capitalInfo);
            return 0;
        }
    }
}
