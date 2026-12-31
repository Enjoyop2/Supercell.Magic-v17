namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicGoldPassInfoScreenTeaserSeenCommand : LogicCommand
    {
        private int m_timestamp;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_timestamp = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_timestamp);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.GOLD_PASS_INFO_SCREEN_TEASER_SEEN;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.MarkGoldPassInfoScreenTeaserAsSeen(this.m_timestamp);
            return 0;
        }
    }
}
