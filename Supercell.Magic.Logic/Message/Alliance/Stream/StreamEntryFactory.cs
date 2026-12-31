namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    public class StreamEntryFactory
    {
        public static StreamEntry CreateStreamEntryByType(StreamEntryType type)
        {
            switch (type)
            {
                case StreamEntryType.DONATE: return new DonateStreamEntry();
                case StreamEntryType.CHAT: return new ChatStreamEntry();
                case StreamEntryType.JOIN_REQUEST: return new JoinRequestAllianceStreamEntry();
                case StreamEntryType.ALLIANCE_EVENT: return new AllianceEventStreamEntry();
                case StreamEntryType.REPLAY: return new ReplayStreamEntry();
                case StreamEntryType.LEVEL_CHANGED: return new LevelChangedStreamEntry();
                case StreamEntryType.CHALLENGE_DONE: return new ChallengeDoneStreamEntry();
                case StreamEntryType.CHALLENGE: return new ChallengeStreamEntry();
                case StreamEntryType.ARRANGED_WAR_REQUEST: return new ArrangedWarRequestEntry();
                case StreamEntryType.ARRANGED_WAR_REQUEST_SENT: return new ArrangedWarRequestSentEntry();
                case StreamEntryType.LEAGUE_CHANGED: return new LeagueChangedStreamEntry();
                case StreamEntryType.ALLIANCE_GIFT: return new AllianceGiftEntry();
                case StreamEntryType.WAR_LEAGUE_BONUSES: return new WarLeagueBonusesStreamEntry();
                case StreamEntryType.BUILDER_BASE_CHALLENGE: return new BuilderBaseChallengeStreamEntry();
                case StreamEntryType.BUILDER_BASE_CHALLENGE_DONE: return new BuilderBaseChallengeDoneStreamEntry();
                case StreamEntryType.DUEL_REPLAY: return new DuelReplayStreamEntry();
                case StreamEntryType.SHARED_LAYOUT: return new SharedLayoutStreamEntry();
                case StreamEntryType.SHARED_ARMY: return new SharedArmyStreamEntry();
                case StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE: return new DistrictFriendlyChallengeStreamEntry();
                case StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE_DONE: return new DistrictFriendlyChallengeDoneStreamEntry();
                case StreamEntryType.CAPITAL_LEAGUE_CHANGED: return new CapitalLeagueChangedStreamEntry();
                case StreamEntryType.BUILDER_BASE_REPLAY: return new BuilderBaseReplayStreamEntry();
                case StreamEntryType.WAR_SIGNUP: return new WarSignupStreamEntry();
                case StreamEntryType.CRAFTING_TRADE_OFFER: return new CraftingTradeOfferStreamEntry();
                case StreamEntryType.CARD_COLLECTION_TRADE_OFFER: return new CardCollectionTradeOfferStreamEntry();
                case StreamEntryType.CHAT_EMOTE: return new ChatEmoteStreamEntry();
                default: return null;
            }
        }
    }
}
