namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Titan.Math;

    public sealed class LogicRect
    {
        private readonly int m_startX;
        private readonly int m_startY;
        private readonly int m_endX;
        private readonly int m_endY;

        public LogicRect(int startX, int startY, int endX, int endY)
        {
            this.m_startX = startX;
            this.m_startY = startY;
            this.m_endX = endX;
            this.m_endY = endY;
        }

        public void Destruct()
        {
            // Destruct.
        }

        public int GetStartX()
        {
            return this.m_startX;
        }

        public int GetStartY()
        {
            return this.m_startY;
        }

        public int GetEndX()
        {
            return this.m_endX;
        }

        public int GetEndY()
        {
            return this.m_endY;
        }

        public bool IsInside(int x, int y)
        {
            if (this.m_startX <= x)
            {
                if (this.m_startY <= y)
                {
                    return this.m_endX >= x && this.m_endY >= y;
                }
            }

            return false;
        }

        public bool IsInside(LogicRect rect)
        {
            if (this.m_startX <= rect.m_startX)
            {
                if (this.m_startY <= rect.m_startY)
                {
                    return this.m_endX > rect.m_endX && this.m_endY > rect.m_endY;
                }
            }

            return false;
        }

        /// <summary>The first rectangle is given by its four corners, the second one, parallel to the axes, by its opposite ones.</summary>
        public static bool AreRectanglesIntersecting(int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4, int startX, int startY, int endX, int endY)
        {
            if (x4 < startX && x3 < startX && x1 < startX && x2 < startX ||
                y4 < startY && y3 < startY && y1 < startY && y2 < startY ||
                x4 > endX && x3 > endX && x1 > endX && x2 > endX ||
                y4 > endY && y3 > endY && y1 > endY && y2 > endY)
            {
                return false;
            }

            for (int i = 0; i < 2; i++)
            {
                int axisX = i == 0 ? x4 - x3 : x4 - x2;
                int axisY = i == 0 ? y4 - y3 : y4 - y2;

                int corner1 = axisX * x1 + axisY * y1;
                int corner2 = axisX * x2 + axisY * y2;
                int corner3 = axisX * x3 + axisY * y3;
                int corner4 = axisX * x4 + axisY * y4;

                int min1 = LogicMath.Min(LogicMath.Min(corner1, corner2), LogicMath.Min(corner3, corner4));
                int max1 = LogicMath.Max(LogicMath.Max(corner1, corner2), LogicMath.Max(corner3, corner4));

                corner1 = axisX * startX + axisY * startY;
                corner2 = axisX * endX + axisY * startY;
                corner3 = axisX * startX + axisY * endY;
                corner4 = axisX * endX + axisY * endY;

                int min2 = LogicMath.Min(LogicMath.Min(corner1, corner2), LogicMath.Min(corner3, corner4));
                int max2 = LogicMath.Max(LogicMath.Max(corner1, corner2), LogicMath.Max(corner3, corner4));

                if (max1 < min2 || max2 < min1)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool AreRectanglesIntersecting(int startX1, int startY1, int endX1, int endY1, int startX2, int startY2, int endX2, int endY2)
        {
            return endX2 >= startX1 && endY2 >= startY1 && endX1 >= startX2 && endY1 >= startY2;
        }

        /// <summary>The rectangle is given by one corner and the two corners next to it.</summary>
        public static bool IsPointInsideRectangle(int x1, int y1, int x2, int y2, int x3, int y3, int x, int y)
        {
            int side1 = (x - x1) * (x2 - x1) + (y - y1) * (y2 - y1);

            if (side1 < 0)
            {
                return false;
            }

            int side2 = (x - x1) * (x3 - x1) + (y - y1) * (y3 - y1);

            return side1 < (x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1) &&
                   side2 >= 0 &&
                   side2 <= (x3 - x1) * (x3 - x1) + (y3 - y1) * (y3 - y1);
        }

        public static bool IsPointInsideRectangle(int startX, int startY, int endX, int endY, int x, int y)
        {
            return x >= startX && y >= startY && x <= endX && y <= endY;
        }
    }
}