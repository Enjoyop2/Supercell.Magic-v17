using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamEntryWarSignup
	{
		private bool b_value8;
		private LogicLong m_avatarId;

		public void Decode(ByteStream stream)
		{
			b_value8 = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_avatarId = stream.ReadLong();
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(b_value8);

			if (m_avatarId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_avatarId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			b_value8 = false;
			m_avatarId = null;
		}

		public bool GetValue8()
		{
			return b_value8;
		}

		public void SetValue8(bool value)
		{
			b_value8 = value;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}
	}
}