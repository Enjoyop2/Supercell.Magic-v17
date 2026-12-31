namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicGuardianData : LogicData
    {
        private LogicUpgradeData m_upgradeData;
        private LogicSkinData m_displaySkin;
        private LogicCharacterData[][] m_characterDatas;
        private int[][] m_characterLevels;
        private int[][] m_spawnAmounts;

        public LogicGuardianData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_upgradeData = (LogicUpgradeData) LogicDataTables.GetTable(LogicDataType.UPGRADE_DATA).GetDataByName(this.GetValue("UpgradeData", 0), this);
            this.m_displaySkin = (LogicSkinData) LogicDataTables.GetTable(LogicDataType.SKIN).GetDataByName(this.GetValue("DisplaySkin", 0), this);

            int count = this.m_row.GetBiggestArraySize();
            this.m_characterDatas = new LogicCharacterData[count][];
            this.m_characterLevels = new int[count][];
            this.m_spawnAmounts = new int[count][];
            for (int i = 0; i < count; i++)
            {
                string[] characters = this.GetClampedValue("CharacterDatas", i).Split(';', StringSplitOptions.RemoveEmptyEntries);
                string[] levels = this.GetClampedValue("CharacterLevels", i).Split(';', StringSplitOptions.RemoveEmptyEntries);
                string[] amounts = this.GetClampedValue("SpawnAmounts", i).Split(';', StringSplitOptions.RemoveEmptyEntries);
                this.m_characterDatas[i] = Array.ConvertAll(characters, name => LogicDataTables.GetCharacterByName(name, this));
                this.m_characterLevels[i] = Array.ConvertAll(levels, level => int.Parse(level) - 1);
                this.m_spawnAmounts[i] = Array.ConvertAll(amounts, int.Parse);
            }
        }

        public int GetLevel(int index) => this.GetClampedIntegerValue("Level", index);
        public string GetShortInfoTID() => this.GetValue("ShortInfoTID", 0);
        public LogicUpgradeData GetUpgradeData() => this.m_upgradeData;
        public bool IsDefault() => this.GetBooleanValue("isDefault", 0);
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public string GetBannerSWF() => this.GetValue("BannerSWF", 0);
        public string GetBannerExportName() => this.GetValue("BannerExportName", 0);
        public LogicSkinData GetDisplaySkin() => this.m_displaySkin;
        public int GetCharacterCount(int index) => this.m_characterDatas[index].Length;
        public LogicCharacterData GetCharacter(int index = 0, int slot = 0) => this.m_characterDatas[index][slot];
        public LogicCharacterData[] GetCharacters(int index) => this.m_characterDatas[index];
        public int GetLevelCount() => this.m_characterDatas.Length;
        public int GetCharacterLevel(int index, int slot = 0) => this.m_characterLevels[index][slot];
        public int GetSpawnAmount(int index, int slot = 0) => this.m_spawnAmounts[index][slot];
        public int GetActivationRadius(int index = 0) => this.GetClampedIntegerValue("ActivationRadius", index) << 9;
        public int GetLeapTimeMS(int index = 0) => this.GetClampedIntegerValue("LeapTimeMS", index);
        public int GetLeapDistance(int index = 0) => this.GetClampedIntegerValue("LeapDistance", index) << 9;
        public int GetPatrolRadius() => (this.GetIntegerValue("PatrolRadius", 0) << 9) / 100;
        public int GetStrength(int index) => this.GetClampedIntegerValue("Strength", index);
        public string GetPreviewScenario(int index) => this.GetClampedValue("PreviewScenario", index);

        public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            for (int i = this.GetLevelCount() - 1; i >= 0; i--)
            {
                int requiredTownHallLevel = i != 0 && this.m_upgradeData != null && i <= this.m_upgradeData.GetArraySize("UpgradeLevel")
                    ? this.m_upgradeData.GetRequiredTownHallLevel(i - 1) - 1
                    : 17;

                if (requiredTownHallLevel <= townHallLevel)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
