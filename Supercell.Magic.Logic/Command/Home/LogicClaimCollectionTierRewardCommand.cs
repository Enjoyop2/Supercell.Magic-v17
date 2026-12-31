namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicClaimCollectionTierRewardCommand : LogicCommand
    {
        private bool m_sellOverflow;
        private int m_tierIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sellOverflow = stream.ReadBoolean();
            this.m_tierIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_sellOverflow);
            encoder.WriteVInt(this.m_tierIndex);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var player = LogicEventRewardTrackUtil.GetClientAvatar(level);
            if (player == null)
                return -2;
            var calendar = level.GetCalendar();
            if (calendar == null)
                return -3;
            var active = calendar.GetFirstActiveCalendarEventOfType(69);
            if (active == null)
                return -4;
            int now = level.GetGameMode().GetCurrentTime();
            if (!active.IsActive(now))
                return -5;
            var manager = level?.GetPlayerAvatar() != null ? level.GetCollectionItemManager() : null;
            if (manager == null)
                return -6;
            int index = this.m_tierIndex;
            if (!(active is LogicCalendarEventCollectionSeason collection) || (uint) index >= collection.GetTierCount())
                return -7;

            var reward = collection.GetTierReward(index);
            if (reward?.GetData() == null || reward.GetCount() < 1)
                return -8;
            if (collection.GetTierScore(index) > manager.GetScore())
                return -9;
            if (manager.IsTierClaimed(index))
                return -10;

            var alternative = collection.GetAlternativeReward(index, true);
            bool hasAlternative = alternative?.GetData() != null && alternative.GetCount() >= 1;
            bool owned = collection.IsAlreadyOwned(reward, level);
            if (owned && !hasAlternative && reward.GetData() is (LogicSkinData or LogicDecoData))
            {
                if (this.m_sellOverflow)
                    return -11;
            }
            else
            {
                if (owned && hasAlternative)
                    reward = alternative;
                int error = collection.ValidateReward(reward, level, this.m_sellOverflow, false);
                if (error != 0)
                    return error;
                if (this.m_sellOverflow && !collection.CanSell(reward))
                    return -11;
                collection.DeliverReward(reward, level, this.m_sellOverflow);
            }
            manager.ClaimTier(index);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_COLLECTION_TIER_REWARD;
        }
    }
}
