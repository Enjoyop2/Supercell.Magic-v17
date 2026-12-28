namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Shows only the troop requests that the player can fill.</summary>
    public sealed class LogicSetShowTroopRequestPreferenceCommand : LogicCommand
    {
        private bool m_enabled;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_enabled = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_enabled);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_SHOW_TROOP_REQUEST_PREFERENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetShowTroopRequestPreferenceCommand::execute (0x100905ECC)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.SetShowOnlyRelevantTroopRequests(this.m_enabled);
            return 0;
        }
    }
}
