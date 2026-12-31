namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicCancelGuardianUpgradeCommand : LogicCommand
    {
        private int m_guardianId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_guardianId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_guardianId, 106))
                this.m_guardianId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_guardianId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicGuardianData guardian = LogicDataTables.GetDataById(this.m_guardianId) as LogicGuardianData;
            if (guardian == null)
                return -2;
            var manager = level?.GetGuardianManager();
            if (manager == null)
                return -1;
            if (!manager.IsUpgrading(guardian))
                return -3;

            manager.CancelUpgrade(guardian);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CANCEL_GUARDIAN_UPGRADE;
        }
    }
}
