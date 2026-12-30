using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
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

		private int[] ai_temperatureMap;
		private int i_value64; // the temperature from which the target is in range
		private bool m_value69 = true; // no point can be used so far
		private readonly bool[] m_value70 = new bool[LogicAttackPositionCalculator.PARTS]; // per part: no open point so far
		private readonly int[] m_value80 = new int[LogicAttackPositionCalculator.PARTS]; // per part: the result of the last point
		private readonly int[] m_value112 = new int[LogicAttackPositionCalculator.PARTS]; // per part: the tile of the last point

		public LogicAttackPositionCalculator(LogicMovementComponent movementComponent, LogicGameObject gameObject, int attackDistance, LogicVector2 position, int width,
											 int height, LogicTileMap tileMap, bool value68)
		{
			m_movementComponent = movementComponent;
			m_gameObject = gameObject;
			m_value16 = movementComponent.GetParent().GetLevel().GetWidth() >> 8;
			m_attackDistance = attackDistance;
			m_position = position;
			m_midX = gameObject.GetMidX();
			m_midY = gameObject.GetMidY();
			m_width = width;
			m_height = height;
			m_tileMap = tileMap;
			m_value68 = value68;

			for (int i = 0; i < LogicAttackPositionCalculator.PARTS; i++)
			{
				m_value70[i] = true;
				m_value112[i] = -1;
			}
		}

		public bool GetValue69()
		{
			return m_value69;
		}

		public int ProcessPoint(int offsetX, int offsetY, int part, int prevOffsetX, int prevOffsetY, bool corner)
		{
			int result = m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, offsetX, offsetY,
																m_tileMap, corner, this);

			if (result != 1)
			{
				m_value69 = false;
			}

			int tileKey = 50 * ((m_midX + offsetX) >> 9) + ((m_midY + offsetY) >> 9);

			if (result != 0 && m_value80[part] != 0)
			{
				int prevTileKey = 50 * ((m_midX + prevOffsetX) >> 9) + ((m_midY + prevOffsetY) >> 9);

				if (result != 2 || m_value80[part] != 2 || prevTileKey != tileKey && prevTileKey != m_value112[part])
				{
					if (m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, prevOffsetX, prevOffsetY,
															   m_tileMap, corner, this) != 1)
					{
						m_value69 = false;
					}
				}
			}
			else if (result == 0)
			{
				m_value70[part] = false;
			}

			m_value80[part] = result;
			m_value112[part] = tileKey;

			return result;
		}

		public void ProcessSides()
		{
			int distanceX = m_width + m_attackDistance;
			int distanceY = m_height + m_attackDistance;
			int pointCountX = (m_width + 256) / 256;
			int pointCountY = (m_height + 256) / 256;
			int startX = 128;
			int startY = 128;

			if (pointCountX % 2 == 1)
			{
				int result = m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, 0, distanceY,
																	m_tileMap, false, this);

				if (result != 1)
				{
					m_value69 = false;
				}

				m_value80[1] = result;
				m_value80[2] = result;

				if (result == 0)
				{
					m_value70[1] = false;
				}

				int oppositeResult = m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, 0, -distanceY,
																			m_tileMap, false, this);

				if (oppositeResult != 1)
				{
					m_value69 = false;
				}

				m_value80[5] = oppositeResult;
				m_value80[6] = oppositeResult;

				if (oppositeResult == 0)
				{
					m_value70[5] = false;
				}

				if (m_value68 && !m_value69)
				{
					return;
				}

				if (result == 0)
				{
					m_value70[2] = false;
				}

				if (oppositeResult == 0)
				{
					m_value70[6] = false;
				}

				pointCountX -= 1;
				startX = 384;
			}

			if (pointCountY % 2 == 1)
			{
				int result = m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, distanceX, 0,
																	m_tileMap, false, this);

				if (result != 1)
				{
					m_value69 = false;
				}

				m_value80[0] = result;
				m_value80[7] = result;

				if (result == 0)
				{
					m_value70[0] = false;
				}

				int oppositeResult = m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, -distanceX, 0,
																			m_tileMap, false, this);

				if (oppositeResult != 1)
				{
					m_value69 = false;
				}

				m_value80[3] = oppositeResult;
				m_value80[4] = oppositeResult;

				if (oppositeResult == 0)
				{
					m_value70[3] = false;
				}

				if (m_value68 && !m_value69)
				{
					return;
				}

				if (result == 0)
				{
					m_value70[7] = false;
				}

				if (oppositeResult == 0)
				{
					m_value70[4] = false;
				}

				pointCountY -= 1;
				startY = 384;
			}

			for (int x = startX; pointCountX >= 1; pointCountX -= 2, x += 512)
			{
				ProcessPoint(x, distanceY, 1, x - 256, distanceY, false);
				ProcessPoint(-x, distanceY, 2, -x + 256, distanceY, false);
				ProcessPoint(-x, -distanceY, 5, -x + 256, -distanceY, false);
				ProcessPoint(x, -distanceY, 6, x - 256, -distanceY, false);

				if (m_value68 && !m_value69)
				{
					return;
				}
			}

			for (int y = startY; pointCountY >= 1; pointCountY -= 2, y += 512)
			{
				ProcessPoint(distanceX, y, 0, distanceX, y - 256, false);
				ProcessPoint(-distanceX, y, 3, -distanceX, y - 256, false);
				ProcessPoint(-distanceX, -y, 4, -distanceX, -y + 256, false);
				ProcessPoint(distanceX, -y, 7, distanceX, -y + 256, false);

				if (m_value68 && !m_value69)
				{
					return;
				}
			}
		}

		public void ProcessCorners()
		{
			int length = 157 * m_attackDistance / 200;
			int pointCount = LogicMath.Max(1, LogicDataTables.GetGlobals().UseMoreAttackPositionsOnArcs() ? (length + 128) / 256 : (length + 256) / 512);
			int angleStep = 450 / pointCount;
			int halfAngleStep = angleStep >> 1;

			for (int i = 0, angle = halfAngleStep; i < pointCount; i++, angle += angleStep)
			{
				int prevAngle = LogicMath.Max(1, angle - halfAngleStep);

				int cos = LogicMath.Cos(angle / 10, m_attackDistance);
				int sin = LogicMath.Sin(angle / 10, m_attackDistance);
				int prevCos = LogicMath.Cos(prevAngle / 10, m_attackDistance);
				int prevSin = LogicMath.Sin(prevAngle / 10, m_attackDistance);

				int x1 = m_width + cos;
				int y1 = m_height + sin;
				int x2 = m_width + sin;
				int y2 = m_height + cos;
				int prevX1 = m_width + prevCos;
				int prevY1 = m_height + prevSin;
				int prevX2 = m_width + prevSin;
				int prevY2 = m_height + prevCos;

				ProcessPoint(x1, y1, 0, prevX1, prevY1, true);
				ProcessPoint(x2, y2, 1, prevX2, prevY2, true);
				ProcessPoint(-x2, y2, 2, -prevX2, prevY2, true);
				ProcessPoint(-x1, y1, 3, -prevX1, prevY1, true);
				ProcessPoint(-x1, -y1, 4, -prevX1, -prevY1, true);
				ProcessPoint(-x2, -y2, 5, -prevX2, -prevY2, true);
				ProcessPoint(x2, -y2, 6, prevX2, -prevY2, true);
				ProcessPoint(x1, -y1, 7, prevX1, -prevY1, true);

				if (m_value68 && !m_value69)
				{
					return;
				}
			}

			int cornerX = m_width + LogicMath.Sin(135, m_attackDistance);
			int cornerY = m_height + LogicMath.Sin(45, m_attackDistance);

			for (int i = 0; i < LogicAttackPositionCalculator.PARTS; i += 2)
			{
				int x = i == 2 || i == 4 ? -cornerX : cornerX;
				int y = i >= 4 ? -cornerY : cornerY;

				if (m_value80[i] != 0 && m_value80[i + 1] != 0)
				{
					int tileKey = 50 * ((m_midX + x) >> 9) + ((m_midY + y) >> 9);

					if (m_value80[i] != 2 || m_value80[i + 1] != 2 || tileKey != m_value112[i] && tileKey != m_value112[i + 1])
					{
						if (m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, x, y,
																   m_tileMap, true, this) != 1)
						{
							m_value69 = false;
						}
					}
				}
			}
		}

		public void ProcessBlockedSegments()
		{
			if (LogicDataTables.GetGlobals().UseBlockedSegmentHandling() &&
				m_value70[LogicMath.GetAngle(m_position.m_x - m_midX, m_position.m_y - m_midY) / 45])
			{
				int edgeX = m_position.m_x > m_midX - m_width ? LogicMath.Min(m_position.m_x, m_midX + m_width) : m_midX - m_width;
				int edgeY = m_position.m_y > m_midY - m_height ? LogicMath.Min(m_position.m_y, m_midY + m_height) : m_midY - m_height;

				LogicVector2 point = new LogicVector2(m_position.m_x - edgeX, m_position.m_y - edgeY);

				if (point.GetLengthSquared() > m_attackDistance * m_attackDistance)
				{
					point.Normalize(m_attackDistance);
				}

				point.m_x += edgeX;
				point.m_y += edgeY;

				if (m_tileMap.FindFirstPassableOnLine(point.m_x, point.m_y, edgeX, edgeY, m_attackDistance, point))
				{
					if (m_movementComponent.CheckIfCloser(m_gameObject, m_attackDistance, m_position, m_midX, m_midY, point.m_x - m_midX, point.m_y - m_midY,
															   m_tileMap, false, this) != 1)
					{
						m_value69 = false;
					}
				}
			}
		}

		public int GetAttackPositionPenalty(int x, int y, int penalty)
		{
			if (ai_temperatureMap == null)
			{
				InitTemperatureMap();
			}

			if (i_value64 >= 1)
			{
				return LogicMath.Max(i_value64 - ai_temperatureMap[m_value16 * (x >> 8) + (y >> 8)], 0) * penalty / i_value64;
			}

			return penalty;
		}

		/// <summary>
		/// Spreads a temperature over the passable subtiles, hottest first and starting at the attacker.
		/// It drops with every step that does not lead towards the target.
		/// </summary>
		public void InitTemperatureMap()
		{
			int size = m_value16;
			int visionTemperature = (LogicDataTables.GetGlobals().GetTemperatureMapVisionOffset() << 9) +
									m_attackDistance * LogicDataTables.GetGlobals().GetTemperatureMapVisionMultiplier();

			bool[] visited = new bool[size * size];
			LogicArrayList<int> openSubTiles = new LogicArrayList<int>();
			LogicVector2 closestPoint = new LogicVector2();
			LogicTileMap tileMap = m_gameObject.GetTileMap();
			LogicGameObject parent = m_movementComponent.GetParent();

			ai_temperatureMap = new int[size * size];

			for (int i = 0; i < ai_temperatureMap.Length; i++)
			{
				ai_temperatureMap[i] = -1;
			}

			LogicGamePlayUtil.GetClosestPointInObject(parent.GetX(), parent.GetY(), m_gameObject, closestPoint);

			int startDistanceX = LogicMath.Abs((parent.GetX() >> 8) - (closestPoint.m_x >> 8));
			int startDistanceY = LogicMath.Abs((parent.GetY() >> 8) - (closestPoint.m_y >> 8));
			int startSubTile = (parent.GetY() >> 8) + size * (parent.GetX() >> 8);
			int temperature = LogicMath.Max(visionTemperature, -150 * LogicMath.Min(startDistanceX, startDistanceY) + ((startDistanceX + startDistanceY) << 8));
			int factor = 3;

			ai_temperatureMap[startSubTile] = temperature;
			openSubTiles.Add(startSubTile);
			visited[startSubTile] = true;

			while (true)
			{
				if (openSubTiles.Size() == 0)
				{
					temperature = 0;

					for (int i = 0; i < ai_temperatureMap.Length; i++)
					{
						if (!visited[i] && ai_temperatureMap[i] > 0)
						{
							if (ai_temperatureMap[i] > temperature)
							{
								temperature = ai_temperatureMap[i];
								openSubTiles.Clear();
							}

							if (ai_temperatureMap[i] == temperature)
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

				LogicGamePlayUtil.GetClosestPointInObject((subTileX << 8) | 0x80, (subTileY << 8) | 0x80, m_gameObject, closestPoint);

				int distanceX = LogicMath.Abs(subTileX - (closestPoint.m_x >> 8));
				int distanceY = LogicMath.Abs(subTileY - (closestPoint.m_y >> 8));

				if (i_value64 == 0)
				{
					int edgeX = LogicMath.Clamp(closestPoint.m_x, subTileX << 8, (subTileX << 8) | 0xFF) - closestPoint.m_x;
					int edgeY = LogicMath.Clamp(closestPoint.m_y, subTileY << 8, (subTileY << 8) | 0xFF) - closestPoint.m_y;

					if (edgeX * edgeX + edgeY * edgeY < (uint)(m_attackDistance * m_attackDistance))
					{
						i_value64 = temperature;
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

						LogicGamePlayUtil.GetClosestPointInObject((x << 8) | 0x80, (y << 8) | 0x80, m_gameObject, closestPoint);

						int neighbourDistanceX = LogicMath.Abs(x - (closestPoint.m_x >> 8));
						int neighbourDistanceY = LogicMath.Abs(y - (closestPoint.m_y >> 8));
						int diagonalSteps = LogicMath.Min(distanceX, distanceY) - LogicMath.Min(neighbourDistanceX, neighbourDistanceY);
						int straightSteps = distanceX + distanceY - neighbourDistanceX - neighbourDistanceY - 2 * diagonalSteps;
						int stepCost = ((offsetX + offsetY) & 1) != 0 ? 256 : 362;

						ai_temperatureMap[neighbour] = LogicMath.Max(ai_temperatureMap[neighbour],
																		 ai_temperatureMap[subTile] + (362 * diagonalSteps + 256 * straightSteps - stepCost) * factor);

						if (ai_temperatureMap[neighbour] == temperature)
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