namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicCompoundBuildingObject: one object of a ruin, placed relative to the ruin.</summary>
	public class LogicCompoundBuildingObject
	{
		private int
			i_x,
			i_y;
		private readonly int
			m_level,
			m_width,
			m_height;

		private readonly LogicGameObjectData m_data;

		public LogicCompoundBuildingObject(LogicGameObjectData data, int level, int x, int y)
		{
			m_data = data;
			m_level = level;
			i_x = x;
			i_y = y;
			m_width = data.GetIntegerValue("Width", 0);
			m_height = data.GetIntegerValue("Height", 0);
		}

		public LogicGameObjectData GetData() =>
			m_data;

		public int GetLevel() =>
			m_level;

		public int GetX() =>
			i_x;

		public int GetY() =>
			i_y;

		public int GetWidth() =>
			m_width;

		public int GetHeight() =>
			m_height;

		public void Move(int x, int y)
		{
			i_x += x;
			i_y += y;
		}
	}
}