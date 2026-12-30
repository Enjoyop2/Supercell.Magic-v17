using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableSkin: a skin for a hero.</summary>
	public class LogicDeliverableSkin : LogicDeliverable
	{
		private LogicSkinData m_skinData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_skinData = (LogicSkinData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_skinData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			LogicJSONHelper.SetLogicData(jsonObject, "skin", m_skinData);
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_skinData = (LogicSkinData)LogicJSONHelper.GetLogicData(jsonObject, "skin");
		}

		public override int GetDeliverableType()
		{
			return 9;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeSkin(level, m_skinData);
			}

			level.AddSkin(m_skinData);
			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return !level.HasSkin(m_skinData);
		}

		public override bool IsRevokable()
		{
			return true;
		}

		public override LogicData GetData()
		{
			return m_skinData;
		}

		public LogicSkinData GetSkinData()
		{
			return m_skinData;
		}

		public void SetSkinData(LogicSkinData data)
		{
			m_skinData = data;
		}
	}
}