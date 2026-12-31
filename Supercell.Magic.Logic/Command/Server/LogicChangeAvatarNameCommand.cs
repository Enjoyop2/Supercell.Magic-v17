namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicChangeAvatarNameCommand : LogicServerCommand
    {
        private string m_avatarName;
        private string m_supercellIdValue;

        public override void Destruct()
        {
            base.Destruct();
            this.m_avatarName = null;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_avatarName = stream.ReadString(900000);
            this.m_supercellIdValue = stream.ReadString(900000);
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteString(this.m_avatarName);
            encoder.WriteString(this.m_supercellIdValue);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null)
            {
                playerAvatar.SetName(this.m_avatarName);
                playerAvatar.SetNameSetByUser(true);

                level.GetGameListener().AvatarNameChanged(playerAvatar.GetNameChangeState(), this.m_supercellIdValue);

                return 0;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_AVATAR_NAME;
        }

        public void SetAvatarName(string avatarName)
        {
            this.m_avatarName = avatarName;
        }
    }
}