namespace Supercell.Magic.Logic.Message.Account
{
    using System.IO;
    using Supercell.Magic.Titan.Message;

    public sealed class TencentAntiAddictionInstructionMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24222;

        private string m_value144 = string.Empty;
        private TencentAntiAddictionInstruction[] m_instructions;

        public TencentAntiAddictionInstructionMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;

        public TencentAntiAddictionInstruction[] GetInstructions() => this.m_instructions;
        public void SetInstructions(TencentAntiAddictionInstruction[] value) => this.m_instructions = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadStringReference(900000);
            int count = this.m_stream.ReadVInt();
            if (count > (this.m_stream.GetLength() - this.m_stream.GetOffset()) / 18)
                throw new InvalidDataException("Invalid TencentAntiAddictionInstruction count.");

            this.m_instructions = count <= 0 ? null : new TencentAntiAddictionInstruction[count];
            for (int i = 0; i < count; i++)
            {
                this.m_instructions[i] = new TencentAntiAddictionInstruction();
                this.m_instructions[i].Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value144 ?? string.Empty);
            int count = this.m_instructions?.Length ?? -1;
            this.m_stream.WriteVInt(count);
            for (int i = 0; i < count; i++)
                this.m_instructions[i].Encode(this.m_stream);
        }
    }
}
