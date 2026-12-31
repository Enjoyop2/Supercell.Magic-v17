namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicToggleBuildingModeCommand : LogicCommand
    {
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override int Execute(LogicLevel level)
        {
            var obj = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);
            if (obj == null)
                return -1;
            if (obj.GetVillageType() != 0 || obj.IsCapitalObject())
                return -3;

            switch (obj)
            {
                case LogicDeco deco:
                    if (!deco.IsMiniLeveled())
                        return -4;
                    deco.ToggleBuildingMode();
                    break;
                case LogicObstacle obstacle:
                    if (!obstacle.IsMiniLeveled())
                        return -4;
                    obstacle.ToggleBuildingMode();
                    break;
                default:
                    return -2;
            }

            obj.GetListener()?.RefreshState();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_BUILDING_MODE;
        }
    }
}
