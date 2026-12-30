using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class LeftAllianceMemberEntry
	{
		private string s_value8;

		private LogicLong m_value0;

		public LeftAllianceMemberEntry()
		{
			s_value8 = string.Empty;
		}

		public void Decode(ByteStream stream)
		{
			s_value8 = stream.ReadStringReference(1024);

			if (stream.ReadBoolean())
			{
				m_value0 = stream.ReadLong();
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteStringReference(s_value8);

			if (m_value0 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value0);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			s_value8 = string.Empty;
			m_value0 = null;
		}
	}
}