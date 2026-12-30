using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicGlobalData : LogicData
	{
		private bool b_booleanValue;

		private int i_numberValue;

		private string s_textValue;

		private int[]
			ai_numberArray,
			ai_altNumberArray;

		private string[] as_stringArray;

		public LogicGlobalData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicGlobalData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = m_row.GetBiggestArraySize();

			ai_numberArray = new int[size];
			ai_altNumberArray = new int[size];
			as_stringArray = new string[size];

			i_numberValue = GetIntegerValue("NumberValue", 0);
			b_booleanValue = GetBooleanValue("BooleanValue", 0);
			s_textValue = GetValue("TextValue", 0);

			for (int i = 0; i < size; i++)
			{
				ai_numberArray[i] = GetIntegerValue("NumberArray", i);
				ai_altNumberArray[i] = GetIntegerValue("AltNumberArray", i);
				as_stringArray[i] = GetValue("StringArray", i);
			}
		}

		public int GetNumberValue() =>
			i_numberValue;

		public bool GetBooleanValue() =>
			b_booleanValue;

		public string GetTextValue() =>
			s_textValue;

		public int GetNumberArraySize() =>
			ai_numberArray.Length;

		public int GetNumberArray(int index) =>
			ai_numberArray[index];

		public int GetAltNumberArray(int index) =>
			ai_altNumberArray[index];
	}
}