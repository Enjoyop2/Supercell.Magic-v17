namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicClaimCollectionRarityRewardCommand : LogicCommand
    {
        private bool m_sellOverflow;
        private int m_cardType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sellOverflow = stream.ReadBoolean();
            this.m_cardType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_sellOverflow);
            encoder.WriteVInt(this.m_cardType);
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
            int index = this.m_cardType;
            var rarities = LogicDataTables.GetTable(LogicDataType.COLLECTION_RARITY);
            if (!(active is LogicCalendarEventCollectionSeason collection) || rarities == null ||
                (uint) index >= rarities.GetItemCount() || rarities.GetItemAt(index) == null)
                return -7;

            var reward = collection.GetRarityReward(index);
            if (reward?.GetData() == null || reward.GetCount() < 1)
                return -8;
            int total = manager.GetTotalCount(index);
            if (total < 1 || manager.GetCollectedCount(index) < total)
                return -9;
            if (manager.IsRarityClaimed(index))
                return -10;

            var alternative = collection.GetAlternativeReward(index, false);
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
            manager.ClaimRarity(index);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_COLLECTION_RARITY_REWARD;
        }
    }
}
