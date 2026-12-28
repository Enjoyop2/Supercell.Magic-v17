namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player may not use a part of the game for some time.</summary>
    public sealed class LogicAddAvatarBanInfoCommand : LogicServerCommand
    {
        private int m_id;
        private int m_banType;
        private long m_expirationTime;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_id = stream.ReadInt();
            this.m_banType = stream.ReadInt();
            this.m_expirationTime = stream.ReadLongLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_id);
            encoder.WriteInt(this.m_banType);
            encoder.WriteLongLong(this.m_expirationTime);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ADD_AVATAR_BAN_INFO;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAddAvatarBanInfoCommand::execute (0x100973A4C)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.AddBanType(this.m_id, this.m_banType, this.m_expirationTime);
            return 0;
        }
    }
}
