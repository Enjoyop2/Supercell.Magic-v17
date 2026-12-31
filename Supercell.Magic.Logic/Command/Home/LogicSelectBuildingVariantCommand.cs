namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSelectBuildingVariantCommand : LogicCommand
    {
        private bool m_draft;
        private int m_buildingId;
        private int m_variantId;
        private int m_layoutId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_draft = stream.ReadBoolean();
            this.m_buildingId = stream.ReadVInt();
            this.m_variantId = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_draft);
            encoder.WriteVInt(this.m_buildingId);
            encoder.WriteVInt(this.m_variantId);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("EnableBuildingVariants", true))
                return -1;
            int layout = this.m_layoutId;
            if ((uint) layout > 13)
                return -2;
            if (layout is 6 or 7 or 12 or 13)
                return -10;
            if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_buildingId) is LogicBuilding building))
                return -3;

            if (this.m_variantId != 0)
            {
                var variant = LogicDataTables.GetDataById(this.m_variantId) as LogicBuildingVariantData;
                if (variant == null)
                    return -4;
                if (variant.IsDeprecated())
                    return -5;
                if (variant.GetBuilding() == null || variant.GetBuilding() != building.GetBuildingData())
                    return -6;
                int upgradeLevel = building.GetUpgradeLevel();
                if (upgradeLevel < variant.GetMinBuildingLevel())
                    return -7;
                if (variant.GetMaxBuildingLevel() > 0 && upgradeLevel > variant.GetMaxBuildingLevel())
                    return -8;
                var required = variant.GetRequiredCharacter();
                var player = level.GetPlayerAvatar();
                if (required != null && (player == null || player.GetUnitUpgradeLevel(required) < variant.GetRequiredCharacterLevel() - 1))
                    return -9;
            }

            var component = this.m_variantId == 0 ? building.GetBuildingVariantComponent() : building.GetOrCreateBuildingVariantComponent();
            component?.SetVariant(this.m_variantId, layout, this.m_draft);
            component?.RefreshState(layout, this.m_draft);
            building.GetListener()?.RefreshState();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_BUILDING_VARIANT;
        }
    }
}
