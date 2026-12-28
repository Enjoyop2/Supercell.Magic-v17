namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

    public class LogicEventEntryData : LogicData
    {
        private string m_itemSWF;
        private string m_itemExportName;
        private string m_upcomingItemExportName;
        private string m_titleTID;
        private string m_upcomingTitleTID;
        private string m_buttonTID;
        private string m_button2TID;

        private LogicDeeplinkData m_buttonAction;
        private LogicDeeplinkData m_button2Action;

        private bool m_loadSWF;

        public LogicEventEntryData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicEventEntryData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            string buttonAction = this.GetValue("ButtonAction", 0);

            if (buttonAction.Length != 0)
            {
                this.m_buttonAction = LogicDeeplinkData.GetDeeplinkDataByName(buttonAction);
            }

            string button2Action = this.GetValue("Button2Action", 0);

            if (button2Action.Length != 0)
            {
                this.m_button2Action = LogicDeeplinkData.GetDeeplinkDataByName(button2Action);
            }

            this.m_itemSWF = this.GetValue("ItemSWF", 0);
            this.m_itemExportName = this.GetValue("ItemExportName", 0);
            this.m_upcomingItemExportName = this.GetValue("UpcomingItemExportName", 0);
            this.m_loadSWF = this.GetBooleanValue("LoadSWF", 0);
            this.m_titleTID = this.GetValue("TitleTID", 0);
            this.m_upcomingTitleTID = this.GetValue("UpcomingTitleTID", 0);
            this.m_buttonTID = this.GetValue("ButtonTID", 0);
            this.m_button2TID = this.GetValue("Button2TID", 0);
        }

        public string GetItemSWF()
        {
            return this.m_itemSWF;
        }

        public string GetItemExportName()
        {
            return this.m_itemExportName;
        }

        public string GetUpcomingItemExportName()
        {
            return this.m_upcomingItemExportName;
        }

        public bool IsLoadSWF()
        {
            return this.m_loadSWF;
        }

        public string GetTitleTID()
        {
            return this.m_titleTID;
        }

        public string GetUpcomingTitleTID()
        {
            return this.m_upcomingTitleTID;
        }

        public string GetButtonTID()
        {
            return this.m_buttonTID;
        }

        public LogicDeeplinkData GetButtonAction()
        {
            return this.m_buttonAction;
        }

        public string GetButtonActionParameter(string language)
        {
            int size = LogicMath.Min(this.GetArraySize("ButtonLanguage"), this.GetArraySize("ButtonActionData"));

            for (int i = 0; i < size; i++)
            {
                if (this.GetValue("ButtonLanguage", i) == language)
                {
                    return this.GetValue("ButtonActionData", i);
                }
            }

            return this.GetValue("ButtonActionData", 0);
        }

        public string GetButton2TID()
        {
            return this.m_button2TID;
        }

        public LogicDeeplinkData GetButton2Action()
        {
            return this.m_button2Action;
        }

        public string GetButton2ActionParameter(string language)
        {
            int size = LogicMath.Min(this.GetArraySize("ButtonLanguage"), this.GetArraySize("Button2ActionData"));

            for (int i = 0; i < size; i++)
            {
                if (this.GetValue("ButtonLanguage", i) == language)
                {
                    return this.GetValue("Button2ActionData", i);
                }
            }

            return this.GetValue("Button2ActionData", 0);
        }

        public bool GetButton2Excluded(string language)
        {
            for (int i = 0; i < this.GetArraySize("ExcludedLanguage"); i++)
            {
                if (this.GetValue("ExcludedLanguage", i) == language)
                {
                    return true;
                }
            }

            return false;
        }
    }
}