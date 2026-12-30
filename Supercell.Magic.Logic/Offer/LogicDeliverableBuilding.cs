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

		private int i_buildingLevel;
		private int i_buildingCount;

		public override void Destruct()
		{
			base.Destruct();

			m_buildingData = null;
			i_buildingCount = 0;
			i_buildingLevel = 0;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_buildingLevel = stream.ReadVInt();
			m_buildingData = (LogicBuildingData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
			i_buildingCount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_buildingLevel);
			ByteStreamHelper.WriteDataReference(encoder, m_buildingData);
			encoder.WriteVInt(i_buildingCount);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "building", m_buildingData);

			jsonObject.Put("buildingNumber", new LogicJSONNumber(i_buildingCount));
			jsonObject.Put("buildingLevel", new LogicJSONNumber(i_buildingLevel));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_buildingData = (LogicBuildingData)LogicJSONHelper.GetLogicData(jsonObject, "building");
			i_buildingCount = LogicJSONHelper.GetInt(jsonObject, "buildingNumber", 0);
			i_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", 0);

			if (m_buildingData.IsHeroBarrack())
			{
				i_buildingLevel = LogicMath.Clamp(i_buildingLevel, 0, m_buildingData.GetHeroData().GetUpgradeLevelCount() - 1);
				i_buildingCount = i_buildingLevel > 0 ? 1 : 0;
			}
			else
			{
				i_buildingLevel = LogicMath.Clamp(i_buildingLevel, 0, m_buildingData.GetUpgradeLevelCount() - 1);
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
				return LogicRevokeHelper.RevokeBuilding(level, m_buildingData, i_buildingLevel);
			}

			if (IsAvailable(level, 0))
			{
				level.AddUnplacedBuilding(new LogicDataSlot(m_buildingData, i_buildingLevel));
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

			if ((placedBuildingCount >= unlockedBuildingCount || i_buildingCount != 0) &&
				(i_buildingCount != placedBuildingCount + 1 || i_buildingCount > unlockedBuildingCount))
			{
				return false;
			}

			return i_buildingLevel <= (m_buildingData.IsHeroBarrack()
				? m_buildingData.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel)
				: m_buildingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			LogicDeliverableBundle logicDeliverableBundle = new LogicDeliverableBundle();

			if (m_buildingData.IsWorkerBuilding())
			{
				LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_buildingData.GetBuildResource(0),
												 LogicDataTables.GetGlobals().GetWorkerCostForWorkerCount(i_buildingCount - 1));
			}
			else if (m_buildingData.IsHeroBarrack())
			{
				LogicHeroData heroData = m_buildingData.GetHeroData();

				LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_buildingData.GetBuildResource(0), m_buildingData.GetBuildCost(0, level));

				for (int i = 1; heroData != null && i <= i_buildingLevel; i++)
				{
					LogicDeliverableBuilding.AddCost(logicDeliverableBundle, heroData.GetUpgradeResource(i), heroData.GetUpgradeCost(i, level));
				}
			}
			else
			{
				for (int i = 0; i <= i_buildingLevel; i++)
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
			return i_buildingLevel;
		}

		public void SetBuildingLevel(int value)
		{
			i_buildingLevel = value;
		}

		public int GetBuildingCount()
		{
			return i_buildingCount;
		}

		public void SetBuildingCount(int value)
		{
			i_buildingCount = value;
		}
	}
}