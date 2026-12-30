namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicCompoundBuildingObject: one object of a ruin, placed relative to the ruin.</summary>
	public class LogicCompoundBuildingObject
	{
		private readonly LogicGameObjectData m_data;
		private readonly int m_level;
		private readonly int m_width;
		private readonly int m_height;

		private int m_x;
		private int m_y;

		public LogicCompoundBuildingObject(LogicGameObjectData data, int level, int x, int y)
		{
			m_data = data;
			m_level = level;
			m_x = x;
			m_y = y;
			m_width = data.GetIntegerValue("Width", 0);
			m_height = data.GetIntegerValue("Height", 0);
		}

		public LogicGameObjectData GetData()
		{
			return m_data;
		}

		public int GetLevel()
		{
			return m_level;
		}

		public int GetX()
		{
			return m_x;
		}

		public int GetY()
		{
			return m_y;
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public void Move(int x, int y)
		{
			m_x += x;
			m_y += y;
		}
	}
}