using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicSkinData (skins).</summary>
	public class LogicSkinData : LogicData
	{
		private bool
			b_isDefaultSkin,
			b_enabledByCalendar;

		private LogicCharacterData m_character;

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

		public LogicCharacterData GetCharacter() =>
			m_character;

		public override bool IsCapitalObject() =>
			m_character != null && m_character.IsCapitalObject();

		public bool IsDefaultSkin() =>
			b_isDefaultSkin;

		public override bool IsEnableByCalendar() =>
			b_enabledByCalendar;

		public bool CanPurchaseWithDiamonds(LogicCalendar calendar)
		{
			LogicEnableSkinPurchaseEvent purchaseEvent = LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this);
			return purchaseEvent != null && calendar.GetLevel().GetGameMode().GetCurrentTime() >= purchaseEvent.GetStartTime();
		}

		public int GetDiamondPurchasePrice(LogicCalendar calendar) =>
			LogicEnableSkinPurchaseEvent.FindEventForSkin(calendar, this)?.GetPrice() ?? 0;
	}
}