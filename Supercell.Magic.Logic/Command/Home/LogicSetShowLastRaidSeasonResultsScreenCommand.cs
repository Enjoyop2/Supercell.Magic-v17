using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Turns the result screen of the last raid season on or off.</summary>
	public sealed class LogicSetShowLastRaidSeasonResultsScreenCommand : LogicCommand
	{
		private bool m_enabled;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_enabled = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_enabled);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_SHOW_LAST_RAID_SEASON_RESULTS_SCREEN;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetShowLastRaidSeasonResultsScreenCommand::execute (0x100904F40)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			playerAvatar.SetShowLastRaidSeasonResultsScreen(m_enabled);
			return 0;
		}
	}
}