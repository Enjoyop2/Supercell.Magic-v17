namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Lets a hero use the ability when it is defeated.</summary>
    public sealed class LogicSetTriggerHeroAbilityOnDeathPreferenceCommand : LogicCommand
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
            return LogicCommandType.SET_TRIGGER_HERO_ABILITY_ON_DEATH_PREFERENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetTriggerHeroAbilityOnDeathPreferenceCommand::execute (0x100906E4C)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.SetTriggerHeroAbilityOnDeathEnabled(this.m_enabled);
            return 0;
        }
    }
}
