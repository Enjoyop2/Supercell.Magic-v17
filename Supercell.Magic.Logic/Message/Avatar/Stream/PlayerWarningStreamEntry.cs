using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class PlayerWarningStreamEntry : AvatarStreamEntry
	{
		private string m_value56;
		private string m_value48;
		private string m_value64;
		private bool m_value72;
		private LogicLong m_value80;
		private int m_value88;

		public PlayerWarningStreamEntry()
		{
			m_value88 = 6;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value56 = stream.ReadString(900000);
			m_value48 = stream.ReadString(900000);
			m_value64 = stream.ReadString(900000);
			m_value72 = stream.ReadBoolean();
			m_value80 = stream.ReadLong();
			m_value88 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_value56);
			encoder.WriteString(m_value48);
			encoder.WriteString(m_value64);
			encoder.WriteBoolean(m_value72);
			encoder.WriteLong(m_value80);
			encoder.WriteInt(m_value88);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value56 = null;
			m_value48 = null;
			m_value64 = null;
			m_value72 = false;
			m_value80 = null;
			m_value88 = 6;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.PLAYER_WARNING;
		}
	}
}