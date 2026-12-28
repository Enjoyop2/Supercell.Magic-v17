namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public class HomeBattleReplayDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20537;

        private byte[] m_compressedReplayDataJSON;

        public HomeBattleReplayDataMessage() : this(0)
        {
            // HomeBattleReplayDataMessage.
        }

        public HomeBattleReplayDataMessage(short messageVersion) : base(messageVersion)
        {
            // HomeBattleReplayDataMessage.
        }

        public override void Decode()
        {
            base.Decode();
            this.m_compressedReplayDataJSON = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_compressedReplayDataJSON, this.GetCompressedReplayDataJSONLength());
        }

        public override short GetMessageType()
        {
            return HomeBattleReplayDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_compressedReplayDataJSON = null;
        }

        public byte[] RemoveCompressedReplayDataJSON()
        {
            byte[] tmp = this.m_compressedReplayDataJSON;
            this.m_compressedReplayDataJSON = null;
            return tmp;
        }

        public void SetCompressedReplayDataJSON(byte[] value)
        {
            this.m_compressedReplayDataJSON = value;
        }

        public int GetCompressedReplayDataJSONLength()
        {
            return this.m_compressedReplayDataJSON != null ? this.m_compressedReplayDataJSON.Length : 0;
        }
    }
}