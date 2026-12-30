using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class PlayerWarningStreamEntry : AvatarStreamEntry
	{
		private string s_value56;
		private string s_value48;
		private string s_value64;
		private bool b_value72;
		private LogicLong m_value80;
		private int i_value88;

		public PlayerWarningStreamEntry()
		{
			i_value88 = 6;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_value56 = stream.ReadString(900000);
			s_value48 = stream.ReadString(900000);
			s_value64 = stream.ReadString(900000);
			b_value72 = stream.ReadBoolean();
			m_value80 = stream.ReadLong();
			i_value88 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_value56);
			encoder.WriteString(s_value48);
			encoder.WriteString(s_value64);
			encoder.WriteBoolean(b_value72);
			encoder.WriteLong(m_value80);
			encoder.WriteInt(i_value88);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_value56 = null;
			s_value48 = null;
			s_value64 = null;
			b_value72 = false;
			m_value80 = null;
			i_value88 = 6;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.PLAYER_WARNING;
		}
	}
}