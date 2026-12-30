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
		private int
			i_boosterAmount,
			i_source;

		private LogicBoosterData m_boosterData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_source = stream.ReadVInt();
			m_boosterData = (LogicBoosterData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
			i_boosterAmount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_source);
			ByteStreamHelper.WriteDataReference(encoder, m_boosterData);
			encoder.WriteVInt(i_boosterAmount);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "magicItem", m_boosterData);
			jsonObject.Put("magicItemAmount", new LogicJSONNumber(i_boosterAmount));
			jsonObject.Put("source", new LogicJSONNumber(i_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_boosterData = (LogicBoosterData)LogicJSONHelper.GetLogicData(jsonObject, "magicItem");
			i_boosterAmount = LogicJSONHelper.GetInt(jsonObject, "magicItemAmount");
			i_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
		}

		public override int GetDeliverableType() =>
			8;

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				LogicRevokeHelper.RevokeBooster(level, m_boosterData, i_boosterAmount);
				return true;
			}

			LogicAvatar playerAvatar = level.GetPlayerAvatar();
			int count = playerAvatar.GetBoosterCount(m_boosterData) + i_boosterAmount;

			playerAvatar.SetBoosterCount(m_boosterData, count);
			level.GetHomeOwnerAvatar().GetChangeListener().CommodityCountChanged(0, m_boosterData, count);

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits) =>
			!checkLimits || level.GetPlayerAvatar().GetBoosterCount(m_boosterData) + i_boosterAmount <= m_boosterData.GetMaxItems();

		public override bool IsRevokable() =>
			true;

		public override LogicData GetData() =>
			m_boosterData;

		public LogicBoosterData GetBoosterData() =>
			m_boosterData;

		public void SetBoosterData(LogicBoosterData data)
		{
			m_boosterData = data;
		}

		public int GetBoosterAmount() =>
			i_boosterAmount;

		public void SetBoosterAmount(int value)
		{
			i_boosterAmount = value;
		}

		public int GetSource() =>
			i_source;

		public void SetSource(int value)
		{
			i_source = value;
		}
	}
}