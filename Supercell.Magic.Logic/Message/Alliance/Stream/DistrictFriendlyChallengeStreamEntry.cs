using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DistrictFriendlyChallengeStreamEntry : StreamEntry
	{
		private int i_value148;
		private LogicLong m_value136;
		private string s_value96;
		private bool b_value144;
		private int i_value152;
		private string s_value112;
		private LogicData m_value128;

		public DistrictFriendlyChallengeStreamEntry()
		{
			s_value96 = string.Empty;
			s_value112 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value148 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value136 = stream.ReadLong();
			}

			s_value96 = stream.ReadStringReference(900000);
			b_value144 = stream.ReadBoolean();
			i_value152 = stream.ReadVInt();
			s_value112 = stream.ReadStringReference(900000);
			m_value128 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_value148);

			if (m_value136 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value136);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteStringReference(s_value96);
			encoder.WriteBoolean(b_value144);
			encoder.WriteVInt(i_value152);
			encoder.WriteStringReference(s_value112);
			ByteStreamHelper.WriteDataReference(encoder, m_value128);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value148 = 0;
			m_value136 = null;
			s_value96 = string.Empty;
			b_value144 = false;
			i_value152 = 0;
			s_value112 = string.Empty;
			m_value128 = null;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE;
		}
	}
}