namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetRejectedInviteCountCommand : LogicCommand
    {
        private int m_count;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_count = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_count);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_REJECTED_INVITE_COUNT;
        }

        public override int Execute(LogicLevel level)
        {
            level.GetPlayerAvatar().SetRejectedClanInviteCount(this.m_count);
            return 0;
        }
    }
}
