namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using System.IO;
    using Supercell.Magic.Titan.Message;

    public sealed class TencentAntiAddictionInstructionExecutedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14267;

        private string m_value144 = string.Empty;
        private string[] m_value160;

        public TencentAntiAddictionInstructionExecutedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;

        public string[] GetValue160() => this.m_value160;
        public void SetValue160(string[] value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadStringReference(900000);
            int count = this.m_stream.ReadVInt();
            if (count > 10)
                throw new InvalidDataException("Too many executed instructions.");

            this.m_value160 = count <= 0 ? null : new string[count];
            for (int i = 0; i < count; i++)
                this.m_value160[i] = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value144 ?? string.Empty);
            int count = Math.Min(this.m_value160?.Length ?? -1, 10);
            this.m_stream.WriteVInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_value160[i]);
        }
    }
}
