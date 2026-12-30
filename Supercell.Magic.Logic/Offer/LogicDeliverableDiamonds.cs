using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableDiamonds: free gems. The source says what they are for.</summary>
	public class LogicDeliverableDiamonds : LogicDeliverableResource
	{
		private int m_source = -1;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_source = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_source);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			jsonObject.Put("source", new LogicJSONNumber(m_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_source = LogicJSONHelper.GetInt(jsonObject, "source", -1);
		}

		public override int GetDeliverableType()
		{
			return 11;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (!CanBeDeliver(level, false))
			{
				return false;
			}

			if (IsRevoke())
			{
				LogicRevokeHelper.RevokeDiamonds(level, GetResourceAmount());
			}
			else
			{
				((LogicClientAvatar)level.GetHomeOwnerAvatar()).AddFreeDiamonds(GetResourceAmount(), m_source);
			}

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return GetResourceData().IsPremiumCurrency() && m_source >= 0;
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			return null;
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