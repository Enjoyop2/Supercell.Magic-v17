namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Logic.Calendar;

    public class LogicSkinData : LogicData
    {
        private LogicCharacterData m_character;
        private bool m_isDefaultSkin;
        private bool m_enabledByCalendar;

        public LogicSkinData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicSkinData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_isDefaultSkin = this.GetBooleanValue("IsDefaultSkin", 0);
            this.m_enabledByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);

            string character = this.GetValue("Character", 0);

            this.m_character = (LogicCharacterData) (LogicDataTables.GetTable(LogicDataType.HERO).GetDataByName(character, null) ??
                                                     LogicDataTables.GetTable(LogicDataType.PET).GetDataByName(character, null) ??
                                                     LogicDataTables.GetTable(LogicDataType.CHARACTER).GetDataByName(character, null));
        }

        public LogicCharacterData GetCharacter()
        {
            return this.m_character;
        }

        public override bool IsCapitalObject()
        {
            return this.m_character != null && this.m_character.IsCapitalObject();
        }

        public bool IsDefaultSkin()
        {
            return this.m_isDefaultSkin;
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enabledByCalendar;
        }

        private bool IsBuilderSkin()
        {
            return this.m_character != null && this.m_character == LogicDataTables.GetDefendingBuilderData() &&
                   LogicDataTables.GetGlobals().GetBuilderSkinResourceData() != null;
        }

        public bool CanPurchase(LogicCalendar calendar)
        {
            if (this.IsBuilderSkin() && calendar.GetLevel().IsMiniLevelUnlocked())
            {
                return true;
            }

            LogicEnableSkinPurchaseEvent purchaseEvent = LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this);
            return purchaseEvent != null && calendar.GetLevel().GetGameMode().GetCurrentTime() >= purchaseEvent.GetStartTime();
        }

        public LogicResourceData GetPurchaseResource()
        {
            return this.IsBuilderSkin() ? LogicDataTables.GetGlobals().GetBuilderSkinResourceData() : LogicDataTables.GetDiamondsData();
        }

        public int GetPurchasePrice(LogicCalendar calendar)
        {
            if (this.IsBuilderSkin())
            {
                return LogicDataTables.GetGlobals().GetBuilderSkinCost();
            }

            return LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this)?.GetPrice() ?? 0;
        }

        public string GetReleaseMonth() => GetValue("ReleaseMonth", 0);
        public string GetWardrobeBackgroundSwf() => GetValue("WardrobeBackgroundSwf", 0);
        public string GetWardrobeBackgroundExportName() => GetValue("WardrobeBackgroundExportName", 0);
        public string GetRewardTrackCameraPosition() => GetValue("RewardTrackCameraPosition", 0);
        public string GetRewardTrackCameraLookAt() => GetValue("RewardTrackCameraLookAt", 0);
        public int GetRewardTrackCameraDefaultModelRotation() => GetIntegerValue("RewardTrackCameraDefaultModelRotation", 0);
        public bool GetUseIdlePoseInRewardTrack() => GetBooleanValue("UseIdlePoseInRewardTrack", 0);
        public int GetRewardTrackCameraFov() => GetIntegerValue("RewardTrackCameraFov", 0);
        public bool GetForceObjectLayerOnDeath() => GetBooleanValue("ForceObjectLayerOnDeath", 0);
        public string GetCamera() => GetValue("Camera", 0);
        public string GetAnchorName() => GetValue("AnchorName", 0);
        public string GetAnchorBone() => GetValue("AnchorBone", 0);
        public string GetAnchorPosition() => GetValue("AnchorPosition", 0);
        public string GetCameras() => GetValue("Cameras", 0);
        public bool GetHasIngameGeometry() => GetBooleanValue("HasIngameGeometry", 0);
        public string GetLODErrorScale() => GetValue("LODErrorScale", 0);
    }
}
