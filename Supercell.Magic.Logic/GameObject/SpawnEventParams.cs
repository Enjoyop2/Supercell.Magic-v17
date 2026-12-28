namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;

    /// <summary>v17.360.13 SpawnEventParams: what LogicGameObject::spawnEvent creates and where. Names follow the offsets where the binary has none.</summary>
    public class SpawnEventParams
    {
        private readonly LogicCharacterData m_data;

        private readonly int m_count;
        private readonly int m_upgLevel;

        private int m_shieldTime;
        private int m_x;
        private int m_y;
        private LogicSpecialAbilityData m_specialAbilityData;
        private int m_specialAbilityLevel;
        private int m_value44;
        private bool m_value48;
        private bool m_value49;

        public SpawnEventParams(LogicCharacterData data, int count, int upgLevel)
        {
            this.m_data = data;
            this.m_count = count;
            this.m_upgLevel = upgLevel;
        }

        public LogicCharacterData GetData()
        {
            return this.m_data;
        }

        public int GetCount()
        {
            return this.m_count;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgLevel;
        }

        public int GetShieldTime()
        {
            return this.m_shieldTime;
        }

        public void SetShieldTime(int value)
        {
            this.m_shieldTime = value;
        }

        public int GetX()
        {
            return this.m_x;
        }

        public int GetY()
        {
            return this.m_y;
        }

        public void SetPosition(int x, int y)
        {
            this.m_x = x;
            this.m_y = y;
        }

        public LogicSpecialAbilityData GetSpecialAbilityData()
        {
            return this.m_specialAbilityData;
        }

        public int GetSpecialAbilityLevel()
        {
            return this.m_specialAbilityLevel;
        }

        public void SetSpecialAbility(LogicSpecialAbilityData data, int level)
        {
            this.m_specialAbilityData = data;
            this.m_specialAbilityLevel = level;
        }

        /// <summary>How the troops are arranged around the spawner.</summary>
        public int GetValue44()
        {
            return this.m_value44;
        }

        public void SetValue44(int value)
        {
            this.m_value44 = value;
        }

        public bool GetValue48()
        {
            return this.m_value48;
        }

        public void SetValue48(bool value)
        {
            this.m_value48 = value;
        }

        public bool GetValue49()
        {
            return this.m_value49;
        }

        public void SetValue49(bool value)
        {
            this.m_value49 = value;
        }
    }
}
