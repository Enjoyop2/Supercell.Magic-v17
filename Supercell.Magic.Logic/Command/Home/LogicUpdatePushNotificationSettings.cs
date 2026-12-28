namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;

    /// <summary>Changes the notifications that the player gets.</summary>
    public sealed class LogicUpdatePushNotificationSettings : LogicCommand
    {
        private LogicAvatarPushNotificationSettings m_settings;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            if (stream.ReadBoolean())
            {
                this.m_settings = new LogicAvatarPushNotificationSettings();
                this.m_settings.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_settings != null);

            if (this.m_settings != null)
            {
                this.m_settings.Encode(encoder);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_PUSH_NOTIFICATION_SETTINGS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpdatePushNotificationSettings::execute (0x10094C758)
            if (this.m_settings == null)
            {
                Debugger.Error(string.Empty);
            }

            if (!LogicDataTables.GetGlobals().IsChatTaggingEnabled())
            {
                return -1;
            }

            if (!this.m_settings.IsValidValue())
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            playerAvatar.SetPushNotificationSettings(this.m_settings.Clone());
            playerAvatar.GetChangeListener().Slot1200(this.m_settings);
            return 0;
        }
    }
}
