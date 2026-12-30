using System;

using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicDeeplinkData : LogicData
	{
		private string[] as_parameterType;
		private string[] as_parameterName;
		private string[] as_description;

		public LogicDeeplinkData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicDeeplinkData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = GetArraySize("ParameterType");

			as_parameterType = new string[size];
			as_parameterName = new string[size];
			as_description = new string[size];

			for (int i = 0; i < size; i++)
			{
				as_parameterType[i] = GetValue("ParameterType", i);
				as_parameterName[i] = GetValue("ParameterName", i);
				as_description[i] = GetValue("Description", i);
			}
		}

		public string GetParameterType(int index)
		{
			return as_parameterType[index];
		}

		public string GetParameterName(int index)
		{
			return as_parameterName[index];
		}

		public string GetDescription(int index)
		{
			return as_description[index];
		}

		public static LogicDeeplinkData GetDeeplinkDataByName(string name)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DEEPLINK);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicData data = table.GetItemAt(i);

				if (string.Equals(data.GetName(), name, StringComparison.OrdinalIgnoreCase))
				{
					return (LogicDeeplinkData)data;
				}
			}

			return null;
		}
	}
}