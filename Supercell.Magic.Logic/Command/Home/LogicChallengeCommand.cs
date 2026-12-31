namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicChallengeCommand : LogicCommand
    {
        private string m_customChallengeName = string.Empty;
        private int m_value48;
        private int m_value52;
        private int m_maxTownHallLevel = -1;
        private int m_layoutId;

        private bool m_warLayout;
        private bool m_clanChallenge = true;
        private bool m_village2;

        private string m_message = string.Empty;

        private LogicLong m_targetPlayerId;
        private LogicData m_battleModifier;

        public override void Decode(ByteStream stream)
        {
            this.m_message = stream.ReadStringReference(900000);
            this.m_layoutId = stream.ReadVInt();
            this.m_warLayout = stream.ReadBoolean();
            this.m_clanChallenge = stream.ReadBoolean();
            this.m_village2 = stream.ReadBoolean();

            this.m_targetPlayerId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);

            this.m_customChallengeName = stream.ReadStringReference(900000);
            this.m_value48 = stream.ReadVInt();
            this.m_value52 = stream.ReadVInt();
            this.m_maxTownHallLevel = stream.ReadVInt();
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

            encoder.WriteStringReference(this.m_customChallengeName);
            encoder.WriteVInt(this.m_value48);
            encoder.WriteVInt(this.m_value52);
            encoder.WriteVInt(this.m_maxTownHallLevel);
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

            if (level == null)
                return -1;

            if (this.m_village2 && this.m_layoutId is 1 or 4 or 5 or 6 or 8 or 9 or 10 or 11)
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

            if ((uint) this.m_layoutId > 13)
                return -4;

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            if (!string.IsNullOrEmpty(this.m_customChallengeName))
            {
                if (this.m_village2)
                    return -31;
                if (System.Linq.Enumerable.Count(this.m_customChallengeName.EnumerateRunes()) > 64)
                    return -32;
                if ((uint) this.m_value48 > 65535)
                    return -33;
                if ((uint) this.m_value52 > 4368)
                    return -34;
                if (playerAvatar != null && this.m_maxTownHallLevel < playerAvatar.GetTownHallLevel())
                    return -35;
            }

            if (playerAvatar == null)
            {
                return -10;
            }

            if (playerAvatar.IsChatMuted() && !level.GetGameListener().CanSendWarSignupMessage(this.m_message))
            {
                return -2;
            }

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

            playerAvatar.SetVariableById(153, this.m_battleModifier?.GetGlobalID() ?? 0);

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

            if (!this.m_clanChallenge && string.IsNullOrEmpty(this.m_customChallengeName) && playerAvatar.GetChallengeId() != null)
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

            bool warLayout = this.m_layoutId == 6 ? this.m_warLayout : LogicLayoutComponent.IsWarLayout(this.m_layoutId);

            if (!this.m_village2)
            {
                this.SaveLayout(level, warLayout);
            }

            if (!this.m_village2 && !string.IsNullOrEmpty(this.m_customChallengeName))
            {
                playerAvatar.GetChangeListener()?.SendCustomChallengeRequest(this.m_message, this.m_customChallengeName,
                    this.m_layoutId, warLayout, this.m_value48, this.m_value52, this.m_maxTownHallLevel, this.m_battleModifier);
            }
            else if (this.m_clanChallenge)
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