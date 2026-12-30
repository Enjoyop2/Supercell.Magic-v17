using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceEventAvatarContribution
	{
		private string s_value24;

		private LogicLong m_value8;
		private long m_value16;

		public void Decode(ByteStream stream)
		{
			s_value24 = stream.ReadString(2048);

			if (stream.ReadBoolean())
			{
				m_value8 = stream.ReadLong();
			}

			m_value16 = stream.ReadVLong();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteString(s_value24);

			if (m_value8 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value8);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVLong(m_value16);
		}

		public void Destruct()
		{
			s_value24 = null;
			m_value8 = null;
			m_value16 = 0;
		}
	}
}