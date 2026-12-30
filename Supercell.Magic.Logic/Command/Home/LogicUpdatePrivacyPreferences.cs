using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Changes who may see and contact the player.</summary>
	public sealed class LogicUpdatePrivacyPreferences : LogicCommand
	{
		private LogicAvatarPrivacyPreferences m_preferences;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			if (stream.ReadBoolean())
			{
				m_preferences = new LogicAvatarPrivacyPreferences();
				m_preferences.Decode(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_preferences != null);

			if (m_preferences != null)
			{
				m_preferences.Encode(encoder);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_PRIVACY_PREFERENCES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpdatePrivacyPreferences::execute (0x10094B6E4)
			if (m_preferences == null)
			{
				Debugger.Error(string.Empty);
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			playerAvatar.SetPrivacyPreferences(m_preferences.Clone());
			playerAvatar.GetChangeListener().Slot1072(m_preferences);
			return 0;
		}
	}
}