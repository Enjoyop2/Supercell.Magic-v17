namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSetLayoutStateCommand : LogicCommand
    {
        private int m_layoutId;
        private int m_state;

        private bool m_updateListener;

        public override void Decode(ByteStream stream)
        {
            this.m_layoutId = stream.ReadInt();
            this.m_state = stream.ReadInt();
            this.m_updateListener = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_layoutId);
            encoder.WriteInt(this.m_state);
            encoder.WriteBoolean(this.m_updateListener);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_LAYOUT_STATE;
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
            if ((uint) this.m_layoutId > 13)
            {
                return -13;
            }

            if (this.m_state != 0 && this.m_state != 1)
            {
                return -14;
            }

            switch (this.m_layoutId)
            {
                case 6: return -10;
                case 7: return -11;
                case 12: return -21;
                case 13: return -22;
            }

            if (level.IsLayoutLocked(this.m_layoutId))
            {
                return -12;
            }

            if (this.m_state == 0)
            {
                LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

                for (int i = 0; i < layoutComponents.Size(); i++)
                {
                    layoutComponents[i].GetParent().SetPositionLayoutXY(-1, -1, this.m_layoutId, true);
                }

                LogicArrayList<LogicComponent> seasonalDefenseComponents = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

                for (int i = 0; i < seasonalDefenseComponents.Size(); i++)
                {
                    ((LogicSeasonalDefenseComponent) seasonalDefenseComponents[i]).RefreshState(this.m_layoutId, false);
                }

                LogicArrayList<LogicComponent> variantComponents = level.GetComponentManager().GetComponents(LogicComponentType.BUILDING_VARIANT);

                for (int i = 0; i < variantComponents.Size(); i++)
                {
                    LogicBuildingVariantComponent variantComponent = (LogicBuildingVariantComponent) variantComponents[i];

                    variantComponent.ClearDraft(this.m_layoutId);
                    variantComponent.RefreshState(this.m_layoutId, false);
                }
            }

            level.SetLayoutState(this.m_layoutId, level.GetVillageType(), this.m_state);
            return 0;
        }
    }
}