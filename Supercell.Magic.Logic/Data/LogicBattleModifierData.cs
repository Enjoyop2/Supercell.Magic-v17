namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.CSV;

    public class LogicBattleModifierData : LogicData
    {
        private int m_modifierCount;

        private bool[] m_attacker;
        private bool[] m_defender;
        private LogicBuildingClassData[] m_buildingClass;
        private bool[] m_spells;
        private bool[] m_heroes;
        private int[] m_damageMultiplier;
        private int[] m_hpMultiplier;
        private int[] m_commonEquipmentLevelCap;
        private int[] m_epicEquipmentLevelCap;
        private int[] m_commonEquipmentMinusLevels;
        private int[] m_epicEquipmentMinusLevels;
        private int[] m_legendaryEquipmentMinusLevels;
        private bool[] m_guardians;

        public LogicBattleModifierData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBattleModifierData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            int count = this.m_row.GetBiggestArraySize();

            this.m_modifierCount = count;
            this.m_attacker = new bool[count];
            this.m_defender = new bool[count];
            this.m_buildingClass = new LogicBuildingClassData[count];
            this.m_spells = new bool[count];
            this.m_heroes = new bool[count];
            this.m_damageMultiplier = new int[count];
            this.m_hpMultiplier = new int[count];
            this.m_commonEquipmentLevelCap = new int[count];
            this.m_epicEquipmentLevelCap = new int[count];
            this.m_guardians = new bool[count];
            this.m_commonEquipmentMinusLevels = new int[count];
            this.m_epicEquipmentMinusLevels = new int[count];
            this.m_legendaryEquipmentMinusLevels = new int[count];

            for (int i = 0; i < count; i++)
            {
                this.m_attacker[i] = i < this.GetArraySize("Attacker") && this.GetBooleanValue("Attacker", i);
                this.m_defender[i] = i < this.GetArraySize("Defender") && this.GetBooleanValue("Defender", i);
                this.m_spells[i] = i < this.GetArraySize("Spells") && this.GetBooleanValue("Spells", i);
                this.m_heroes[i] = i < this.GetArraySize("Heroes") && this.GetBooleanValue("Heroes", i);

                if (i < this.GetArraySize("BuildingClass") && this.GetValue("BuildingClass", i).Length != 0)
                {
                    this.m_buildingClass[i] = LogicDataTables.GetBuildingClassByName(this.GetValue("BuildingClass", i), this);
                }

                this.m_guardians[i] = i < GetArraySize("Guardians") && GetBooleanValue("Guardians", i);
                this.m_commonEquipmentMinusLevels[i] = i < GetArraySize("CommonEquipmentMinusLevels") ? GetIntegerValue("CommonEquipmentMinusLevels", i) : -1;
                this.m_epicEquipmentMinusLevels[i] = i < GetArraySize("EpicEquipmentMinusLevels") ? GetIntegerValue("EpicEquipmentMinusLevels", i) : -1;
                this.m_legendaryEquipmentMinusLevels[i] = i < GetArraySize("LegendaryEquipmentMinusLevels") ? GetIntegerValue("LegendaryEquipmentMinusLevels", i) : -1;

                this.m_damageMultiplier[i] = i < this.GetArraySize("DamageMultiplier") ? this.GetIntegerValue("DamageMultiplier", i) : 0;
                this.m_hpMultiplier[i] = i < this.GetArraySize("HPMultiplier") ? this.GetIntegerValue("HPMultiplier", i) : 0;
                this.m_commonEquipmentLevelCap[i] = i < this.GetArraySize("CommonEquipmentLevelCap") ? this.GetIntegerValue("CommonEquipmentLevelCap", i) - 1 : -1;
                this.m_epicEquipmentLevelCap[i] = i < this.GetArraySize("EpicEquipmentLevelCap") ? this.GetIntegerValue("EpicEquipmentLevelCap", i) - 1 : -1;
            }
        }

        private void ApplyInternal(LogicGameObjectData data, int team, ref int damage, ref int hitpoints)
        {
            if (damage <= 0 && hitpoints == 0)
            {
                return;
            }

            for (int i = 0; i < this.m_modifierCount; i++)
            {
                bool applies = team == 0 && this.m_attacker[i] || team == 1 && this.m_defender[i];

                if (data.GetDataType() == LogicDataType.BUILDING && this.m_buildingClass[i] != null)
                {
                    LogicBuildingData buildingData = (LogicBuildingData) data;
                    applies = applies && (this.m_buildingClass[i].IsAnyBuilding() && !buildingData.IsWall() || buildingData.GetBuildingClass().IsA(this.m_buildingClass[i]));
                }
                else if (data.GetDataType() == LogicDataType.SPELL)
                {
                    applies = applies && this.m_spells[i];
                }
                else if (data.GetDataType() == LogicDataType.HERO)
                {
                    applies = applies && this.m_heroes[i];
                }
                else if (data.GetDataType() == LogicDataType.CHARACTER)
                {
                    applies = applies && this.m_guardians[i] && ((LogicCharacterData) data).IsGuardian();
                }
                else
                {
                    applies = false;
                }

                if (applies)
                {
                    if (this.m_damageMultiplier[i] != 0)
                    {
                        damage = (damage * this.m_damageMultiplier[i] + 50) / 100;
                    }

                    if (this.m_hpMultiplier[i] != 0)
                    {
                        hitpoints = (hitpoints * this.m_hpMultiplier[i] + 50) / 100;
                    }
                }
            }
        }

        public int ApplyDamage(LogicGameObjectData data, int damage)
        {
            int hitpoints = 0;
            this.ApplyInternal(data, 1, ref damage, ref hitpoints);
            return damage;
        }

        public int ApplyDamage(LogicGameObject gameObject, int damage)
        {
            int hitpoints = 0;
            int team = gameObject.GetGameObjectType() == LogicGameObjectType.SPELL ? ((LogicSpell) gameObject).GetTeam() : gameObject.GetHitpointComponent().GetTeam();

            this.ApplyInternal((LogicGameObjectData) gameObject.GetData(), team, ref damage, ref hitpoints);
            return damage;
        }

        public int ApplyHitPoints(LogicGameObjectData data, int hitpoints)
        {
            int damage = 0;
            this.ApplyInternal(data, 1, ref damage, ref hitpoints);
            return hitpoints;
        }

        public int ApplyHitPoints(LogicGameObject gameObject, int hitpoints)
        {
            int damage = 0;
            this.ApplyInternal((LogicGameObjectData) gameObject.GetData(), gameObject.GetHitpointComponent().GetTeam(), ref damage, ref hitpoints);
            return hitpoints;
        }

        public int ApplyEquipmentLevelCap(LogicCharacterItemData data, int level)
        {
            if (this.HasColumn("CommonEquipmentMinusLevels"))
            {
                int[] deductions = data.GetRarity() switch
                {
                    0 => this.m_commonEquipmentMinusLevels,
                    1 => this.m_epicEquipmentMinusLevels,
                    2 => this.m_legendaryEquipmentMinusLevels,
                    _ => null
                };
                for (int i = 0; deductions != null && i < deductions.Length; i++)
                {
                    if (deductions[i] > 0)
                        level = Supercell.Magic.Titan.Math.LogicMath.Max(0, level - deductions[i]);
                }
                return level;
            }

            int[] levelCaps = data.GetRarity() == 0 ? this.m_commonEquipmentLevelCap : data.GetRarity() == 1 ? this.m_epicEquipmentLevelCap : null;

            for (int i = 0; levelCaps != null && i < levelCaps.Length; i++)
            {
                if (levelCaps[i] >= 0 && level >= levelCaps[i])
                {
                    level = levelCaps[i];
                }
            }

            return level;
        }

        public bool GetGuardians(int index) => this.m_guardians[index];
        public int GetCommonEquipmentMinusLevels(int index) => this.m_commonEquipmentMinusLevels[index];
        public int GetEpicEquipmentMinusLevels(int index) => this.m_epicEquipmentMinusLevels[index];
        public int GetLegendaryEquipmentMinusLevels(int index) => this.m_legendaryEquipmentMinusLevels[index];
    }
}
