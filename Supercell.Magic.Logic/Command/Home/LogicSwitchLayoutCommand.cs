namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSwitchLayoutCommand : LogicCommand
    {
        private int m_layoutType;
        private int m_layoutId;

        public LogicSwitchLayoutCommand()
        {
            // LogicSwitchLayoutCommand.
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_layoutType = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_layoutType);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_layoutId < 0 || this.m_layoutId > 11 || this.m_layoutId == 6 || this.m_layoutId == 7)
            {
                return -10;
            }

            if (this.m_layoutType != 0 && this.m_layoutType != 1)
            {
                return -20;
            }

            int villageType = level.GetVillageType();

            if (level.GetTownHallLevel(villageType) < level.GetRequiredTownHallLevelForLayout(this.m_layoutId, -1))
            {
                return -1;
            }

            if (level.IsLayoutLocked(this.m_layoutId))
            {
                return -11;
            }

            bool warLayout = this.m_layoutType == 1;

            if (warLayout && villageType == 1)
                return -12;

            if (LogicLayoutComponent.IsWarLayout(this.m_layoutId) != warLayout)
            {
                return warLayout ? -5 : -4;
            }

            if (!LogicGamePlayUtil.IsValidLayout(level, villageType, this.m_layoutId, !warLayout))
            {
                return -3;
            }

            this.ApplyLayout(level, villageType);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_LAYOUT;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        private void ApplyLayout(LogicLevel level, int villageType)
        {
            if (this.m_layoutType != 0)
            {
                if (!level.IsWarBase())
                {
                    level.SetWarBase(true);
                }

                level.SetActiveWarLayout(this.m_layoutId);
                return;
            }

            if ((villageType == 1 || level.GetCapitalDistrict() != null) && level.GetActiveLayout(villageType) == level.GetDefensiveLayout())
            {
                level.SetDefensiveLayout(this.m_layoutId);
            }

            level.SetActiveLayout(this.m_layoutId, villageType);

            LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();
                LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, false);

                gameObject.SetPositionXY(position.m_x << 9, position.m_y << 9, gameObject.GetStageLayout(this.m_layoutId, false));
            }

            LogicArrayList<LogicComponent> seasonalDefenseComponents = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            for (int i = 0; i < seasonalDefenseComponents.Size(); i++)
            {
                ((LogicSeasonalDefenseComponent) seasonalDefenseComponents[i]).RefreshState(this.m_layoutId, false);
            }

            LogicArrayList<LogicComponent> variantComponents = level.GetComponentManager().GetComponents(LogicComponentType.BUILDING_VARIANT);

            for (int i = 0; i < variantComponents.Size(); i++)
            {
                ((LogicBuildingVariantComponent) variantComponents[i]).RefreshState(this.m_layoutId, false);
            }
        }
    }
}