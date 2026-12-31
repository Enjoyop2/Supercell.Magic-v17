namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicEventThemeData : LogicData
    {
        public LogicEventThemeData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetBuildingOverlaySWF() => this.GetValue("BuildingOverlaySWF", 0);
        public string GetBuildingOverlayExportName() => this.GetValue("BuildingOverlayExportName", 0);
        public string GetBuildingGlow1x1Effect() => this.GetValue("BuildingGlow1x1Effect", 0);
        public string GetBuildingGlow2x2Effect() => this.GetValue("BuildingGlow2x2Effect", 0);
        public string GetBuildingGlow3x3Effect() => this.GetValue("BuildingGlow3x3Effect", 0);
        public string GetBuildingGlow4x4Effect() => this.GetValue("BuildingGlow4x4Effect", 0);
        public string GetClaimEffect() => this.GetValue("ClaimEffect", 0);
        public string GetFakeEffect() => this.GetValue("FakeEffect", 0);
        public string GetFlyToHUDSWF() => this.GetValue("FlyToHUDSWF", 0);
        public string GetFlyToHUDExportName() => this.GetValue("FlyToHUDExportName", 0);
        public string GetAttackButtonChildName() => this.GetValue("AttackButtonChildName", 0);
        public string GetAttackButtonFrameName() => this.GetValue("AttackButtonFrameName", 0);
        public string GetAttackButtonAvailabilityChildName() => this.GetValue("AttackButtonAvailabilityChildName", 0);
        public string GetAttackScreenBannerChildName() => this.GetValue("AttackScreenBannerChildName", 0);
        public string GetBattleEndButtonChildName() => this.GetValue("BattleEndButtonChildName", 0);
        public string GetInfoPopupSWF() => this.GetValue("InfoPopupSWF", 0);
        public string GetInfoPopupExportName() => this.GetValue("InfoPopupExportName", 0);
        public string GetNewItemsTID() => this.GetValue("NewItemsTID", 0);
    }
}
