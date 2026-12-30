using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>Moves the player into the Legend League (1) or back to the other battles (0).</summary>
	public sealed class LogicSetMatchmakingTypeCommand : LogicServerCommand
	{
		private int i_matchmakingType;
		private int i_shieldEndTime;
		private int i_value32;
		private int i_value36;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_matchmakingType = stream.ReadInt();
			i_shieldEndTime = stream.ReadInt();
			i_value32 = stream.ReadInt();
			i_value36 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_matchmakingType);
			encoder.WriteInt(i_shieldEndTime);
			encoder.WriteInt(i_value32);
			encoder.WriteInt(i_value36);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_MATCHMAKING_TYPE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetMatchmakingTypeCommand::execute (0x1009A2928)
			if (level == null)
			{
				return -1;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -2;
			}

			if (playerAvatar.GetMatchmakingType() == i_matchmakingType)
			{
				return -3;
			}

			if (level.GetHome() == null)
			{
				return -4;
			}

			if (level.GetHome().GetChangeListener() == null)
			{
				return -5;
			}

			if (level.GetGameMode() == null)
			{
				return -6;
			}

			if (playerAvatar.GetChangeListener() == null)
			{
				return -7;
			}

			switch (i_matchmakingType)
			{
				case 0:
					{
						playerAvatar.SetMatchmakingType(0);
						playerAvatar.GetChangeListener().Slot992(0);

						int guardSeconds = 60 * playerAvatar.GetLeagueTypeData().GetVillageGuardInMins();
						int shieldSeconds = LogicMath.Max(i_shieldEndTime - level.GetGameMode().GetCurrentTime(), 0);

						level.GetGameMode().SetShieldRemainingSeconds(shieldSeconds);
						level.GetGameMode().SetVillageGuardRemainingSeconds(guardSeconds);
						level.GetGameMode().SetPersonalBreakRemainingSeconds(guardSeconds + shieldSeconds);

						if (shieldSeconds > 0)
						{
							level.GetHome().GetChangeListener().ShieldActivated(shieldSeconds, guardSeconds);
						}
						else
						{
							level.GetHome().GetChangeListener().GuardActivated(guardSeconds);
						}

						if (playerAvatar.GetCurrentDefenseCountSinceShield() != 0)
						{
							playerAvatar.SetCurrentDefenseCountSinceShield(0);
							playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);
						}

						if (playerAvatar.GetCurrentAttackCountSinceShield() != 0)
						{
							playerAvatar.SetCurrentAttackCountSinceShield(0);
							playerAvatar.GetChangeListener().AttackShieldReduceCounterChanged(0);
						}
						break;
					}
				case 1:
					playerAvatar.SetMatchmakingType(1);
					playerAvatar.GetChangeListener().Slot992(1);

					level.GetGameMode().SetShieldRemainingSeconds(0);
					level.GetGameMode().SetVillageGuardRemainingSeconds(0);
					level.GetGameMode().SetPersonalBreakRemainingSeconds(0);
					level.GetHome().GetChangeListener().ShieldActivated(0, 0);
					break;
				default:
					return -8;
			}

			LogicLeagueData prevLeagueData = playerAvatar.GetLeagueTypeData();
			LogicGamePlayUtil.UpdateLeagueRank(playerAvatar, playerAvatar.GetScore(), false);
			playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), 0, 0, true, playerAvatar.GetLeagueTypeData(), prevLeagueData, 0);
			return 0;
		}
	}
}