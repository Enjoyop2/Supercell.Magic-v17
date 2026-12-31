namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;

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
        private int m_spawnPattern;
        private int m_distance;
        private bool m_forceAttackerTeam;
        private bool m_assignPetToClosestHero;

        public SpawnEventParams(LogicCharacterData data, int count, int upgLevel)
        {
            this.m_data = data;
            this.m_count = count;
            this.m_upgLevel = upgLevel;
            this.m_distance = -1;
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

        public int GetSpawnPattern()
        {
            return this.m_spawnPattern;
        }

        public void SetSpawnPattern(int value)
        {
            this.m_spawnPattern = value;
        }

        public int GetDistance()
        {
            return this.m_distance;
        }

        public void SetDistance(int value)
        {
            this.m_distance = value;
        }

        public bool IsForceAttackerTeam()
        {
            return this.m_forceAttackerTeam;
        }

        public void SetForceAttackerTeam(bool value)
        {
            this.m_forceAttackerTeam = value;
        }

        public bool IsAssignPetToClosestHero()
        {
            return this.m_assignPetToClosestHero;
        }

        public void SetAssignPetToClosestHero(bool value)
        {
            this.m_assignPetToClosestHero = value;
        }
    }
}
