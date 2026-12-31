namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicRemoveTroopVillage2Command : LogicCommand
    {
        private int m_gameObjectId;

        public LogicRemoveTroopVillage2Command()
        {
            // LogicRemoveTroopVillage2Command.
        }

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

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_TROOP_VILLAGE2;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_gameObjectId = 0;
        }

        public override int Execute(LogicLevel level)
        {
                        if (this.m_gameObjectId < 1)
                        {
                            return -1;
                        }

                        if (level.GetVillageType() != 1)
                        {
                            return -2;
                        }

                        if (!(level.GetGameObjectManagerAt(1).GetGameObjectByID(this.m_gameObjectId) is LogicBuilding building))
                        {
                            return -3;
                        }

                        LogicVillage2UnitComponent component = building.GetVillage2UnitComponent();

                        if (component == null)
                        {
                            return -4;
                        }

                        component.SetUnitType(null);
                        return 0;
        }
    }
}