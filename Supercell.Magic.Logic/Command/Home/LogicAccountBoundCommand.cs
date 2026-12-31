namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicAccountBoundCommand : LogicCommand
    {
        private int m_accountBoundFlags;

        public override void Decode(ByteStream stream)
        {
            this.m_accountBoundFlags = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_accountBoundFlags);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ACCOUNT_BOUND;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            level.GetPlayerAvatar().SetAccountBoundFlags(this.m_accountBoundFlags);
            level.GetActionsTracker().RefreshStatus();

            return 0;
        }
    }
}