namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Logic.Calendar;

    /// <summary>v17.360.13 LogicSkinData (skins).</summary>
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

        public bool CanPurchaseWithDiamonds(LogicCalendar calendar)
        {
            LogicEnableSkinPurchaseEvent purchaseEvent = LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this);
            return purchaseEvent != null && calendar.GetLevel().GetGameMode().GetCurrentTime() >= purchaseEvent.GetStartTime();
        }

        public int GetDiamondPurchasePrice(LogicCalendar calendar)
        {
            return LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this)?.GetPrice() ?? 0;
        }
    }
}
