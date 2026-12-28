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
            this.m_data = data;
            this.m_level = level;
            this.m_x = x;
            this.m_y = y;
            this.m_width = data.GetIntegerValue("Width", 0);
            this.m_height = data.GetIntegerValue("Height", 0);
        }

        public LogicGameObjectData GetData()
        {
            return this.m_data;
        }

        public int GetLevel()
        {
            return this.m_level;
        }

        public int GetX()
        {
            return this.m_x;
        }

        public int GetY()
        {
            return this.m_y;
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public void Move(int x, int y)
        {
            this.m_x += x;
            this.m_y += y;
        }
    }
}
