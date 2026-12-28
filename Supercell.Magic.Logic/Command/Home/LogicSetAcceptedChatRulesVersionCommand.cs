namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player accepts a version of the chat rules.</summary>
    public sealed class LogicSetAcceptedChatRulesVersionCommand : LogicCommand
    {
        // Rows of variables.csv.
        private const int CHAT_RULES_VERSION = 31;
        private const int CHAT_RULES_VERSION_TIMESTAMP = 32;

        private int m_version;
        private bool m_accepted;

        public override void Decode(ByteStream stream)
        {
            this.m_version = stream.ReadInt();
            this.m_accepted = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_version);
            encoder.WriteBoolean(this.m_accepted);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ACCEPTED_CHAT_RULES_VERSION;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetAcceptedChatRulesVersionCommand::execute (0x1008E1C48)
            if (!this.m_accepted)
            {
                return -1;
            }

            if (level.GetState() == 5)
            {
                return -2;
            }

            if (this.m_version < 0)
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            playerAvatar.SetVariableById(LogicSetAcceptedChatRulesVersionCommand.CHAT_RULES_VERSION, this.m_version);
            playerAvatar.SetVariableById(LogicSetAcceptedChatRulesVersionCommand.CHAT_RULES_VERSION_TIMESTAMP, level.GetGameMode().GetCurrentTime());
            return 0;
        }
    }
}
