namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSellHeroProgressionRewardCommand : LogicCommand
    {
        private int m_rewardIndex = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_rewardIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_rewardIndex);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -12;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -1;
            var manager = level?.GetPlayerAvatar() != null ? level.GetHeroProgressionManager() : null;
            if (manager == null)
                return -2;
            if (!manager.HasEvent())
                return -10;
            if ((uint) this.m_rewardIndex >= manager.GetRewardCount())
                return -3;
            if (!manager.CanClaimReward(this.m_rewardIndex))
                return -11;
            var reward = manager.GetReward(this.m_rewardIndex);
            if (reward == null)
                return -4;
            if (reward.GetData() == null)
                return -5;

            switch (reward.GetData())
            {
                case LogicBoosterData booster:
                    if (player.GetBoosterCount(booster) + reward.GetCount() <= booster.GetMaxItems())
                        return -7;
                    break;
                case LogicCharacterItemData item:
                    if (player.GetCharacterItemUpgradeLevel(item) < item.GetUpgradeLevelCount() - 1)
                        return -7;
                    break;
                case LogicResourceData resource:
                    if (resource.IsPremiumCurrency() || resource.IsUncapped() || reward.GetCount() <= player.GetUnusedResourceCap(resource))
                        return -7;
                    break;
                default:
                    return -6;
            }
            if (!manager.SellOverflow(level, reward))
                return -8;
            return manager.SellReward(this.m_rewardIndex) ? 0 : -9;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELL_HERO_PROGRESSION_REWARD;
        }
    }
}
