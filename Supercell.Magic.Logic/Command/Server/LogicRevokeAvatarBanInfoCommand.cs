namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player may use a part of the game again.</summary>
    public sealed class LogicRevokeAvatarBanInfoCommand : LogicServerCommand
    {
        private int m_id;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_id = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_id);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REVOKE_AVATAR_BAN_INFO;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicRevokeAvatarBanInfoCommand::execute (0x10099EAC0)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.RevokeBan(this.m_id);
            return 0;
        }
    }
}
