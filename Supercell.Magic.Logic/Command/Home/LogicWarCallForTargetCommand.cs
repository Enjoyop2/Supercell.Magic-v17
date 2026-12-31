namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicWarCallForTargetCommand : LogicCommand
    {
        private LogicLong m_id;
        private bool m_cancelReservation;

        public override void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();
            this.m_cancelReservation = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_id);
            encoder.WriteBoolean(this.m_cancelReservation);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_CALL_FOR_TARGET;
        }

        public override int Execute(LogicLevel level)
        {
            if (!LogicDataTables.GetGlobals().IsWarToolsEnabled())
            {
                return -3;
            }

            level.GetGameListener().WarTargetCalled(this.m_id, this.m_cancelReservation);
            return 0;
        }
    }
}
