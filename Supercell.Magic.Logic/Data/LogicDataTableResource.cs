namespace Supercell.Magic.Logic.Data
{
	public class LogicDataTableResource
	{
		private string s_fileName;

		private LogicDataType m_tableIndex;
		private int i_type;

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

		public string GetFileName()
		{
			return s_fileName;
		}

		public LogicDataType GetTableIndex()
		{
			return m_tableIndex;
		}

		public int GetTableType()
		{
			return i_type;
		}
	}
}