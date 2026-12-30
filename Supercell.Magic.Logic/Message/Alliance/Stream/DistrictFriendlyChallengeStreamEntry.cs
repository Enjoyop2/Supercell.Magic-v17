using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DistrictFriendlyChallengeStreamEntry : StreamEntry
	{
		private int m_value148;
		private LogicLong m_value136;
		private string m_value96;
		private bool m_value144;
		private int m_value152;
		private string m_value112;
		private LogicData m_value128;

		public DistrictFriendlyChallengeStreamEntry()
		{
			m_value96 = string.Empty;
			m_value112 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value148 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value136 = stream.ReadLong();
			}

			m_value96 = stream.ReadStringReference(900000);
			m_value144 = stream.ReadBoolean();
			m_value152 = stream.ReadVInt();
			m_value112 = stream.ReadStringReference(900000);
			m_value128 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_value148);

			if (m_value136 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value136);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteStringReference(m_value96);
			encoder.WriteBoolean(m_value144);
			encoder.WriteVInt(m_value152);
			encoder.WriteStringReference(m_value112);
			ByteStreamHelper.WriteDataReference(encoder, m_value128);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value148 = 0;
			m_value136 = null;
			m_value96 = string.Empty;
			m_value144 = false;
			m_value152 = 0;
			m_value112 = string.Empty;
			m_value128 = null;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE;
		}
	}
}