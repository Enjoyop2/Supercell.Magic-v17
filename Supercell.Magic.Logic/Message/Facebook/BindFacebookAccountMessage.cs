namespace Supercell.Magic.Logic.Message.Facebook
{
    using Supercell.Magic.Titan.Message;

    public class BindFacebookAccountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17135;

        private bool m_force;
        private string m_facebookId;
        private string m_authentificationToken;

        public BindFacebookAccountMessage() : this(0)
        {
            // BindFacebookAccountMessage.
        }

        public BindFacebookAccountMessage(short messageVersion) : base(messageVersion)
        {
            // BindFacebookAccountMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_force = this.m_stream.ReadBoolean();
            this.m_facebookId = this.m_stream.ReadString(900000);
            this.m_authentificationToken = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_force);
            this.m_stream.WriteString(this.m_facebookId);
            this.m_stream.WriteString(this.m_authentificationToken);
        }

        public override short GetMessageType()
        {
            return BindFacebookAccountMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_force = false;
            this.m_facebookId = null;
            this.m_authentificationToken = null;
        }

        public bool GetForce()
        {
            return this.m_force;
        }

        public void SetForce(bool value)
        {
            this.m_force = value;
        }

        public string RemoveFacebookId()
        {
            string tmp = this.m_facebookId;
            this.m_facebookId = null;
            return tmp;
        }

        public void SetFacebookId(string value)
        {
            this.m_facebookId = value;
        }

        public string RemoveAuthentificationToken()
        {
            string tmp = this.m_authentificationToken;
            this.m_authentificationToken = null;
            return tmp;
        }

        public void SetAuthentificationToken(string value)
        {
            this.m_authentificationToken = value;
        }
    }
}