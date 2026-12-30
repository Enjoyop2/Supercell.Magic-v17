using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicGlobalData : LogicData
	{
		private int i_numberValue;
		private bool b_booleanValue;
		private string s_textValue;

		private int[] ai_numberArray;
		private int[] ai_altNumberArray;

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

		public int GetNumberValue()
		{
			return i_numberValue;
		}

		public bool GetBooleanValue()
		{
			return b_booleanValue;
		}

		public string GetTextValue()
		{
			return s_textValue;
		}

		public int GetNumberArraySize()
		{
			return ai_numberArray.Length;
		}

		public int GetNumberArray(int index)
		{
			return ai_numberArray[index];
		}

		public int GetAltNumberArray(int index)
		{
			return ai_altNumberArray[index];
		}
	}
}