using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Command.Battle;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic
{
	public class LogicNpcAttack
	{
		private LogicLevel m_level;
		private LogicNpcAvatar m_npcAvatar;
		private LogicBuildingClassData m_buildingClass;

		private bool b_unitsDeployed;
		private bool b_unitsDeployStarted;

		private int i_placePositionX;
		private int i_placePositionY;
		private int i_nextUnit;

		public LogicNpcAttack(LogicLevel level)
		{
			i_placePositionX = -1;
			i_placePositionY = -1;
			m_level = level;
			m_npcAvatar = (LogicNpcAvatar)level.GetVisitorAvatar();
			m_buildingClass = LogicDataTables.GetBuildingClassByName("Defense", null);

			if (m_buildingClass == null)
			{
				Debugger.Error("LogicNpcAttack - Unable to find Defense building class");
			}
		}

		public void Destruct()
		{
			m_level = null;
			m_npcAvatar = null;
			m_buildingClass = null;
		}

		public bool PlaceOneUnit()
		{
			if (i_placePositionX == -1 && i_placePositionY == -1)
			{
				int startAreaY = m_level.GetPlayArea().GetStartY();
				int widthInTiles = m_level.GetWidthInTiles(m_level.GetVillageType());

				int minDistance = -1;

				for (int i = 0; i < widthInTiles; i++)
				{
					int centerY = (startAreaY - 1) / 2;

					for (int j = 0; j < startAreaY - 1; j++, centerY--)
					{
						int distance = ((widthInTiles >> 1) - i) * ((widthInTiles >> 1) - i) + centerY * centerY;

						if (minDistance == -1 || distance < minDistance)
						{
							LogicTile tile = m_level.GetTileMap().GetTile(i, j);

							if (tile.GetPassableFlag() != 0)
							{
								i_placePositionX = i;
								i_placePositionY = j;
								minDistance = distance;
							}
						}
					}
				}
			}

			if (i_placePositionX == -1 && i_placePositionY == -1)
			{
				Debugger.Error("LogicNpcAttack::placeOneUnit - No attack position found!");
			}
			else
			{
				LogicArrayList<LogicDataSlot> units = m_npcAvatar.GetUnits();

				for (int i = 0; i < units.Size(); i++)
				{
					LogicDataSlot slot = units[i];

					if (slot.GetData() != null && slot.GetCount() > 0)
					{
						LogicCharacter character = LogicPlaceAttackerCommand.PlaceAttacker(m_npcAvatar, (LogicCharacterData)slot.GetData(), m_level,
																						   i_placePositionX << 9,
																						   i_placePositionY << 9);

						if (character == null)
						{
							return false;
						}

						if (!b_unitsDeployStarted)
						{
							character.GetListener().MapUnlocked();
						}

						character.GetCombatComponent().SetPreferredTarget(m_buildingClass, 100, false);

						b_unitsDeployStarted = true;

						return true;
					}
				}
			}

			return false;
		}

		public void Tick()
		{
			if (!b_unitsDeployed)
			{
				i_nextUnit -= 64;

				if (i_nextUnit <= 0)
				{
					b_unitsDeployed = !PlaceOneUnit();
					i_nextUnit = 200;
				}
			}
		}
	}
}