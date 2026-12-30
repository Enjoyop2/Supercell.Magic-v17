namespace Supercell.Magic.Logic.Data
{
	public class LogicDataTableResource
	{
		private int i_type;

		private string s_fileName;

		private LogicDataType m_tableIndex;

		public LogicDataTableResource(string fileName, LogicDataType tableIndex, int type)
		{
			s_fileName = fileName;
			m_tableIndex = tableIndex;
			i_type = type;
		}

		public void Destruct()
		{
			s_fileName = null;
			m_tableIndex = 0;
			i_type = 0;
		}

		public string GetFileName() =>
			s_fileName;

		public LogicDataType GetTableIndex() =>
			m_tableIndex;

		public int GetTableType() =>
			i_type;
	}
}