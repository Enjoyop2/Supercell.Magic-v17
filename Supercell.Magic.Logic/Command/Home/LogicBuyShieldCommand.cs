using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicBuyShieldCommand : LogicCommand
	{
		private LogicShieldData m_shieldData;

		public LogicBuyShieldCommand()
		{
			// LogicBuyShieldCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_shieldData = (LogicShieldData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SHIELD);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_shieldData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_SHIELD;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_shieldData = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (m_shieldData != null)
			{
				int cooldownSecs = level.GetCooldownManager().GetCooldownSeconds(m_shieldData.GetGlobalID());

				if (cooldownSecs <= 0)
				{
					LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

					if (m_shieldData.GetScoreLimit() > playerAvatar.GetScore() || m_shieldData.GetScoreLimit() <= 0)
					{
						if (playerAvatar.HasEnoughDiamonds(m_shieldData.GetDiamondsCost(), true, level))
						{
							// LogicBuyShieldCommand::execute (0x100835980). Only
							// command 350 spends the gems in Legend matchmaking.
							if (playerAvatar.GetMatchmakingType() == 1)
							{
								if (m_shieldData.GetTimeHours() < 1)
									return -4;

								level.GetGameListener().BuyLegendShieldStarted(m_shieldData);
								level.GetCooldownManager().AddCooldown(m_shieldData.GetGlobalID(), m_shieldData.GetCooldownSecs());
								return 0;
							}

							if (playerAvatar.GetMatchmakingType() != 0)
								return -3;

							LogicGameMode gameMode = level.GetGameMode();

							if (m_shieldData.GetTimeHours() <= 0 && gameMode.GetShieldRemainingSeconds() > 0)
							{
								return -2;
							}

							playerAvatar.UseDiamonds(m_shieldData.GetDiamondsCost());
							playerAvatar.GetChangeListener().DiamondPurchaseMade(6, m_shieldData.GetGlobalID(), m_shieldData.GetTimeHours() * 3600,
																				 m_shieldData.GetDiamondsCost(), level.GetVillageType());

							int shieldTime = gameMode.GetShieldRemainingSeconds() + m_shieldData.GetTimeHours() * 3600;
							int guardTime = gameMode.GetVillageGuardRemainingSeconds();
							int personalBreak = 0;

							if (m_shieldData.GetTimeHours() <= 0)
							{
								guardTime += m_shieldData.GetGuardTimeHours() * 3600;
							}
							else
							{
								LogicLeagueData leagueData = playerAvatar.GetLeagueTypeData();

								if (playerAvatar.GetCurrentAttackCountSinceShield() != 0)
								{
									playerAvatar.SetCurrentAttackCountSinceShield(0);
									playerAvatar.GetChangeListener().AttackShieldReduceCounterChanged(0);
								}

								if (playerAvatar.GetCurrentDefenseCountSinceShield() != 0)
								{
									playerAvatar.SetCurrentDefenseCountSinceShield(0);
									playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);
								}

								guardTime = leagueData.GetVillageGuardInMins() * 60;
							}

							if (shieldTime <= 0)
							{
								personalBreak = LogicMath.Min(LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds() + m_shieldData.GetGuardTimeHours() * 3600,
															  gameMode.GetPersonalBreakRemainingSeconds() + m_shieldData.GetGuardTimeHours() * 3600);
							}
							else
							{
								personalBreak = shieldTime + LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds();
							}

							gameMode.SetPersonalBreakRemainingSeconds(personalBreak);
							gameMode.SetShieldRemainingSeconds(shieldTime);
							gameMode.SetVillageGuardRemainingSeconds(guardTime);

							level.GetHome().GetChangeListener().ShieldActivated(shieldTime, guardTime);
							level.GetCooldownManager().AddCooldown(m_shieldData.GetGlobalID(), m_shieldData.GetCooldownSecs());

							return 0;
						}
					}
				}
			}

			return -1;
		}
	}
}