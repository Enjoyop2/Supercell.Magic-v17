using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableBooster: magic items.</summary>
	public class LogicDeliverableBooster : LogicDeliverable
	{
		private LogicBoosterData m_boosterData;
		private int m_boosterAmount;
		private int m_source;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_source = stream.ReadVInt();
			m_boosterData = (LogicBoosterData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
			m_boosterAmount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_source);
			ByteStreamHelper.WriteDataReference(encoder, m_boosterData);
			encoder.WriteVInt(m_boosterAmount);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "magicItem", m_boosterData);
			jsonObject.Put("magicItemAmount", new LogicJSONNumber(m_boosterAmount));
			jsonObject.Put("source", new LogicJSONNumber(m_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_boosterData = (LogicBoosterData)LogicJSONHelper.GetLogicData(jsonObject, "magicItem");
			m_boosterAmount = LogicJSONHelper.GetInt(jsonObject, "magicItemAmount");
			m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
		}

		public override int GetDeliverableType()
		{
			return 8;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				LogicRevokeHelper.RevokeBooster(level, m_boosterData, m_boosterAmount);
				return true;
			}

			LogicAvatar playerAvatar = level.GetPlayerAvatar();
			int count = playerAvatar.GetBoosterCount(m_boosterData) + m_boosterAmount;

			playerAvatar.SetBoosterCount(m_boosterData, count);
			level.GetHomeOwnerAvatar().GetChangeListener().CommodityCountChanged(0, m_boosterData, count);

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return !checkLimits || level.GetPlayerAvatar().GetBoosterCount(m_boosterData) + m_boosterAmount <= m_boosterData.GetMaxItems();
		}

		public override bool IsRevokable()
		{
			return true;
		}

		public override LogicData GetData()
		{
			return m_boosterData;
		}

		public LogicBoosterData GetBoosterData()
		{
			return m_boosterData;
		}

		public void SetBoosterData(LogicBoosterData data)
		{
			m_boosterData = data;
		}

		public int GetBoosterAmount()
		{
			return m_boosterAmount;
		}

		public void SetBoosterAmount(int value)
		{
			m_boosterAmount = value;
		}

		public int GetSource()
		{
			return m_source;
		}

		public void SetSource(int value)
		{
			m_source = value;
		}
	}
}