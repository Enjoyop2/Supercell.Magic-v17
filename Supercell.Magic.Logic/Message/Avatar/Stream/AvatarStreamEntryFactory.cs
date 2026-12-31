namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    public static class AvatarStreamEntryFactory
    {
        public static AvatarStreamEntry CreateStreamEntryByType(AvatarStreamEntryType type)
        {
            switch (type)
            {
                case AvatarStreamEntryType.DEFENDER_BATTLE_REPORT:
                case AvatarStreamEntryType.ATTACKER_BATTLE_REPORT: return new BattleReportStreamEntry(type);
                case AvatarStreamEntryType.JOIN_ALLIANCE_RESPONSE: return new JoinAllianceResponseAvatarStreamEntry();
                case AvatarStreamEntryType.ALLIANCE_INVITATION: return new AllianceInvitationAvatarStreamEntry();
                case AvatarStreamEntryType.ALLIANCE_KICKOUT: return new AllianceKickOutStreamEntry();
                case AvatarStreamEntryType.ALLIANCE_MAIL: return new AllianceMailAvatarStreamEntry();
                case AvatarStreamEntryType.DEVICE_LINKED: return new DeviceLinkedStreamEntry();
                case AvatarStreamEntryType.ADMIN_MESSAGE: return new AdminMessageAvatarStreamEntry();
                case AvatarStreamEntryType.FRIENDLY_CHALLENGE: return new FriendlyChallengeAvatarStreamEntry();
                case AvatarStreamEntryType.FRIENDLY_CHALLENGE_DONE: return new FriendlyChallengeDoneAvatarStreamEntry();
                case AvatarStreamEntryType.GIFT_CARD_REDEEMED: return new GiftCardRedeemedStreamEntry();
                case AvatarStreamEntryType.AUTOMATED_ALLIANCE_MAIL: return new AutomatedAllianceMailAvatarStreamEntry();
                case AvatarStreamEntryType.RANKED_DEFENDER_BATTLE:
                case AvatarStreamEntryType.RANKED_ATTACKER_BATTLE: return new RankedBattleStreamEntry(type);
                case AvatarStreamEntryType.BUILDER_BASE_DEFENDER_BATTLE_REPORT:
                case AvatarStreamEntryType.BUILDER_BASE_ATTACKER_BATTLE_REPORT: return new BuilderBaseBattleReportStreamEntry(type);
                case AvatarStreamEntryType.PLAYER_WARNING: return new PlayerWarningStreamEntry();
                default: return null;
            }
        }
    }
}
