namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicPreviewScenarioData : LogicData
    {
        public LogicPreviewScenarioData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetBuildings(int index) => this.GetClampedValue("Buildings", index);
        public int GetBuildingX(int index) => this.GetClampedIntegerValue("BuildingX", index);
        public int GetBuildingY(int index) => this.GetClampedIntegerValue("BuildingY", index);
        public bool GetBuildingAltMode(int index) => this.GetClampedBooleanValue("BuildingAltMode", index);
        public int GetBuildingLevelOffset(int index) => this.GetClampedIntegerValue("BuildingLevelOffset", index);
        public string GetBuildingAnimOverride() => this.GetValue("BuildingAnimOverride", 0);
        public string GetCharacter(int index) => this.GetClampedValue("Character", index);
        public int GetCharacterTimeMS(int index) => this.GetClampedIntegerValue("CharacterTimeMS", index);
        public int GetCharacterX(int index) => this.GetClampedIntegerValue("CharacterX", index);
        public int GetCharacterY(int index) => this.GetClampedIntegerValue("CharacterY", index);
        public bool GetCharacterDefense(int index) => this.GetClampedBooleanValue("CharacterDefense", index);
        public string GetCharacterMaster(int index) => this.GetClampedValue("CharacterMaster", index);
        public string GetCharacterItem(int index) => this.GetClampedValue("CharacterItem", index);
        public bool GetRemoveDefaultCharacterItem(int index) => this.GetClampedBooleanValue("RemoveDefaultCharacterItem", index);
        public int GetCharacterAbilityTimeMS(int index) => this.GetClampedIntegerValue("CharacterAbilityTimeMS", index);
        public string GetSpell(int index) => this.GetClampedValue("Spell", index);
        public int GetSpellX(int index) => this.GetClampedIntegerValue("SpellX", index);
        public int GetSpellY(int index) => this.GetClampedIntegerValue("SpellY", index);
        public int GetSpellTimeMS(int index) => this.GetClampedIntegerValue("SpellTimeMS", index);
        public int GetCameraScale(int index) => this.GetClampedIntegerValue("CameraScale", index);
        public int GetCameraOffsetX(int index) => this.GetClampedIntegerValue("CameraOffsetX", index);
        public int GetCameraOffsetY(int index) => this.GetClampedIntegerValue("CameraOffsetY", index);
        public int GetVillagersCount() => this.GetIntegerValue("VillagersCount", 0);
        public bool GetShouldRestart() => this.GetBooleanValue("ShouldRestart", 0);
    }
}
