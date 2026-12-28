namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class ChatToAllianceStreamMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14466;

        private string m_message;
        private bool m_pinned;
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

            this.m_message = this.m_stream.ReadString(900000);
            this.m_pinned = this.m_stream.ReadBoolean();

            int count = this.m_stream.ReadVInt();

            if (count > 5)
            {
                Debugger.Error("Too many chat tags provided in decode");
            }

            if (count > 0)
            {
                this.m_chatTags = new LogicArrayList<ChatTagMeta>(count);

                for (int i = 0; i < count; i++)
                {
                    ChatTagMeta chatTagMeta = new ChatTagMeta();
                    chatTagMeta.Decode(this.m_stream);
                    this.m_chatTags.Add(chatTagMeta);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_message);
            this.m_stream.WriteBoolean(this.m_pinned);

            if (this.m_chatTags != null)
            {
                this.m_stream.WriteVInt(this.m_chatTags.Size());

                for (int i = 0; i < this.m_chatTags.Size(); i++)
                {
                    this.m_chatTags[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteVInt(0);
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

            this.m_message = null;
            this.m_pinned = false;
            this.m_chatTags = null;
        }

        public string RemoveMessage()
        {
            string tmp = this.m_message;
            this.m_message = null;
            return tmp;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public bool IsPinned()
        {
            return this.m_pinned;
        }

        public void SetPinned(bool value)
        {
            this.m_pinned = value;
        }

        public LogicArrayList<ChatTagMeta> RemoveChatTags()
        {
            LogicArrayList<ChatTagMeta> tmp = this.m_chatTags;
            this.m_chatTags = null;
            return tmp;
        }

        public void SetChatTags(LogicArrayList<ChatTagMeta> value)
        {
            this.m_chatTags = value;
        }
    }
}