using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class ChatAccountBanStatusMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23076;

		private int i_value156;
		private int i_value152;
		private long m_value144;

		public ChatAccountBanStatusMessage() : this(1)
		{
			// ChatAccountBanStatusMessage.
		}

		public ChatAccountBanStatusMessage(short messageVersion) : base(messageVersion)
		{
			// ChatAccountBanStatusMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_value156 = m_stream.ReadInt();
			i_value152 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadLongLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_value156);
			m_stream.WriteVInt(i_value152);
			m_stream.WriteLongLong(m_value144);
		}

		public override short GetMessageType()
		{
			return ChatAccountBanStatusMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value156 = 0;
			i_value152 = 0;
			m_value144 = 0;
		}
	}
}