namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    /// <summary>The player has seen the advice about privacy settings.</summary>
    public sealed class LogicUpdateAdvisedPrivacySettings : LogicCommand
    {
        private const int ADVISED_PRIVACY_VERSION = 3;

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_ADVISED_PRIVACY_SETTINGS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpdateAdvisedPrivacySettings::execute (0x10094812C)
            if (level.GetLastAdvisedPrivacy() == LogicUpdateAdvisedPrivacySettings.ADVISED_PRIVACY_VERSION)
            {
                return -1;
            }

            level.SetLastAdvisedPrivacy(LogicUpdateAdvisedPrivacySettings.ADVISED_PRIVACY_VERSION);
            return 0;
        }
    }
}
