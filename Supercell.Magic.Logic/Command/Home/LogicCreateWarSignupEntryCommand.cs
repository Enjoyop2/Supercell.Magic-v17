namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A leader asks in the chat of the clan who takes part in the next war.</summary>
    public sealed class LogicCreateWarSignupEntryCommand : LogicCommand
    {
        private string m_message;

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
            // v17.360.13 LogicCreateWarSignupEntryCommand::execute (0x100873290)
            if (!level.GetLiveGlobalManager().IsWarSignupChatEntryEnabled())
            {
                return 0;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!LogicCreateWarSignupEntryCommand.IsAllowedForAvatar(playerAvatar))
            {
                return -2;
            }

            if (playerAvatar.IsChatMuted() && !level.GetGameListener().Slot2152(this.m_message))
            {
                return -3;
            }

            playerAvatar.GetChangeListener()?.Slot744(this.m_message);
            return 0;
        }

        public static bool IsAllowedForAvatar(LogicAvatar avatar)
        {
            // v17.360.13 LogicCreateWarSignupEntryCommand::isAllowedForAvatar (0x100873268)
            LogicAvatarAllianceRole allianceRole = avatar.GetAllianceRole();
            return allianceRole == LogicAvatarAllianceRole.LEADER || allianceRole == LogicAvatarAllianceRole.CO_LEADER;
        }
    }
}
