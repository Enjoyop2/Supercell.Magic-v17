namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class WarSignupStreamEntry : StreamEntry
    {
        private string m_message;
        private AllianceStreamEntryWarSignupSet m_signups;

        public WarSignupStreamEntry()
        {
            this.m_message = string.Empty;
            this.m_signups = new AllianceStreamEntryWarSignupSet();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadStringReference(900000);

            this.m_signups = null;
            if (stream.ReadBoolean())
            {
                this.m_signups = new AllianceStreamEntryWarSignupSet();
                this.m_signups.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_message);

            if (this.m_signups != null)
            {
                encoder.WriteBoolean(true);
                this.m_signups.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_message = string.Empty;
            this.m_signups = new AllianceStreamEntryWarSignupSet();
        }

        public AllianceStreamEntryWarSignupSet GetSignups() => this.m_signups;

        public void SetSignups(AllianceStreamEntryWarSignupSet value) => this.m_signups = value;

        public void SetMessage(string value) => this.m_message = value;

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.WAR_SIGNUP;
        }
    }
}
