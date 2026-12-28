namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    /// Tries the points at attack range around a target. The points are split into eight parts of 45 degrees.
    /// A tried point is 0 when it is open, 1 when it cannot be used and 2 when it has a path finder cost.
    /// </summary>
    public class LogicAttackPositionCalculator
    {
        private const int PARTS = 8;

        private readonly LogicMovementComponent m_movementComponent;
        private readonly LogicGameObject m_gameObject;
        private readonly LogicTileMap m_tileMap;
        private readonly LogicVector2 m_position;

        private readonly int m_value16; // the subtiles along a side of the level
        private readonly int m_attackDistance;
        private readonly int m_midX;
        private readonly int m_midY;
        private readonly int m_width;
        private readonly int m_height;
        private readonly bool m_value68; // stop at the first point that can be used

        private int[] m_temperatureMap;
        private int m_value64; // the temperature from which the target is in range
        private bool m_value69 = true; // no point can be used so far
        private readonly bool[] m_value70 = new bool[LogicAttackPositionCalculator.PARTS]; // per part: no open point so far
        private readonly int[] m_value80 = new int[LogicAttackPositionCalculator.PARTS]; // per part: the result of the last point
        private readonly int[] m_value112 = new int[LogicAttackPositionCalculator.PARTS]; // per part: the tile of the last point

        public LogicAttackPositionCalculator(LogicMovementComponent movementComponent, LogicGameObject gameObject, int attackDistance, LogicVector2 position, int width,
                                             int height, LogicTileMap tileMap, bool value68)
        {
            this.m_movementComponent = movementComponent;
            this.m_gameObject = gameObject;
            this.m_value16 = movementComponent.GetParent().GetLevel().GetWidth() >> 8;
            this.m_attackDistance = attackDistance;
            this.m_position = position;
            this.m_midX = gameObject.GetMidX();
            this.m_midY = gameObject.GetMidY();
            this.m_width = width;
            this.m_height = height;
            this.m_tileMap = tileMap;
            this.m_value68 = value68;

            for (int i = 0; i < LogicAttackPositionCalculator.PARTS; i++)
            {
                this.m_value70[i] = true;
                this.m_value112[i] = -1;
            }
        }

        public bool GetValue69()
        {
            return this.m_value69;
        }

        public int ProcessPoint(int offsetX, int offsetY, int part, int prevOffsetX, int prevOffsetY, bool corner)
        {
            int result = this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, offsetX, offsetY,
                                                                this.m_tileMap, corner, this);

            if (result != 1)
            {
                this.m_value69 = false;
            }

            int tileKey = 50 * ((this.m_midX + offsetX) >> 9) + ((this.m_midY + offsetY) >> 9);

            if (result != 0 && this.m_value80[part] != 0)
            {
                int prevTileKey = 50 * ((this.m_midX + prevOffsetX) >> 9) + ((this.m_midY + prevOffsetY) >> 9);

                if (result != 2 || this.m_value80[part] != 2 || prevTileKey != tileKey && prevTileKey != this.m_value112[part])
                {
                    if (this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, prevOffsetX, prevOffsetY,
                                                               this.m_tileMap, corner, this) != 1)
                    {
                        this.m_value69 = false;
                    }
                }
            }
            else if (result == 0)
            {
                this.m_value70[part] = false;
            }

            this.m_value80[part] = result;
            this.m_value112[part] = tileKey;

            return result;
        }

        public void ProcessSides()
        {
            int distanceX = this.m_width + this.m_attackDistance;
            int distanceY = this.m_height + this.m_attackDistance;
            int pointCountX = (this.m_width + 256) / 256;
            int pointCountY = (this.m_height + 256) / 256;
            int startX = 128;
            int startY = 128;

            if (pointCountX % 2 == 1)
            {
                int result = this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, 0, distanceY,
                                                                    this.m_tileMap, false, this);

                if (result != 1)
                {
                    this.m_value69 = false;
                }

                this.m_value80[1] = result;
                this.m_value80[2] = result;

                if (result == 0)
                {
                    this.m_value70[1] = false;
                }

                int oppositeResult = this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, 0, -distanceY,
                                                                            this.m_tileMap, false, this);

                if (oppositeResult != 1)
                {
                    this.m_value69 = false;
                }

                this.m_value80[5] = oppositeResult;
                this.m_value80[6] = oppositeResult;

                if (oppositeResult == 0)
                {
                    this.m_value70[5] = false;
                }

                if (this.m_value68 && !this.m_value69)
                {
                    return;
                }

                if (result == 0)
                {
                    this.m_value70[2] = false;
                }

                if (oppositeResult == 0)
                {
                    this.m_value70[6] = false;
                }

                pointCountX -= 1;
                startX = 384;
            }

            if (pointCountY % 2 == 1)
            {
                int result = this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, distanceX, 0,
                                                                    this.m_tileMap, false, this);

                if (result != 1)
                {
                    this.m_value69 = false;
                }

                this.m_value80[0] = result;
                this.m_value80[7] = result;

                if (result == 0)
                {
                    this.m_value70[0] = false;
                }

                int oppositeResult = this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, -distanceX, 0,
                                                                            this.m_tileMap, false, this);

                if (oppositeResult != 1)
                {
                    this.m_value69 = false;
                }

                this.m_value80[3] = oppositeResult;
                this.m_value80[4] = oppositeResult;

                if (oppositeResult == 0)
                {
                    this.m_value70[3] = false;
                }

                if (this.m_value68 && !this.m_value69)
                {
                    return;
                }

                if (result == 0)
                {
                    this.m_value70[7] = false;
                }

                if (oppositeResult == 0)
                {
                    this.m_value70[4] = false;
                }

                pointCountY -= 1;
                startY = 384;
            }

            for (int x = startX; pointCountX >= 1; pointCountX -= 2, x += 512)
            {
                this.ProcessPoint(x, distanceY, 1, x - 256, distanceY, false);
                this.ProcessPoint(-x, distanceY, 2, -x + 256, distanceY, false);
                this.ProcessPoint(-x, -distanceY, 5, -x + 256, -distanceY, false);
                this.ProcessPoint(x, -distanceY, 6, x - 256, -distanceY, false);

                if (this.m_value68 && !this.m_value69)
                {
                    return;
                }
            }

            for (int y = startY; pointCountY >= 1; pointCountY -= 2, y += 512)
            {
                this.ProcessPoint(distanceX, y, 0, distanceX, y - 256, false);
                this.ProcessPoint(-distanceX, y, 3, -distanceX, y - 256, false);
                this.ProcessPoint(-distanceX, -y, 4, -distanceX, -y + 256, false);
                this.ProcessPoint(distanceX, -y, 7, distanceX, -y + 256, false);

                if (this.m_value68 && !this.m_value69)
                {
                    return;
                }
            }
        }

        public void ProcessCorners()
        {
            int length = 157 * this.m_attackDistance / 200;
            int pointCount = LogicMath.Max(1, LogicDataTables.GetGlobals().UseMoreAttackPositionsOnArcs() ? (length + 128) / 256 : (length + 256) / 512);
            int angleStep = 450 / pointCount;
            int halfAngleStep = angleStep >> 1;

            for (int i = 0, angle = halfAngleStep; i < pointCount; i++, angle += angleStep)
            {
                int prevAngle = LogicMath.Max(1, angle - halfAngleStep);

                int cos = LogicMath.Cos(angle / 10, this.m_attackDistance);
                int sin = LogicMath.Sin(angle / 10, this.m_attackDistance);
                int prevCos = LogicMath.Cos(prevAngle / 10, this.m_attackDistance);
                int prevSin = LogicMath.Sin(prevAngle / 10, this.m_attackDistance);

                int x1 = this.m_width + cos;
                int y1 = this.m_height + sin;
                int x2 = this.m_width + sin;
                int y2 = this.m_height + cos;
                int prevX1 = this.m_width + prevCos;
                int prevY1 = this.m_height + prevSin;
                int prevX2 = this.m_width + prevSin;
                int prevY2 = this.m_height + prevCos;

                this.ProcessPoint(x1, y1, 0, prevX1, prevY1, true);
                this.ProcessPoint(x2, y2, 1, prevX2, prevY2, true);
                this.ProcessPoint(-x2, y2, 2, -prevX2, prevY2, true);
                this.ProcessPoint(-x1, y1, 3, -prevX1, prevY1, true);
                this.ProcessPoint(-x1, -y1, 4, -prevX1, -prevY1, true);
                this.ProcessPoint(-x2, -y2, 5, -prevX2, -prevY2, true);
                this.ProcessPoint(x2, -y2, 6, prevX2, -prevY2, true);
                this.ProcessPoint(x1, -y1, 7, prevX1, -prevY1, true);

                if (this.m_value68 && !this.m_value69)
                {
                    return;
                }
            }

            int cornerX = this.m_width + LogicMath.Sin(135, this.m_attackDistance);
            int cornerY = this.m_height + LogicMath.Sin(45, this.m_attackDistance);

            for (int i = 0; i < LogicAttackPositionCalculator.PARTS; i += 2)
            {
                int x = i == 2 || i == 4 ? -cornerX : cornerX;
                int y = i >= 4 ? -cornerY : cornerY;

                if (this.m_value80[i] != 0 && this.m_value80[i + 1] != 0)
                {
                    int tileKey = 50 * ((this.m_midX + x) >> 9) + ((this.m_midY + y) >> 9);

                    if (this.m_value80[i] != 2 || this.m_value80[i + 1] != 2 || tileKey != this.m_value112[i] && tileKey != this.m_value112[i + 1])
                    {
                        if (this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, x, y,
                                                                   this.m_tileMap, true, this) != 1)
                        {
                            this.m_value69 = false;
                        }
                    }
                }
            }
        }

        public void ProcessBlockedSegments()
        {
            if (LogicDataTables.GetGlobals().UseBlockedSegmentHandling() &&
                this.m_value70[LogicMath.GetAngle(this.m_position.m_x - this.m_midX, this.m_position.m_y - this.m_midY) / 45])
            {
                int edgeX = this.m_position.m_x > this.m_midX - this.m_width ? LogicMath.Min(this.m_position.m_x, this.m_midX + this.m_width) : this.m_midX - this.m_width;
                int edgeY = this.m_position.m_y > this.m_midY - this.m_height ? LogicMath.Min(this.m_position.m_y, this.m_midY + this.m_height) : this.m_midY - this.m_height;

                LogicVector2 point = new LogicVector2(this.m_position.m_x - edgeX, this.m_position.m_y - edgeY);

                if (point.GetLengthSquared() > this.m_attackDistance * this.m_attackDistance)
                {
                    point.Normalize(this.m_attackDistance);
                }

                point.m_x += edgeX;
                point.m_y += edgeY;

                if (this.m_tileMap.FindFirstPassableOnLine(point.m_x, point.m_y, edgeX, edgeY, this.m_attackDistance, point))
                {
                    if (this.m_movementComponent.CheckIfCloser(this.m_gameObject, this.m_attackDistance, this.m_position, this.m_midX, this.m_midY, point.m_x - this.m_midX, point.m_y - this.m_midY,
                                                               this.m_tileMap, false, this) != 1)
                    {
                        this.m_value69 = false;
                    }
                }
            }
        }

        public int GetAttackPositionPenalty(int x, int y, int penalty)
        {
            if (this.m_temperatureMap == null)
            {
                this.InitTemperatureMap();
            }

            if (this.m_value64 >= 1)
            {
                return LogicMath.Max(this.m_value64 - this.m_temperatureMap[this.m_value16 * (x >> 8) + (y >> 8)], 0) * penalty / this.m_value64;
            }

            return penalty;
        }

        /// <summary>
        /// Spreads a temperature over the passable subtiles, hottest first and starting at the attacker.
        /// It drops with every step that does not lead towards the target.
        /// </summary>
        public void InitTemperatureMap()
        {
            int size = this.m_value16;
            int visionTemperature = (LogicDataTables.GetGlobals().GetTemperatureMapVisionOffset() << 9) +
                                    this.m_attackDistance * LogicDataTables.GetGlobals().GetTemperatureMapVisionMultiplier();

            bool[] visited = new bool[size * size];
            LogicArrayList<int> openSubTiles = new LogicArrayList<int>();
            LogicVector2 closestPoint = new LogicVector2();
            LogicTileMap tileMap = this.m_gameObject.GetTileMap();
            LogicGameObject parent = this.m_movementComponent.GetParent();

            this.m_temperatureMap = new int[size * size];

            for (int i = 0; i < this.m_temperatureMap.Length; i++)
            {
                this.m_temperatureMap[i] = -1;
            }

            LogicGamePlayUtil.GetClosestPointInObject(parent.GetX(), parent.GetY(), this.m_gameObject, closestPoint);

            int startDistanceX = LogicMath.Abs((parent.GetX() >> 8) - (closestPoint.m_x >> 8));
            int startDistanceY = LogicMath.Abs((parent.GetY() >> 8) - (closestPoint.m_y >> 8));
            int startSubTile = (parent.GetY() >> 8) + size * (parent.GetX() >> 8);
            int temperature = LogicMath.Max(visionTemperature, -150 * LogicMath.Min(startDistanceX, startDistanceY) + ((startDistanceX + startDistanceY) << 8));
            int factor = 3;

            this.m_temperatureMap[startSubTile] = temperature;
            openSubTiles.Add(startSubTile);
            visited[startSubTile] = true;

            while (true)
            {
                if (openSubTiles.Size() == 0)
                {
                    temperature = 0;

                    for (int i = 0; i < this.m_temperatureMap.Length; i++)
                    {
                        if (!visited[i] && this.m_temperatureMap[i] > 0)
                        {
                            if (this.m_temperatureMap[i] > temperature)
                            {
                                temperature = this.m_temperatureMap[i];
                                openSubTiles.Clear();
                            }

                            if (this.m_temperatureMap[i] == temperature)
                            {
                                openSubTiles.Add(i);
                            }
                        }
                    }

                    if (temperature == 0)
                    {
                        return;
                    }

                    for (int i = 0; i < openSubTiles.Size(); i++)
                    {
                        visited[openSubTiles[i]] = true;
                    }
                }

                int subTile = openSubTiles[openSubTiles.Size() - 1];
                int subTileX = subTile / size;
                int subTileY = subTile % size;

                openSubTiles.Remove(openSubTiles.Size() - 1);

                LogicGamePlayUtil.GetClosestPointInObject((subTileX << 8) | 0x80, (subTileY << 8) | 0x80, this.m_gameObject, closestPoint);

                int distanceX = LogicMath.Abs(subTileX - (closestPoint.m_x >> 8));
                int distanceY = LogicMath.Abs(subTileY - (closestPoint.m_y >> 8));

                if (this.m_value64 == 0)
                {
                    int edgeX = LogicMath.Clamp(closestPoint.m_x, subTileX << 8, (subTileX << 8) | 0xFF) - closestPoint.m_x;
                    int edgeY = LogicMath.Clamp(closestPoint.m_y, subTileY << 8, (subTileY << 8) | 0xFF) - closestPoint.m_y;

                    if (edgeX * edgeX + edgeY * edgeY < (uint) (this.m_attackDistance * this.m_attackDistance))
                    {
                        this.m_value64 = temperature;
                        factor *= 3;
                    }
                }

                for (int offsetX = -1; offsetX < 2; offsetX++)
                {
                    int x = subTileX + offsetX;

                    if (x < 0 || x >= size)
                    {
                        continue;
                    }

                    for (int offsetY = -1; offsetY < 2; offsetY++)
                    {
                        int y = subTileY + offsetY;
                        int neighbour = y + size * x;

                        if (offsetX == 0 && offsetY == 0 || y < 0 || y >= size || visited[neighbour] ||
                            !tileMap.IsPassablePathFinder(x, y) && !tileMap.GetTile(x >> 1, y >> 1).IsJumpSpellActive())
                        {
                            continue;
                        }

                        LogicGamePlayUtil.GetClosestPointInObject((x << 8) | 0x80, (y << 8) | 0x80, this.m_gameObject, closestPoint);

                        int neighbourDistanceX = LogicMath.Abs(x - (closestPoint.m_x >> 8));
                        int neighbourDistanceY = LogicMath.Abs(y - (closestPoint.m_y >> 8));
                        int diagonalSteps = LogicMath.Min(distanceX, distanceY) - LogicMath.Min(neighbourDistanceX, neighbourDistanceY);
                        int straightSteps = distanceX + distanceY - neighbourDistanceX - neighbourDistanceY - 2 * diagonalSteps;
                        int stepCost = ((offsetX + offsetY) & 1) != 0 ? 256 : 362;

                        this.m_temperatureMap[neighbour] = LogicMath.Max(this.m_temperatureMap[neighbour],
                                                                         this.m_temperatureMap[subTile] + (362 * diagonalSteps + 256 * straightSteps - stepCost) * factor);

                        if (this.m_temperatureMap[neighbour] == temperature)
                        {
                            openSubTiles.Add(neighbour);
                            visited[neighbour] = true;
                        }
                    }
                }
            }
        }
    }
}
