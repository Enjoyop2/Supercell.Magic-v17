namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSelectWeaponModeCommand : LogicCommand
    {
        private int m_gameObjectId;
        private int m_layout;
        private int m_weaponMode;
        private bool m_draftMode;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_layout = stream.ReadVInt();
            this.m_weaponMode = stream.ReadVInt();
            this.m_draftMode = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_layout);
            encoder.WriteVInt(this.m_weaponMode);
            encoder.WriteBoolean(this.m_draftMode);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_WEAPON_MODE;
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_layout >= LogicLevel.LAYOUT_COUNT)
            {
                return -4;
            }

            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -1;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (building.GetBuildingData().GetGearUpBuildingData() != null && building.GetGearLevel() == 0)
            {
                return -95;
            }

            if (this.m_weaponMode < 0 || this.m_weaponMode > building.GetUpgradeLevel())
            {
                return -2;
            }

            if (building.GetWeaponMode(this.m_layout, this.m_draftMode) < 1)
            {
                return -3;
            }

            building.SetWeaponMode(this.m_weaponMode, this.m_layout, this.m_draftMode);
            building.GetListener().RefreshState();

            return 0;
        }
    }
}
