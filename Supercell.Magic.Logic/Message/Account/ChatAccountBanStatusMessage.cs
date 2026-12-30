using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class ChatAccountBanStatusMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23076;

		private int m_value156;
		private int m_value152;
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

			m_value156 = m_stream.ReadInt();
			m_value152 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadLongLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_value156);
			m_stream.WriteVInt(m_value152);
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

			m_value156 = 0;
			m_value152 = 0;
			m_value144 = 0;
		}
	}
}