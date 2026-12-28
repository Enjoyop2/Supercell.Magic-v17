namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>Somebody of the clan wants to attack a target of the war.</summary>
    public sealed class LogicWarCallForTargetCommand : LogicCommand
    {
        private LogicLong m_id;
        private bool m_value40;

        public override void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();
            this.m_value40 = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_id);
            encoder.WriteBoolean(this.m_value40);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_CALL_FOR_TARGET;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicWarCallForTargetCommand::execute (0x10095F29C)
            if (!LogicDataTables.GetGlobals().IsWarToolsEnabled())
            {
                return -3;
            }

            level.GetGameListener().Slot1280(this.m_id, this.m_value40);
            return 0;
        }
    }
}
