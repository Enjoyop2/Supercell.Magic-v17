using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChatToAllianceStreamMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14466;

		private string s_message;
		private bool b_pinned;
		private LogicArrayList<ChatTagMeta> m_chatTags;

		public ChatToAllianceStreamMessage() : this(0)
		{
			// ChatToAllianceStreamMessage.
		}

		public ChatToAllianceStreamMessage(short messageVersion) : base(messageVersion)
		{
			// ChatToAllianceStreamMessage.
		}

		public override void Decode()
		{
			base.Decode();

			s_message = m_stream.ReadString(900000);
			b_pinned = m_stream.ReadBoolean();

			int count = m_stream.ReadVInt();

			if (count > 5)
			{
				Debugger.Error("Too many chat tags provided in decode");
			}

			if (count > 0)
			{
				m_chatTags = new LogicArrayList<ChatTagMeta>(count);

				for (int i = 0; i < count; i++)
				{
					ChatTagMeta chatTagMeta = new ChatTagMeta();
					chatTagMeta.Decode(m_stream);
					m_chatTags.Add(chatTagMeta);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_message);
			m_stream.WriteBoolean(b_pinned);

			if (m_chatTags != null)
			{
				m_stream.WriteVInt(m_chatTags.Size());

				for (int i = 0; i < m_chatTags.Size(); i++)
				{
					m_chatTags[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteVInt(0);
			}
		}

		public override short GetMessageType()
		{
			return ChatToAllianceStreamMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			b_pinned = false;
			m_chatTags = null;
		}

		public string RemoveMessage()
		{
			string tmp = s_message;
			s_message = null;
			return tmp;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public bool IsPinned()
		{
			return b_pinned;
		}

		public void SetPinned(bool value)
		{
			b_pinned = value;
		}

		public LogicArrayList<ChatTagMeta> RemoveChatTags()
		{
			LogicArrayList<ChatTagMeta> tmp = m_chatTags;
			m_chatTags = null;
			return tmp;
		}

		public void SetChatTags(LogicArrayList<ChatTagMeta> value)
		{
			m_chatTags = value;
		}
	}
}