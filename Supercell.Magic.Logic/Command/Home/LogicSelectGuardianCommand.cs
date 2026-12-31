namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSelectGuardianCommand : LogicCommand
    {
        private int m_buildingId;
        private int m_guardianId;
        private bool m_draft;
        private int m_layoutId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_buildingId = stream.ReadVInt();
            this.m_guardianId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_guardianId, 106))
                this.m_guardianId = 0;
            this.m_draft = stream.ReadBoolean();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_buildingId);
            encoder.WriteInt(this.m_guardianId);
            encoder.WriteBoolean(this.m_draft);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.IsInHomeState())
                return -3;
            var building = level.GetGameObjectManager().GetGameObjectByID(this.m_buildingId);
            if (building == null)
                return -1;
            var component = level?.GetGuardianComponent(building);
            if (component == null)
                return -2;
            var manager = level.GetGuardianManager();
            if (manager == null)
                return -4;
            var guardian = LogicDataTables.GetDataById(this.m_guardianId) as LogicGuardianData;
            if (!manager.HasGuardian(guardian))
                return -5;

            component.SetGuardian(guardian, this.m_layoutId, this.m_draft);
            building.GetListener()?.RefreshState();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_GUARDIAN;
        }
    }
}
