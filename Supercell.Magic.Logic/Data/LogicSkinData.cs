using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicSkinData (skins).</summary>
	public class LogicSkinData : LogicData
	{
		private LogicCharacterData m_character;
		private bool b_isDefaultSkin;
		private bool b_enabledByCalendar;

		public LogicSkinData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicSkinData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_isDefaultSkin = GetBooleanValue("IsDefaultSkin", 0);
			b_enabledByCalendar = GetBooleanValue("EnabledByCalendar", 0);

			string character = GetValue("Character", 0);

			m_character = (LogicCharacterData)(LogicDataTables.GetTable(LogicDataType.HERO).GetDataByName(character, null) ??
													 LogicDataTables.GetTable(LogicDataType.PET).GetDataByName(character, null) ??
													 LogicDataTables.GetTable(LogicDataType.CHARACTER).GetDataByName(character, null));
		}

		public LogicCharacterData GetCharacter()
		{
			return m_character;
		}

		public override bool IsCapitalObject()
		{
			return m_character != null && m_character.IsCapitalObject();
		}

		public bool IsDefaultSkin()
		{
			return b_isDefaultSkin;
		}

		public override bool IsEnableByCalendar()
		{
			return b_enabledByCalendar;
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