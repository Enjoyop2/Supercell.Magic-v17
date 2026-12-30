using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicEventEntryData : LogicData
	{
		private string s_itemSWF;
		private string s_itemExportName;
		private string s_upcomingItemExportName;
		private string s_titleTID;
		private string s_upcomingTitleTID;
		private string s_buttonTID;
		private string s_button2TID;

		private LogicDeeplinkData m_buttonAction;
		private LogicDeeplinkData m_button2Action;

		private bool b_loadSWF;

		public LogicEventEntryData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicEventEntryData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			string buttonAction = GetValue("ButtonAction", 0);

			if (buttonAction.Length != 0)
			{
				m_buttonAction = LogicDeeplinkData.GetDeeplinkDataByName(buttonAction);
			}

			string button2Action = GetValue("Button2Action", 0);

			if (button2Action.Length != 0)
			{
				m_button2Action = LogicDeeplinkData.GetDeeplinkDataByName(button2Action);
			}

			s_itemSWF = GetValue("ItemSWF", 0);
			s_itemExportName = GetValue("ItemExportName", 0);
			s_upcomingItemExportName = GetValue("UpcomingItemExportName", 0);
			b_loadSWF = GetBooleanValue("LoadSWF", 0);
			s_titleTID = GetValue("TitleTID", 0);
			s_upcomingTitleTID = GetValue("UpcomingTitleTID", 0);
			s_buttonTID = GetValue("ButtonTID", 0);
			s_button2TID = GetValue("Button2TID", 0);
		}

		public string GetItemSWF()
		{
			return s_itemSWF;
		}

		public string GetItemExportName()
		{
			return s_itemExportName;
		}

		public string GetUpcomingItemExportName()
		{
			return s_upcomingItemExportName;
		}

		public bool IsLoadSWF()
		{
			return b_loadSWF;
		}

		public string GetTitleTID()
		{
			return s_titleTID;
		}

		public string GetUpcomingTitleTID()
		{
			return s_upcomingTitleTID;
		}

		public string GetButtonTID()
		{
			return s_buttonTID;
		}

		public LogicDeeplinkData GetButtonAction()
		{
			return m_buttonAction;
		}

		public string GetButtonActionParameter(string language)
		{
			int size = LogicMath.Min(GetArraySize("ButtonLanguage"), GetArraySize("ButtonActionData"));

			for (int i = 0; i < size; i++)
			{
				if (GetValue("ButtonLanguage", i) == language)
				{
					return GetValue("ButtonActionData", i);
				}
			}

			return GetValue("ButtonActionData", 0);
		}

		public string GetButton2TID()
		{
			return s_button2TID;
		}

		public LogicDeeplinkData GetButton2Action()
		{
			return m_button2Action;
		}

		public string GetButton2ActionParameter(string language)
		{
			int size = LogicMath.Min(GetArraySize("ButtonLanguage"), GetArraySize("Button2ActionData"));

			for (int i = 0; i < size; i++)
			{
				if (GetValue("ButtonLanguage", i) == language)
				{
					return GetValue("Button2ActionData", i);
				}
			}

			return GetValue("Button2ActionData", 0);
		}

		public bool GetButton2Excluded(string language)
		{
			for (int i = 0; i < GetArraySize("ExcludedLanguage"); i++)
			{
				if (GetValue("ExcludedLanguage", i) == language)
				{
					return true;
				}
			}

			return false;
		}
	}
}