using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DistrictFriendlyChallengeDoneStreamEntry : StreamEntry
	{
		private LogicLong m_value104;
		private LogicLong m_value128;
		private LogicData m_value152;
		private int i_value140;
		private string s_value112;
		private int i_value160;
		private LogicLong m_value96;
		private int i_value136;
		private int i_value144;
		private int i_value148;

		public DistrictFriendlyChallengeDoneStreamEntry()
		{
			s_value112 = string.Empty;
			i_value136 = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			if (stream.ReadBoolean())
			{
				m_value104 = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_value128 = stream.ReadLong();
			}

			m_value152 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
			i_value140 = stream.ReadVInt();
			s_value112 = stream.ReadStringReference(900000);
			i_value160 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value96 = stream.ReadLong();
			}

			i_value136 = stream.ReadVInt();
			i_value144 = stream.ReadVInt();
			i_value148 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			if (m_value104 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value104);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_value128 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value128);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			ByteStreamHelper.WriteDataReference(encoder, m_value152);
			encoder.WriteVInt(i_value140);
			encoder.WriteStringReference(s_value112);
			encoder.WriteVInt(i_value160);

			if (m_value96 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value96);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(i_value136);
			encoder.WriteVInt(i_value144);
			encoder.WriteVInt(i_value148);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value104 = null;
			m_value128 = null;
			m_value152 = null;
			i_value140 = 0;
			s_value112 = string.Empty;
			i_value160 = 0;
			m_value96 = null;
			i_value136 = -1;
			i_value144 = 0;
			i_value148 = 0;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE_DONE;
		}
	}
}