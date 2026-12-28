namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicRemoveAllEditModeCommand : LogicCommand
    {
        private int m_stage;
        private int m_layoutId;

        public LogicRemoveAllEditModeCommand()
        {
            // LogicRemoveAllEditModeCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_stage = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_ALL_EDIT_MODE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicRemoveAllEditModeCommand::execute (0x1008AA200)
            if (this.m_layoutId < 0 || this.m_layoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -1;
            }

            switch (this.m_layoutId)
            {
                case 6: return -2;
                case 7: return -3;
                case 12: return -4;
            }

            if (!level.IsStageUnlocked(level.GetVillageType(), this.m_stage))
            {
                return -5;
            }

            LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();
                LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, true);

                if (gameObject is LogicBuilding building && building.IsLocked() || gameObject is LogicObstacle obstacle && !obstacle.IsShoveled() ||
                    gameObject.GetStageLayout(this.m_layoutId, true) != this.m_stage || position.m_x < 0 || position.m_y < 0)
                {
                    continue;
                }

                gameObject.SetPositionLayoutXY(-1, -1, 0, this.m_layoutId, true);
            }

            return 0;
        }
    }
}
