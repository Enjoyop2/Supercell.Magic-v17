using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The trophies that a defense in the Legend League brought or cost.</summary>
	public sealed class LogicChangeDefenderScoreCommand : LogicServerCommand
	{
		private int i_scoreChange;
		private bool b_defenseWon;
		private bool b_value29;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_scoreChange = stream.ReadInt();
			b_defenseWon = stream.ReadBoolean();
			b_value29 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_scoreChange);
			encoder.WriteBoolean(b_defenseWon);
			encoder.WriteBoolean(b_value29);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHANGE_DEFENDER_SCORE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicChangeDefenderScoreCommand::execute (0x10098B344)
			if (level == null)
			{
				return -1;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -2;
			}

			if (playerAvatar.GetMatchmakingType() != 1)
			{
				return -3;
			}

			LogicLeagueData prevLeagueData = playerAvatar.GetLeagueTypeData();
			int score = playerAvatar.GetScore() + i_scoreChange;

			playerAvatar.SetScore(score);

			if (LogicDataTables.GetGlobals().EnableLeagues())
			{
				if (playerAvatar.GetLeagueType() != 0)
				{
					if (b_defenseWon)
					{
						playerAvatar.SetDefenseWinCount(playerAvatar.GetDefenseWinCount() + 1);
					}
					else
					{
						playerAvatar.SetDefenseLoseCount(playerAvatar.GetDefenseLoseCount() + 1);
					}
				}

				LogicGamePlayUtil.UpdateLeagueRank(playerAvatar, score, true);
			}

			if (b_defenseWon)
			{
				level.GetActionsTracker().LegendLeagueDefenseWon();
			}

			playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), i_scoreChange, b_defenseWon ? 1 : -1, false,
														  playerAvatar.GetLeagueTypeData(), prevLeagueData, 0);
			return 0;
		}
	}
}