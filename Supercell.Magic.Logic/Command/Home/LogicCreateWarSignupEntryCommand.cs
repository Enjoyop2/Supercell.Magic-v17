namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicCreateWarSignupEntryCommand : LogicCommand
    {
        private string m_message = string.Empty;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadStringReference(1024);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_message);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CREATE_WAR_SIGNUP_ENTRY;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.GetLiveGlobalManager().IsWarSignupChatEntryEnabled())
            {
                return 0;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!LogicCreateWarSignupEntryCommand.IsAllowedForAvatar(playerAvatar))
            {
                return -2;
            }

            if (playerAvatar.IsChatMuted() && !level.GetGameListener().CanSendWarSignupMessage(this.m_message))
            {
                return -3;
            }

            playerAvatar.GetChangeListener()?.CreateWarSignupEntry(this.m_message);
            return 0;
        }

        public static bool IsAllowedForAvatar(LogicAvatar avatar)
        {
            LogicAvatarAllianceRole allianceRole = avatar.GetAllianceRole();
            return allianceRole == LogicAvatarAllianceRole.LEADER || allianceRole == LogicAvatarAllianceRole.CO_LEADER;
        }
    }
}
