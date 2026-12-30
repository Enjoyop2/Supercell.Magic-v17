using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Mission
{
	public class LogicMission
	{
		private const int CATEGORY_VILLAGER_APPRENTICES = 11;

		private LogicLevel m_level;
		private LogicMissionData m_data;

		private int m_progress;
		private int m_requireProgress;

		private bool m_finished;

		public LogicMission(LogicMissionData data, LogicLevel level)
		{
			if (data == null)
			{
				Debugger.Error("LogicMission::constructor - pData is NULL!");
			}

			m_data = data;
			m_level = level;
			m_requireProgress = 1;

			switch (data.GetMissionType())
			{
				case 1:
				case 14:
				case 15:
				case 16:
				case 17:
					m_requireProgress = 2;
					break;
				case 0:
				case 4:
					m_requireProgress = data.GetBuildBuildingCount();
					break;
				case 3:
					m_requireProgress = data.GetTrainTroopCount();
					break;
			}
		}

		public void Destruct()
		{
			m_data = null;
			m_level = null;
			m_progress = 0;
			m_requireProgress = 0;
		}

		public int GetMissionType()
		{
			return m_data.GetMissionType();
		}

		public LogicMissionData GetMissionData()
		{
			return m_data;
		}

		public int GetProgress()
		{
			return m_progress;
		}

		public void RefreshProgress()
		{
			LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManager();

			switch (m_data.GetMissionType())
			{
				case 0:
				case 4:
					m_progress = 0;

					if (m_level.GetState() == 1)
					{
						LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

						for (int i = 0; i < gameObjects.Size(); i++)
						{
							LogicBuilding building = (LogicBuilding)gameObjects[i];

							if (building.GetBuildingData() == m_data.GetBuildBuildingData() && (!building.IsConstructing() || building.IsUpgrading()) &&
								building.GetUpgradeLevel() >= m_data.GetBuildBuildingLevel())
							{
								++m_progress;
							}
						}
					}

					break;
				case 3:
					m_progress = m_level.GetPlayerAvatar().GetUnitsTotalCapacity();
					break;
				case 5:
					if (m_level.GetPlayerAvatar().GetNameSetByUser())
					{
						m_progress = 1;
					}

					break;
				case 11:
					m_progress = 0;

					if (m_level.GetState() == 1)
					{
						LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(LogicGameObjectType.VILLAGE_OBJECT);

						for (int i = 0; i < gameObjects.Size(); i++)
						{
							LogicVillageObject villageObject = (LogicVillageObject)gameObjects[i];

							if (villageObject.GetVillageObjectData() == m_data.GetFixVillageObjectData() &&
								villageObject.GetUpgradeLevel() >= m_data.GetBuildBuildingLevel())
							{
								++m_progress;
							}
						}
					}

					break;
				case 12:
					m_progress = 0;

					if (m_level.GetState() == 1 && m_level.GetVillageType() == 1)
					{
						++m_progress;
					}

					break;
				case 13:
					m_progress = 0;

					if (m_level.GetState() == 1)
					{
						LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

						for (int i = 0; i < gameObjects.Size(); i++)
						{
							LogicBuilding building = (LogicBuilding)gameObjects[i];

							if (building.GetBuildingData() == m_data.GetBuildBuildingData() && !building.IsLocked())
							{
								++m_progress;
							}
						}
					}

					break;
				case 15:
					m_progress = 0;

					if (m_level.GetState() == 1 && m_level.GetVillageType() == 1)
					{
						if (m_level.GetPlayerAvatar().GetUnitUpgradeLevel(m_data.GetCharacterData()) > 0)
						{
							m_progress = 2;
						}
					}

					break;
			}

			if (m_progress >= m_requireProgress)
			{
				m_progress = m_requireProgress;
				Finished();
			}
		}

		public void StateChangeConfirmed()
		{
			switch (m_data.GetMissionType())
			{
				case 1:
					if (m_progress == 0)
					{
						m_level.GetGameMode().StartDefendState(LogicNpcAvatar.GetNpcAvatar(m_data.GetDefendNpcData(), m_level.GetPlayerAvatar().GetTownHallLevel()));
						m_progress = 1;
					}

					break;
				case 6:
				case 7:
				case 8:
				case 9:
				case 18:
				case 19:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
					m_progress = 1;
					Finished();

					break;
				case 14:
					m_progress += 1;
					break;
				case 17:
					if (m_progress == 1)
					{
						LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
						int duelScoreGain = LogicDataTables.GetGlobals().GetVillage2FirstVictoryTrophies();

						playerAvatar.DeliverBuilderBaseAttackReward(LogicDataTables.GetGlobals().GetVillage2FirstVictoryGold(), LogicDataTables.GetGlobals().GetVillage2FirstVictoryElixir(), 0, 0,
												   3, 6);
						playerAvatar.SetBuilderBaseTrophies(playerAvatar.GetBuilderBaseTrophies() + LogicDataTables.GetGlobals().GetVillage2FirstVictoryTrophies());
						playerAvatar.GetChangeListener().DuelScoreChanged(playerAvatar.GetAllianceId(), duelScoreGain, -1, false);

						m_progress = 2;
						Finished();
					}

					break;
			}
		}

		public void Finished()
		{
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (!playerAvatar.IsMissionCompleted(m_data))
			{
				playerAvatar.SetMissionCompleted(m_data, true);
				playerAvatar.GetChangeListener().CommodityCountChanged(0, m_data, 1);

				LogicData linkedMissionData = m_data.GetLinkedMissionData();

				if (linkedMissionData != null && !playerAvatar.IsMissionCompleted(linkedMissionData))
				{
					playerAvatar.SetMissionCompleted(linkedMissionData, true);
					playerAvatar.GetChangeListener().CommodityCountChanged(0, linkedMissionData, 1);
				}

				AddRewardUnits();

				LogicResourceData rewardResourceData = m_data.GetRewardResourceData();

				if (rewardResourceData != null)
				{
					playerAvatar.AddMissionResourceReward(rewardResourceData, m_data.GetRewardResourceCount());
				}

				int rewardXp = m_data.GetRewardXp();

				if (rewardXp > 0)
				{
					playerAvatar.XpGainHelper(rewardXp);
				}

				if (m_data.GetLinkedReengagementStep() != 0)
				{
					m_level.GetReengagementManager().FinishPart(m_data.GetLinkedReengagementStep());
				}

				if (m_data.GetMissionCategory() == LogicMission.CATEGORY_VILLAGER_APPRENTICES)
				{
					LogicBuildingData villagerApprenticeHQData = LogicDataTables.GetVillagerApprenticeHQData();

					if (m_level.GetGameObjectManagerAt(0).GetGameObjectCountByData(villagerApprenticeHQData) == 0 &&
						m_level.GetUnplacedBuildingCountPerData(villagerApprenticeHQData) <= 0)
					{
						m_level.AddUnplacedBuilding(new LogicDataSlot(villagerApprenticeHQData, 0));
					}
				}
			}

			m_finished = true;
		}

		public bool CanActivate()
		{
			int category = m_data.GetMissionCategory();

			if (category == 1 || category == 4 || m_data.GetVillageType() != m_level.GetVillageType())
			{
				return false;
			}

			int reengagementStep = m_data.GetLinkedReengagementStep();

			if (reengagementStep != 0 && !m_level.GetReengagementManager().IsPartActive(reengagementStep))
			{
				return false;
			}

			if (category != 2)
			{
				return true;
			}

			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null && homeOwnerAvatar.IsNpcAvatar() && m_level.GetVillageType() == 1)
			{
				return true;
			}

			LogicVillageObject shipyard = m_level.GetGameObjectManagerAt(0).GetShipyard();

			if (shipyard != null && shipyard.GetUpgradeLevel() == 0)
			{
				return false;
			}

			int missionType = m_data.GetMissionType();

			return missionType != 12 && missionType != 14 || m_level.GetState() != 1 || m_level.GetVillageType() != 0 || shipyard == null || !shipyard.IsConstructing();
		}

		public void Tick()
		{
			int missionType = m_data.GetMissionType();

			switch (missionType)
			{
				case 1:
					if (m_level.GetState() == 1 && m_progress == 1)
					{
						Finished();
					}

					break;
				case 2:
					if (m_level.GetHomeOwnerAvatar().IsNpcAvatar())
					{
						if (m_level.GetState() == 2)
						{
							Finished();
							m_level.GetGameListener().ShowTroopPlacementTutorial(m_data.GetCustomData());
						}
					}

					break;
				case 16:
					if (m_progress == 0)
					{
						if (m_level.GetHomeOwnerAvatar().IsNpcAvatar() && m_level.GetState() == 2)
						{
							m_progress = 1;
							m_level.GetGameListener().ShowTroopPlacementTutorial(m_data.GetCustomData());
						}
					}
					else if (m_progress == 1)
					{
						if (m_level.GetHomeOwnerAvatar().IsNpcAvatar() && m_level.GetState() == 2)
						{
							if (m_level.GetBattleLog().GetBattleEnded())
							{
								m_progress = 2;
								Finished();
							}
						}
					}

					break;
				case 17:
					if (m_level.GetState() == 1 && m_progress == 0)
					{
						m_progress = 1;
						StateChangeConfirmed();
					}

					break;
				case 26:
					if (m_level.GetHomeOwnerAvatar().IsAccountBound(LogicAvatar.ACCOUNT_BOUND_SUPERCELL_ID))
					{
						m_progress = 1;
						Finished();
					}

					break;
			}
		}

		public bool IsFinished()
		{
			return m_finished;
		}

		public void AddRewardUnits()
		{
			LogicCharacterData characterData = m_data.GetRewardCharacterData();

			if (characterData != null)
			{
				int characterCount = m_data.GetRewardCharacterCount();

				if (characterCount > 0)
				{
					LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
					LogicComponentFilter filter = new LogicComponentFilter();

					for (int i = 0; i < characterCount; i++)
					{
						filter.RemoveAllIgnoreObjects();

						while (true)
						{
							LogicUnitStorageComponent component =
								(LogicUnitStorageComponent)m_level.GetComponentManagerById(m_level.GetVillageType()).GetClosestComponent(0, 0, filter);

							if (component != null)
							{
								if (component.CanAddUnit(characterData))
								{
									playerAvatar.CommodityCountChangeHelper(0, characterData, 1);
									component.AddUnit(characterData);

									if (m_level.GetState() == 1 || m_level.GetState() == 3)
									{
										if (component.GetParentListener() != null)
										{
											component.GetParentListener().ExtraCharacterAdded(characterData, null);
										}
									}

									break;
								}

								filter.AddIgnoreObject(component.GetParent());
							}
							else
							{
								break;
							}
						}
					}
				}
			}
		}
	}
}