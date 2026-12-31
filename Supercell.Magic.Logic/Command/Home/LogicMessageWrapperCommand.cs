namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicMessageWrapperCommand : LogicCommand
    {
        private const int MAX_LENGTH = 32;

        private int m_messageType;
        private int m_length;
        private byte[] m_bytes;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_messageType = stream.ReadVInt();
            this.m_length = LogicMath.Min(stream.ReadBytesLength(), LogicMessageWrapperCommand.MAX_LENGTH);
            this.m_bytes = stream.ReadBytes(this.m_length, 900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_messageType);
            encoder.WriteBytes(this.m_bytes, LogicMath.Min(this.m_length, LogicMessageWrapperCommand.MAX_LENGTH));
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MESSAGE_WRAPPER;
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            if (this.m_bytes == null || (uint) this.m_length > LogicMessageWrapperCommand.MAX_LENGTH)
            {
                return -1;
            }

            if (!LogicMessageWrapperCommand.Supports(this.m_messageType))
            {
                return -2;
            }

            level.GetGameListener().WrappedMessageExecuted(this.m_messageType);
            return 0;
        }

        public static bool Supports(int messageType)
        {
            return messageType is 10061 or 11169 or 11563 or 12748 or 13786 or 14322 or 15758 or 16008
                or 17533 or 17574 or 17747 or 18785 or 19029 or 19269 or 19725;
        }
    }
}
