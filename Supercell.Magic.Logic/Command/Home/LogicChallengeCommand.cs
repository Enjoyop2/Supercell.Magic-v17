namespace Supercell.Magic.Logic.Command.Home
{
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
            this.m_message = stream.ReadStringReference(900000);
            this.m_layoutId = stream.ReadVInt();
            this.m_warLayout = stream.ReadBoolean();
            this.m_clanChallenge = stream.ReadBoolean();
            this.m_village2 = stream.ReadBoolean();

            if (stream.ReadBoolean())
            {
                this.m_targetPlayerId = stream.ReadLong();
            }

            this.m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteStringReference(this.m_message);
            encoder.WriteVInt(this.m_layoutId);
            encoder.WriteBoolean(this.m_warLayout);
            encoder.WriteBoolean(this.m_clanChallenge);
            encoder.WriteBoolean(this.m_village2);
            encoder.WriteBoolean(this.m_targetPlayerId != null);

            if (this.m_targetPlayerId != null)
            {
                encoder.WriteLong(this.m_targetPlayerId);
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifier);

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
            if (this.m_layoutId == 7)
            {
                return -21;
            }

            if (this.m_village2 && this.m_layoutId != 0 && this.m_layoutId != 2 && this.m_layoutId != 3)
            {
                return -22;
            }

            if (!LogicDataTables.GetGlobals().UseVersusBattle())
            {
                return -2;
            }

            if (level.IsLayoutLocked(this.m_layoutId))
            {
                return -30;
            }

            int villageType = this.m_village2 ? 1 : 0;

            if (level.GetTownHallLevel(villageType) < level.GetRequiredTownHallLevelForLayout(this.m_layoutId, villageType))
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -10;
            }

            // Game.i64 asks the game listener here whether a muted player may challenge; its answer is always yes.
            if (this.IsBuildingMissing(level, villageType))
            {
                return -5;
            }

            if (!this.m_village2)
            {
                LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

                if ((homeOwnerAvatar == null || homeOwnerAvatar.IsChallengeStarted()) && level.GetLayoutCooldownEditTicks(this.m_layoutId) > 0)
                {
                    return -7;
                }
            }

            if (this.m_battleModifier != null)
            {
                if (this.m_village2)
                {
                    return -11;
                }

                if (!level.GetLiveGlobalManager().IsHardModeForChallengeEnabled())
                {
                    return -12;
                }
            }

            playerAvatar.SetHardModeSelectedFC(this.m_battleModifier != null ? 1 : 0);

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

            if (!this.m_clanChallenge && playerAvatar.GetChallengeId() != null)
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
            bool warLayout = this.m_layoutId == 6 ? this.m_warLayout : LogicLayoutComponent.IsWarLayout(this.m_layoutId);

            if (!this.m_village2)
            {
                this.SaveLayout(level, warLayout);
            }

            if (this.m_clanChallenge)
            {
                playerAvatar.GetChangeListener().SendChallengeRequest(this.m_message, this.m_layoutId, warLayout, villageType, this.m_battleModifier);
            }
            else
            {
                playerAvatar.GetChangeListener().SendFriendlyBattleRequest(this.m_message, this.m_targetPlayerId, this.m_layoutId, warLayout, villageType);
            }

            if (!this.m_village2)
            {
                playerAvatar.SetVariableByName("ChallengeStarted", 1);
            }

            return 0;
        }

        private bool IsBuildingMissing(LogicLevel level, int villageType)
        {
            if (this.m_layoutId == 6)
            {
                return false;
            }

            LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManagerById(villageType).GetComponents(LogicComponentType.LAYOUT);

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE && gameObject.GetGameObjectType() != LogicGameObjectType.DECO)
                {
                    LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, false);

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

            level.SaveLayout(this.m_layoutId, 6);
        }
    }
}