using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicChallengeCommand : LogicCommand
	{
		private int m_layoutId;

		private bool m_warLayout;
		private bool m_clanChallenge;
		private bool m_village2;

		private string m_message;

		private LogicLong m_targetPlayerId;
		private LogicData m_battleModifier;

		public override void Decode(ByteStream stream)
		{
			m_message = stream.ReadStringReference(900000);
			m_layoutId = stream.ReadVInt();
			m_warLayout = stream.ReadBoolean();
			m_clanChallenge = stream.ReadBoolean();
			m_village2 = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_targetPlayerId = stream.ReadLong();
			}

			m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteStringReference(m_message);
			encoder.WriteVInt(m_layoutId);
			encoder.WriteBoolean(m_warLayout);
			encoder.WriteBoolean(m_clanChallenge);
			encoder.WriteBoolean(m_village2);
			encoder.WriteBoolean(m_targetPlayerId != null);

			if (m_targetPlayerId != null)
			{
				encoder.WriteLong(m_targetPlayerId);
			}

			ByteStreamHelper.WriteDataReference(encoder, m_battleModifier);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHALLENGE;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (m_layoutId == 7)
			{
				return -21;
			}

			if (m_village2 && m_layoutId != 0 && m_layoutId != 2 && m_layoutId != 3)
			{
				return -22;
			}

			if (!LogicDataTables.GetGlobals().UseVersusBattle())
			{
				return -2;
			}

			if (level.IsLayoutLocked(m_layoutId))
			{
				return -30;
			}

			int villageType = m_village2 ? 1 : 0;

			if (level.GetTownHallLevel(villageType) < level.GetRequiredTownHallLevelForLayout(m_layoutId, villageType))
			{
				return -3;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -10;
			}

			// Game.i64 asks the game listener here whether a muted player may challenge; its answer is always yes.
			if (IsBuildingMissing(level, villageType))
			{
				return -5;
			}

			if (!m_village2)
			{
				LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

				if ((homeOwnerAvatar == null || homeOwnerAvatar.IsChallengeStarted()) && level.GetLayoutCooldownEditTicks(m_layoutId) > 0)
				{
					return -7;
				}
			}

			if (m_battleModifier != null)
			{
				if (m_village2)
				{
					return -11;
				}

				if (!level.GetLiveGlobalManager().IsHardModeForChallengeEnabled())
				{
					return -12;
				}
			}

			playerAvatar.SetHardModeSelectedFC(m_battleModifier != null ? 1 : 0);

			LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

			if (allianceCastle == null)
			{
				return -3;
			}

			LogicBunkerComponent bunkerComponent = allianceCastle.GetBunkerComponent();

			if (bunkerComponent == null || bunkerComponent.GetChallengeCooldownTime() != 0)
			{
				return -6;
			}

			if (!m_clanChallenge && playerAvatar.GetChallengeId() != null)
			{
				int challengeState = playerAvatar.GetChallengeState();

				if (challengeState != 2 && challengeState != 4)
				{
					Debugger.Warning("chal state: " + challengeState);
					return -8;
				}
			}

			int friendlyCost = LogicDataTables.GetGlobals().GetFriendlyBattleCost(playerAvatar.GetTownHallLevel());

			if (friendlyCost != 0)
			{
				if (!playerAvatar.HasEnoughResources(LogicDataTables.GetGoldData(), friendlyCost, true, this, false))
				{
					return 0;
				}

				if (friendlyCost > 0)
				{
					playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), -friendlyCost);
				}
			}

			bunkerComponent.StartChallengeCooldownTime();

			// The copy kept for challenges (layout 6) does not tell what it was made from.
			bool warLayout = m_layoutId == 6 ? m_warLayout : LogicLayoutComponent.IsWarLayout(m_layoutId);

			if (!m_village2)
			{
				SaveLayout(level, warLayout);
			}

			if (m_clanChallenge)
			{
				playerAvatar.GetChangeListener().SendChallengeRequest(m_message, m_layoutId, warLayout, villageType, m_battleModifier);
			}
			else
			{
				playerAvatar.GetChangeListener().SendFriendlyBattleRequest(m_message, m_targetPlayerId, m_layoutId, warLayout, villageType);
			}

			if (!m_village2)
			{
				playerAvatar.SetVariableByName("ChallengeStarted", 1);
			}

			return 0;
		}

		private bool IsBuildingMissing(LogicLevel level, int villageType)
		{
			if (m_layoutId == 6)
			{
				return false;
			}

			LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManagerById(villageType).GetComponents(LogicComponentType.LAYOUT);

			for (int i = 0; i < layoutComponents.Size(); i++)
			{
				LogicGameObject gameObject = layoutComponents[i].GetParent();

				if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE && gameObject.GetGameObjectType() != LogicGameObjectType.DECO)
				{
					LogicVector2 position = gameObject.GetPositionLayout(m_layoutId, false);

					if (position.m_x == -1 || position.m_y == -1)
					{
						return true;
					}
				}
			}

			return false;
		}

		public void SaveLayout(LogicLevel level, bool warLayout)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.SetVariableByName("ChallengeLayoutIsWar", warLayout ? 1 : 0);
			}

			level.SaveLayout(m_layoutId, 6);
		}
	}
}