namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpGuardianUpgradeCommand : LogicCommand
    {
        private int m_costType;
        private int m_guardianId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_costType = stream.ReadVInt();
            this.m_guardianId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_guardianId, 106))
                this.m_guardianId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteInt(this.m_guardianId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicGuardianData guardian = LogicDataTables.GetDataById(this.m_guardianId) as LogicGuardianData;
            if (guardian == null)
                return -1;
            var manager = level?.GetGuardianManager();
            if (manager == null)
                return -2;
            return manager.SpeedUpUpgrade(guardian, this.m_costType) ? 0 : -3;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_GUARDIAN_UPGRADE;
        }
    }
}
