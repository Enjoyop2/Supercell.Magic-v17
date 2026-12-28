namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicRotateBuildingCommand : LogicCommand
    {
        private bool m_updateListener;
        private int m_angle;
        private int m_layout;
        private int m_baseLayout;
        private bool m_draftLayout;
        private int m_gameObjectId;
        private bool m_baseDraftLayout;

        public LogicRotateBuildingCommand()
        {
            // LogicRotateBuildingCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_updateListener = stream.ReadBoolean();
            this.m_angle = stream.ReadVInt();
            this.m_layout = stream.ReadVInt();
            this.m_baseLayout = stream.ReadVInt();
            this.m_draftLayout = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_baseDraftLayout = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_updateListener);
            encoder.WriteVInt(this.m_angle);
            encoder.WriteVInt(this.m_layout);
            encoder.WriteVInt(this.m_baseLayout);
            encoder.WriteBoolean(this.m_draftLayout);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteBoolean(this.m_baseDraftLayout);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ROTATE_BUILDING;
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
            // v17.360.13 LogicRotateBuildingCommand::execute
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -1;
            }

            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicBuilding building = (LogicBuilding) gameObject;
                LogicCombatComponent combatComponent = building.GetCombatComponent(false);

                if (combatComponent == null || combatComponent.GetAttackerItemData().GetTargetingConeAngle() == 0)
                {
                    return -1;
                }

                int currentAngle = combatComponent.GetAimAngle(this.m_layout, this.m_draftLayout);
                int rotateStep = building.GetBuildingData().GetAimRotateStep();

                if (this.m_baseLayout != -1)
                {
                    combatComponent.ToggleAimAngle(combatComponent.GetAimAngle(this.m_baseLayout, this.m_baseDraftLayout) - currentAngle, this.m_layout, this.m_draftLayout);
                }
                else if (this.m_angle < 0)
                {
                    combatComponent.ToggleAimAngle(rotateStep, this.m_layout, this.m_draftLayout);
                }
                else
                {
                    if (rotateStep > 0 && this.m_angle % rotateStep != 0)
                    {
                        return -10;
                    }

                    combatComponent.ToggleAimAngle(this.m_angle - currentAngle, this.m_layout, this.m_draftLayout);
                }

                return 0;
            }

            if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
            {
                LogicTrap trap = (LogicTrap) gameObject;
                int directionCount = trap.GetTrapData().GetDirectionCount();

                if (directionCount < 1)
                {
                    return -21;
                }

                if (this.m_baseLayout != -1)
                {
                    trap.SetDirection(this.m_layout, this.m_draftLayout, trap.GetDirection(this.m_baseLayout, this.m_baseDraftLayout));
                }
                else if (this.m_angle < 0)
                {
                    trap.ToggleDirection(this.m_layout, this.m_draftLayout);
                }
                else
                {
                    if (this.m_angle >= directionCount)
                    {
                        return -22;
                    }

                    trap.SetDirection(this.m_layout, this.m_draftLayout, this.m_angle);
                }

                return 0;
            }

            return -1;
        }
    }
}