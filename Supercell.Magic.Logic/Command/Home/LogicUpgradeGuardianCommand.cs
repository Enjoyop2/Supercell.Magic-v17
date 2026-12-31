namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpgradeGuardianCommand : LogicCommand
    {
        private int m_costType;
        private int m_guardianId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_costType = stream.ReadVInt();
            this.m_guardianId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_guardianId, 106))
                this.m_guardianId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteInt(this.m_guardianId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicGuardianData guardian = this.GetGuardianData();
            if (guardian == null)
                return -4;
            var manager = level?.GetGuardianManager();
            if (manager == null)
                return -5;
            if (!manager.CanStartUpgrading(guardian))
                return -6;

            var avatar = level.GetPlayerAvatar();
            int index = manager.GetUpgradeLevel(guardian);
            LogicBoosterData booster = null;
            if (this.m_costType == 2)
            {
                var hammers = LogicDataTables.GetUpgradeBoosters();
                for (int i = 0; i < hammers.Size(); i++)
                {
                    var hammer = hammers[i];
                    if (!hammer.IsEnabled() || !hammer.IsTroop())
                        continue;
                    if (avatar.HasEnoughBoosters(hammer, 1, false, null))
                        booster = hammer;
                    break;
                }
                if (booster == null)
                    return -1;
                if (!level.HasFreeWorkers(this, -1))
                    return -2;
                avatar.CommodityCountChangeHelper(0, booster, -1);
            }
            else if (this.m_costType == 0)
            {
                LogicUpgradeData upgrade = guardian.GetUpgradeData();
                LogicResourceData resource = upgrade.GetUpgradeResource(index);
                int cost = upgrade.GetUpgradeCost(index);
                var owner = level.GetHomeOwnerAvatar();
                if (upgrade.GetUpgradeType() == "Building" && !resource.IsPremiumCurrency() && owner != null)
                {
                    int discount = GetGameObjectDiscountConf(level.GetCalendar(), guardian, index)?.GetDiscountPercentageCost() ?? 0;
                    discount = CompoundDiscount(discount, owner.GetVariableById(37));
                    discount = CompoundDiscount(discount, owner.GetVariableById(128));
                    cost -= (int) ((long) cost * System.Math.Clamp(discount, 0, 100) / 100);
                }
                if (!avatar.HasEnoughResources(resource, cost, true, this, false))
                    return -3;
                if (!level.HasFreeWorkers(this, -1))
                    return -2;
                avatar.CommodityCountChangeHelper(0, resource, -cost);
            }
            else
            {
                return -7;
            }

            manager.StartUpgrading(guardian);
            if (booster != null && booster.IsStartAndFinishUpgrade())
                manager.FinishUpgrading(guardian);
            level.GuardianUpgradeStarted(guardian);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_GUARDIAN;
        }

        public LogicGuardianData GetGuardianData()
        {
            return LogicDataTables.GetDataById(this.m_guardianId) as LogicGuardianData;
        }

        public int GetCostType()
        {
            return this.m_costType;
        }

        // Round separately for each perk.
        private static int CompoundDiscount(int discount, int perk)
        {
            int combined = (perk - 100) * (100 - discount) + 10000;
            return (combined + (combined < 0 ? -50 : 50)) / 100;
        }

        private static LogicDiscountConf GetGameObjectDiscountConf(LogicCalendar calendar, LogicGuardianData guardian, int index)
        {
            var events = calendar.GetActiveCalendarEvents();
            LogicCalendarEventGameObjectDiscount selected = null;
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is not LogicCalendarEventGameObjectDiscount candidate)
                    continue;
                if (selected == null || candidate.GetDiscountPriority() > selected.GetDiscountPriority() ||
                    candidate.GetDiscountPriority() == selected.GetDiscountPriority() && candidate.GetId() > selected.GetId())
                    selected = candidate;
            }
            return selected?.GetGameObjectDiscountConfig(guardian, index);
        }
    }
}
