namespace Supercell.Magic.Logic.GameObject.Component
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicBuildingVariantComponent : LogicComponent
    {
        private static readonly string[] LAYOUT_KEYS = { "0", "w", "s1", "s2", "s3", "s4", "ch", "aw", "s5", "s6", "s7", "s8", "lg", "lb" };
        private readonly int[] m_variants = new int[LogicLevel.LAYOUT_COUNT];
        private readonly int?[] m_draftVariants = new int?[LogicLevel.LAYOUT_COUNT];

        public LogicBuildingVariantComponent(LogicBuilding building) : base(building) { }

        public override LogicComponentType GetComponentType() => LogicComponentType.BUILDING_VARIANT;

        // A zero draft overrides the live variant.
        public int GetVariant(int layout, bool draft) => draft ? this.m_draftVariants[layout] ?? this.m_variants[layout] : this.m_variants[layout];
        public void ClearDraft(int layout) => this.m_draftVariants[layout] = null;
        public bool HasDraft(int layout) => this.m_draftVariants[layout].HasValue;

        public void SetVariant(int id, int layout, bool draft)
        {
            if (draft)
                this.m_draftVariants[layout] = id;
            else
                this.m_variants[layout] = id;
        }

        private LogicBuildingVariantData m_activeVariant;

        public LogicBuildingVariantData GetActiveVariant() => this.m_activeVariant;

        private bool IsValidForBuilding(LogicBuildingVariantData data)
        {
            var building = (LogicBuilding) this.m_parent;
            return data != null && !data.IsDeprecated() && data.GetBuilding() == building.GetBuildingData() &&
                   building.GetUpgradeLevel() >= data.GetMinBuildingLevel() &&
                   (data.GetMaxBuildingLevel() <= 0 || building.GetUpgradeLevel() <= data.GetMaxBuildingLevel());
        }

        internal LogicBuildingVariantData GetVariantData(int layout, bool draft)
        {
            var data = LogicDataTables.GetDataById(this.GetVariant(layout, draft)) as LogicBuildingVariantData;
            var level = this.m_parent.GetLevel();
            if (!this.IsValidForBuilding(data) || !level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("EnableBuildingVariants", true))
                return null;
            var required = data.GetRequiredCharacter();
            var owner = level.GetHomeOwnerAvatar();
            if (required != null && (owner == null || !owner.IsNpcAvatar() && owner.GetUnitUpgradeLevel(required) < data.GetRequiredCharacterLevel() - 1))
                return null;
            return data;
        }

        public override void LoadingFinished()
        {
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (this.m_variants[i] != 0 && !this.IsValidForBuilding(LogicDataTables.GetDataById(this.m_variants[i]) as LogicBuildingVariantData))
                    this.m_variants[i] = 0;
                if (this.m_draftVariants[i] is int id && id != 0 && !this.IsValidForBuilding(LogicDataTables.GetDataById(id) as LogicBuildingVariantData))
                    this.ClearDraft(i);
            }
            this.RefreshState(this.m_parent.GetLevel().GetLayoutIndex(this.m_parent.GetVillageType()), false);
        }

        public void RefreshState(int layout, bool draft)
        {
            var next = this.GetVariantData(layout, draft);
            var abilities = this.m_parent.GetSpecialAbilityComponent();
            if (this.m_activeVariant != null && this.m_activeVariant != next && abilities != null)
            {
                for (int i = 0; i < this.m_activeVariant.GetArraySize("SpecialAbilities"); i++)
                {
                    var ability = this.m_activeVariant.GetSpecialAbility(i);
                    if (ability != null && abilities.GetSpecialAbility(ability) is LogicSpecialAbility previous)
                    {
                        previous.SetActivatedFromGameSystem(false);
                        abilities.RemoveSpecialAbility(ability);
                    }
                }
            }
            this.m_activeVariant = null;
            if (next == null)
                return;
            if (abilities == null)
            {
                abilities = new LogicSpecialAbilityComponent(this.m_parent);
                this.m_parent.AddComponent(abilities);
            }
            for (int i = 0; i < next.GetArraySize("SpecialAbilities"); i++)
            {
                var ability = next.GetSpecialAbility(i);
                if (ability == null)
                    continue;
                if (abilities.GetSpecialAbility(ability) == null)
                    abilities.AddSpecialAbility(ability, next.GetSpecialAbilitiesLevel(i));
                abilities.GetSpecialAbility(ability)?.SetActivatedFromGameSystem(true);
            }
            this.m_activeVariant = next;
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            var variants = new LogicJSONObject();
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (this.m_parent.GetLevel().IsLayoutLocked(i))
                    continue;
                if (this.m_variants[i] != 0)
                    variants.Put(LAYOUT_KEYS[i], new LogicJSONNumber(this.m_variants[i]));
                if (this.m_draftVariants[i] is int draft)
                    variants.Put(LAYOUT_KEYS[i] + "d", new LogicJSONNumber(draft));
            }
            if (variants.GetObjectCount() > 0)
                jsonObject.Put("building_variant", variants);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            var variants = jsonObject.GetJSONObject("building_variant");
            if (variants == null)
                return;
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                int live = variants.GetJSONNumber(LAYOUT_KEYS[i])?.GetIntValue() ?? 0;
                if (live != 0 && LogicDataTables.GetDataById(live) is LogicBuildingVariantData)
                    this.m_variants[i] = live;
                if (variants.GetJSONNumber(LAYOUT_KEYS[i] + "d")?.GetIntValue() is int draft &&
                    (draft == 0 || LogicDataTables.GetDataById(draft) is LogicBuildingVariantData))
                    this.m_draftVariants[i] = draft;
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_variants[layoutId] == 0)
                return;
            var variants = new LogicJSONObject();
            variants.Put("0", new LogicJSONNumber(this.m_variants[layoutId]));
            jsonObject.Put("building_variant", variants);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            int id = jsonObject.GetJSONObject("building_variant")?.GetJSONNumber("0")?.GetIntValue() ?? 0;
            if (id != 0 && LogicDataTables.GetDataById(id) is LogicBuildingVariantData)
                Array.Fill(this.m_variants, id);
        }
    }
}
