namespace Supercell.Magic.Logic.Message.Account
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.Message;

    public sealed class TitanUiClientMetadataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 35002;

        private string m_value184 = string.Empty;
        private string m_value200 = string.Empty;
        private string m_value216 = string.Empty;
        private string m_value232 = string.Empty;
        private int m_value248 = -1;

        private readonly Dictionary<string, string> m_metadata = new Dictionary<string, string>();

        public Dictionary<string, string> GetMetadata() => this.m_metadata;

        public TitanUiClientMetadataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 70;

        public string GetValue184() => this.m_value184;
        public void SetValue184(string value) => this.m_value184 = value ?? string.Empty;

        public string GetValue200() => this.m_value200;
        public void SetValue200(string value) => this.m_value200 = value ?? string.Empty;

        public string GetValue216() => this.m_value216;
        public void SetValue216(string value) => this.m_value216 = value ?? string.Empty;

        public string GetValue232() => this.m_value232;
        public void SetValue232(string value) => this.m_value232 = value ?? string.Empty;

        public int GetValue248() => this.m_value248;
        public void SetValue248(int value) => this.m_value248 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value184 = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value200 = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value216 = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value232 = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value248 = this.m_stream.ReadInt();
            this.m_metadata.Clear();
            int count = this.m_stream.ReadInt();
            for (int i = 0; i < count; i++)
            {
                string key = this.m_stream.ReadString(900000) ?? string.Empty;
                this.m_metadata[key] = this.m_stream.ReadString(900000) ?? string.Empty;
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_value184);
            this.m_stream.WriteString(this.m_value200);
            this.m_stream.WriteString(this.m_value216);
            this.m_stream.WriteString(this.m_value232);
            this.m_stream.WriteInt(this.m_value248);
            this.m_stream.WriteInt(this.m_metadata.Count);
            foreach (var pair in ClientEventAttributes.GetSortedEntries(this.m_metadata))
            {
                this.m_stream.WriteString(pair.Key);
                this.m_stream.WriteString(pair.Value ?? string.Empty);
            }
        }
    }
}
