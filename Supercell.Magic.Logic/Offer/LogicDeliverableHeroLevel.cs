namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableHeroLevel : LogicDeliverable
    {
        private LogicHeroData m_hero;
        private int m_level;

        public override int GetDeliverableType() => 25;
        public override LogicData GetData() => this.m_hero;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_level = stream.ReadVInt();
            this.m_hero = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_level);
            ByteStreamHelper.WriteDataReference(encoder, this.m_hero);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_hero = LogicJSONHelper.GetLogicData(jsonObject, "hero", null) as LogicHeroData;
            int level = LogicJSONHelper.GetInt(jsonObject, "level", 0);
            this.m_level = System.Math.Max(0, System.Math.Min(level, (this.m_hero?.GetUpgradeLevelCount() ?? 1) - 1));
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "hero", this.m_hero);
            jsonObject.Put("level", new LogicJSONNumber(this.m_level));
        }

        private int GetEffectiveLevel(LogicLevel level, bool finish)
        {
            int village = this.m_hero.GetVillageType();
            var manager = level.GetGameObjectManagerAt(village);
            if (village == 0)
            {
                var tavern = manager.GetHeroTavern()?.GetHeroTavernComponent();
                if (tavern?.IsHeroUpgrading(this.m_hero) == true && finish && level.IsInHomeState())
                    tavern.FinishUpgradingHero(this.m_hero);
                return level.GetPlayerAvatar().GetUnitUpgradeLevel(this.m_hero) + (tavern?.IsHeroUpgrading(this.m_hero) == true ? 1 : 0);
            }

            var altar = manager.GetAltarForHeroData(this.m_hero, false)?.GetHeroBaseComponent();
            if (altar?.IsUpgrading() == true && finish && level.IsInHomeState())
                altar.FinishUpgrading();
            return level.GetPlayerAvatar().GetUnitUpgradeLevel(this.m_hero) + (altar?.IsUpgrading() == true ? 1 : 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            var player = level.GetPlayerAvatar();
            return this.m_hero != null && player != null && player.GetHeroState(this.m_hero) != 0 &&
                   this.m_level <= this.m_hero.GetMaxUpgradeLevelForTownHallLevel(player.GetTownHallLevel(this.m_hero.GetVillageType())) &&
                   this.m_hero.GetRequiredHeroTavernLevel(this.m_level) <= System.Math.Max(0, player.GetHeroTavernLevel()) &&
                   this.GetEffectiveLevel(level, false) < this.m_level;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits) => this.IsAvailable(level, 0);

        public override bool Deliver(LogicLevel level)
        {
            return !this.IsRevoke() && this.IsAvailable(level, 0) &&
                   this.GetEffectiveLevel(level, true) == level.GetPlayerAvatar().GetUnitUpgradeLevel(this.m_hero) &&
                   LogicDeliverableTroopLevel.Upgrade(level, this.m_hero, this.m_level);
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            return this.m_hero == null ? new LogicDeliverableBundle()
                : LogicDeliverableTroopLevel.GetUpgradeCosts(level, this.m_hero, this.GetEffectiveLevel(level, false), this.m_level);
        }
    }
}
