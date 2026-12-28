namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>The player removes their own request for troops.</summary>
    public class RemoveAllianceDonateStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17832;

        private LogicLong m_streamEntryId;

        public RemoveAllianceDonateStreamEntryMessage() : this(0)
        {
            // RemoveAllianceDonateStreamEntryMessage.
        }

        public RemoveAllianceDonateStreamEntryMessage(short messageVersion) : base(messageVersion)
        {
            // RemoveAllianceDonateStreamEntryMessage.
        }

        public override void Decode()
        {
            // v17.360.13 RemoveAllianceDonateStreamEntryMessage::decode (0x100C611C0)
            base.Decode();

            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            // v17.360.13 RemoveAllianceDonateStreamEntryMessage::encode (0x100C61168)
            base.Encode();

            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }
        }

        public override short GetMessageType()
        {
            return RemoveAllianceDonateStreamEntryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntryId = null;
        }

        public void SetStreamEntryId(LogicLong value)
        {
            this.m_streamEntryId = value;
        }
    }
}
