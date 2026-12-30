using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableBuildingPart: a part of the player house in the clan capital.</summary>
	public class LogicDeliverableBuildingPart : LogicDeliverable
	{
		private LogicBuildingPartData m_buildingPartData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_buildingPartData = (LogicBuildingPartData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_buildingPartData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			LogicJSONHelper.SetLogicData(jsonObject, "buildingPart", m_buildingPartData);
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_buildingPartData = (LogicBuildingPartData)LogicJSONHelper.GetLogicData(jsonObject, "buildingPart");
		}

		public override int GetDeliverableType()
		{
			return 13;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeBuildingPart(level, m_buildingPartData);
			}

			level.GetPlayerAvatar().SetBuildingPartOwned(m_buildingPartData, true);
			level.GetHomeOwnerAvatar().GetChangeListener().CommodityCountChanged(0, m_buildingPartData, 1);
			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return !level.GetPlayerAvatar().IsBuildingPartOwned(m_buildingPartData);
		}

		public override LogicData GetData()
		{
			return m_buildingPartData;
		}

		public LogicBuildingPartData GetBuildingPartData()
		{
			return m_buildingPartData;
		}

		public void SetBuildingPartData(LogicBuildingPartData data)
		{
			m_buildingPartData = data;
		}
	}
}