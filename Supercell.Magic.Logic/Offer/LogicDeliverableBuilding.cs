using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableBuilding : LogicDeliverable
	{
		private LogicBuildingData m_buildingData;

		private int m_buildingLevel;
		private int m_buildingCount;

		public override void Destruct()
		{
			base.Destruct();

			m_buildingData = null;
			m_buildingCount = 0;
			m_buildingLevel = 0;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_buildingLevel = stream.ReadVInt();
			m_buildingData = (LogicBuildingData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
			m_buildingCount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_buildingLevel);
			ByteStreamHelper.WriteDataReference(encoder, m_buildingData);
			encoder.WriteVInt(m_buildingCount);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "building", m_buildingData);

			jsonObject.Put("buildingNumber", new LogicJSONNumber(m_buildingCount));
			jsonObject.Put("buildingLevel", new LogicJSONNumber(m_buildingLevel));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_buildingData = (LogicBuildingData)LogicJSONHelper.GetLogicData(jsonObject, "building");
			m_buildingCount = LogicJSONHelper.GetInt(jsonObject, "buildingNumber", 0);
			m_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", 0);

			if (m_buildingData.IsHeroBarrack())
			{
				m_buildingLevel = LogicMath.Clamp(m_buildingLevel, 0, m_buildingData.GetHeroData().GetUpgradeLevelCount() - 1);
				m_buildingCount = m_buildingLevel > 0 ? 1 : 0;
			}
			else
			{
				m_buildingLevel = LogicMath.Clamp(m_buildingLevel, 0, m_buildingData.GetUpgradeLevelCount() - 1);
			}
		}

		public override int GetDeliverableType()
		{
			return 2;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeBuilding(level, m_buildingData, m_buildingLevel);
			}

			if (IsAvailable(level, 0))
			{
				level.AddUnplacedBuilding(new LogicDataSlot(m_buildingData, m_buildingLevel));
				return true;
			}

			return false;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			if (m_buildingData.IsTownHall() || m_buildingData.IsTownHallVillage2())
			{
				return false;
			}

			int placedBuildingCount = level.GetPurchasedBuildingCountPerData(m_buildingData, m_buildingData.GetVillageType()) + count;
			int townHallLevel = m_buildingData.GetVillageType() == 1
				? level.GetHomeOwnerAvatar().GetVillage2TownHallLevel()
				: level.GetHomeOwnerAvatar().GetTownHallLevel();
			int unlockedBuildingCount = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(m_buildingData);

			if ((placedBuildingCount >= unlockedBuildingCount || m_buildingCount != 0) &&
				(m_buildingCount != placedBuildingCount + 1 || m_buildingCount > unlockedBuildingCount))
			{
				return false;
			}

			return m_buildingLevel <= (m_buildingData.IsHeroBarrack()
				? m_buildingData.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel)
				: m_buildingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			LogicDeliverableBundle logicDeliverableBundle = new LogicDeliverableBundle();

			if (m_buildingData.IsWorkerBuilding())
			{
				LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_buildingData.GetBuildResource(0),
												 LogicDataTables.GetGlobals().GetWorkerCostForWorkerCount(m_buildingCount - 1));
			}
			else if (m_buildingData.IsHeroBarrack())
			{
				LogicHeroData heroData = m_buildingData.GetHeroData();

				LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_buildingData.GetBuildResource(0), m_buildingData.GetBuildCost(0, level));

				for (int i = 1; heroData != null && i <= m_buildingLevel; i++)
				{
					LogicDeliverableBuilding.AddCost(logicDeliverableBundle, heroData.GetUpgradeResource(i), heroData.GetUpgradeCost(i, level));
				}
			}
			else
			{
				for (int i = 0; i <= m_buildingLevel; i++)
				{
					LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_buildingData.GetBuildResource(i), m_buildingData.GetBuildCost(i, level));
				}
			}

			return logicDeliverableBundle;
		}

		internal static void AddCost(LogicDeliverableBundle bundle, LogicResourceData resourceData, int cost)
		{
			if (resourceData.IsPremiumCurrency())
			{
				LogicDeliverableDiamonds diamonds = new LogicDeliverableDiamonds();

				diamonds.SetResourceData(resourceData);
				diamonds.SetResourceAmount(cost);
				diamonds.SetSource(8);
				bundle.AddDeliverable(diamonds);
			}
			else
			{
				bundle.AddResources(resourceData, cost);
			}
		}

		public override LogicData GetData()
		{
			return m_buildingData;
		}

		public LogicBuildingData GetBuildingData()
		{
			return m_buildingData;
		}

		public void SetBuildingData(LogicBuildingData data)
		{
			m_buildingData = data;
		}

		public int GetBuildingLevel()
		{
			return m_buildingLevel;
		}

		public void SetBuildingLevel(int value)
		{
			m_buildingLevel = value;
		}

		public int GetBuildingCount()
		{
			return m_buildingCount;
		}

		public void SetBuildingCount(int value)
		{
			m_buildingCount = value;
		}
	}
}