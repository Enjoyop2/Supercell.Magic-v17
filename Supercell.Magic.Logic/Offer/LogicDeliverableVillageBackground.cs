using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableVillageBackground: a scenery.</summary>
	public class LogicDeliverableVillageBackground : LogicDeliverable
	{
		private LogicVillageBackgroundData m_villageBackgroundData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_villageBackgroundData = (LogicVillageBackgroundData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_villageBackgroundData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			LogicJSONHelper.SetLogicData(jsonObject, "villageBackground", m_villageBackgroundData);
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_villageBackgroundData = (LogicVillageBackgroundData)LogicJSONHelper.GetLogicData(jsonObject, "villageBackground");
		}

		public override int GetDeliverableType()
		{
			return 12;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeScenery(level, m_villageBackgroundData);
			}

			level.AddVillageBackground(m_villageBackgroundData);
			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return !level.HasVillageBackground(m_villageBackgroundData, true);
		}

		public override bool IsRevokable()
		{
			return true;
		}

		public override LogicData GetData()
		{
			return m_villageBackgroundData;
		}

		public LogicVillageBackgroundData GetVillageBackgroundData()
		{
			return m_villageBackgroundData;
		}

		public void SetVillageBackgroundData(LogicVillageBackgroundData data)
		{
			m_villageBackgroundData = data;
		}
	}
}