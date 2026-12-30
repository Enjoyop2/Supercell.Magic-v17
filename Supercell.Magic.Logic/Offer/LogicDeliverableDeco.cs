using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableDeco : LogicDeliverable
	{
		private LogicDecoData m_decoData;

		public override void Destruct()
		{
			base.Destruct();
			m_decoData = null;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_decoData = (LogicDecoData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.DECO);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_decoData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			LogicJSONHelper.SetLogicData(jsonObject, "decoration", m_decoData);
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_decoData = (LogicDecoData)LogicJSONHelper.GetLogicData(jsonObject, "decoration");
		}

		public override int GetDeliverableType()
		{
			return 3;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeDeco(level, m_decoData);
			}

			if (IsAvailable(level, 0))
			{
				level.AddUnplacedBuilding(new LogicDataSlot(m_decoData, 0));
				return true;
			}

			return false;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsRevokable()
		{
			return true;
		}

		public override LogicData GetData()
		{
			return m_decoData;
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return level.GetPurchasedDecoCountPerData(m_decoData, m_decoData.GetVillageType()) < m_decoData.GetMaxCount();
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			LogicDeliverableBundle logicDeliverableBundle = new LogicDeliverableBundle();
			LogicDeliverableBuilding.AddCost(logicDeliverableBundle, m_decoData.GetBuildResource(), m_decoData.GetBuildCost());
			return logicDeliverableBundle;
		}

		public LogicDecoData GetDecorationData()
		{
			return m_decoData;
		}

		public void SetDecorationData(LogicDecoData data)
		{
			m_decoData = data;
		}
	}
}