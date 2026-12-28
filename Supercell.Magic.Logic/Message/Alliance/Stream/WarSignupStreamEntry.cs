namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class WarSignupStreamEntry : StreamEntry
    {
        private string m_value104;
        private AllianceStreamEntryWarSignupSet m_value96;

        public WarSignupStreamEntry()
        {
            this.m_value104 = string.Empty;
            this.m_value96 = new AllianceStreamEntryWarSignupSet();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value104 = stream.ReadStringReference(900000);

            if (stream.ReadBoolean())
            {
                this.m_value96 = new AllianceStreamEntryWarSignupSet();
                this.m_value96.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_value104);

            if (this.m_value96 != null)
            {
                encoder.WriteBoolean(true);
                this.m_value96.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value104 = string.Empty;
            this.m_value96 = new AllianceStreamEntryWarSignupSet();
        }

        public AllianceStreamEntryWarSignupSet GetValue96() => this.m_value96;

        public void SetValue96(AllianceStreamEntryWarSignupSet value) => this.m_value96 = value;

        public void SetValue104(string value) => this.m_value104 = value;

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
