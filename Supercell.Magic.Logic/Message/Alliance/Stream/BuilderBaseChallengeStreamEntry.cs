namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class BuilderBaseChallengeStreamEntry : StreamEntry
    {
        private string m_message;
        private string m_value104;
        private int m_value120;
        private int m_value128;
        private bool m_closed;
        private int m_validityInSeconds;

        public BuilderBaseChallengeStreamEntry()
        {
            this.m_value104 = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadString(900000);
            this.m_value104 = stream.ReadStringReference(900000);
            this.m_value120 = stream.ReadVInt();
            this.m_value128 = stream.ReadVInt();
            this.m_closed = stream.ReadBoolean();
            this.m_validityInSeconds = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_message);
            encoder.WriteStringReference(this.m_value104);
            encoder.WriteVInt(this.m_value120);
            encoder.WriteVInt(this.m_value128);
            encoder.WriteBoolean(this.m_closed);
            encoder.WriteVInt(this.m_validityInSeconds);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_message = null;
            this.m_value104 = string.Empty;
            this.m_value120 = 0;
            this.m_value128 = 0;
            this.m_closed = false;
            this.m_validityInSeconds = 0;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public bool GetClosed()
        {
            return this.m_closed;
        }

        public void SetClosed(bool value)
        {
            this.m_closed = value;
        }

        public int GetValidityInSeconds()
        {
            return this.m_validityInSeconds;
        }

        public void SetValidityInSeconds(int value)
        {
            this.m_validityInSeconds = value;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.BUILDER_BASE_CHALLENGE;
        }
    }
}