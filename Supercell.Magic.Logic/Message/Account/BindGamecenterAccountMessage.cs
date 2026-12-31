namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class BindGamecenterAccountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19470;

        private bool m_force;
        private string m_gamecenterId;
        private string m_url;
        private string m_bundleId;
        private byte[] m_signature;
        private byte[] m_salt;
        private byte[] m_timestamp;

        public BindGamecenterAccountMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public bool IsForce() => this.m_force;

        public void SetForce(bool value) => this.m_force = value;

        public string GetGamecenterId() => this.m_gamecenterId;

        public void SetGamecenterId(string value) => this.m_gamecenterId = value;

        public string GetUrl() => this.m_url;

        public void SetUrl(string value) => this.m_url = value;

        public string GetBundleId() => this.m_bundleId;

        public void SetBundleId(string value) => this.m_bundleId = value;

        public byte[] GetSignature() => this.m_signature;

        public void SetSignature(byte[] value) => this.m_signature = value;

        public byte[] GetSalt() => this.m_salt;

        public void SetSalt(byte[] value) => this.m_salt = value;

        public byte[] GetTimestamp() => this.m_timestamp;

        public void SetTimestamp(byte[] value) => this.m_timestamp = value;

        public override void Decode()
        {
            base.Decode();
            this.m_force = this.m_stream.ReadBoolean();
            this.m_gamecenterId = this.m_stream.ReadString(900000);
            this.m_url = this.m_stream.ReadString(900000);
            this.m_bundleId = this.m_stream.ReadString(900000);
            this.m_signature = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 1000);
            this.m_salt = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 1000);
            this.m_timestamp = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 1000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_force);
            this.m_stream.WriteString(this.m_gamecenterId);
            this.m_stream.WriteString(this.m_url);
            this.m_stream.WriteString(this.m_bundleId);
            this.m_stream.WriteBytes(this.m_signature, this.m_signature?.Length ?? -1);
            this.m_stream.WriteBytes(this.m_salt, this.m_salt?.Length ?? -1);
            this.m_stream.WriteBytes(this.m_timestamp, this.m_timestamp?.Length ?? -1);
        }
    }
}
