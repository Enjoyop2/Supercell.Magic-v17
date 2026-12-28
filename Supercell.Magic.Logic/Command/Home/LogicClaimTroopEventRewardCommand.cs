namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The counter of a unit holds the units that an attack needs above the attacks that are done. A claimed event has one attack more than its goal.</summary>
    public class LogicClaimTroopEventRewardCommand : LogicCommand
    {
        private LogicData m_data;
        private bool m_alternative;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_alternative = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteBoolean(this.m_alternative);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicCombatItemData data = this.m_data as LogicCombatItemData;
            LogicCalendarUseTroop calendarUseTroop = level.GetCalendar().GetUseTroopEvents(data);

            if (calendarUseTroop == null)
            {
                return -1;
            }

            int counter = playerAvatar.GetUnitCounterForEvent(data);
            int attackCount = (ushort) counter;
            int goal = calendarUseTroop.GetParameter(0);

            if (goal < attackCount)
            {
                return -2;
            }

            if (goal > attackCount)
            {
                return -3;
            }

            LogicBoosterData boosterData = calendarUseTroop.GetBooster();

            if (boosterData != null && !this.m_alternative &&
                !EventRewardUtil.CanClaimBoosterReward(playerAvatar, boosterData, calendarUseTroop.GetParameter(4)))
            {
                return -4;
            }

            int claimedCounter = attackCount + 1 | (int) (counter & 0xFFFF0000);

            playerAvatar.SetCommodityCount(6, data, claimedCounter);
            playerAvatar.GetChangeListener().CommodityCountChanged(6, data, claimedCounter);
            level.GetActionsTracker().CompletedEventGoal();
            EventRewardUtil.ClaimEventRewards(level, calendarUseTroop.GetParameter(3), calendarUseTroop.GetParameter(2), boosterData,
                                              calendarUseTroop.GetParameter(4));

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_TROOP_EVENT_REWARD;
        }
    }
}
