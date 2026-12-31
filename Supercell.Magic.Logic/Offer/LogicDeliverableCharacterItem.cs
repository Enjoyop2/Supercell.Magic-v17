namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableCharacterItem : LogicDeliverable
    {
        private LogicCharacterItemData m_characterItemData;

        private int m_equipmentLevel;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_equipmentLevel = stream.ReadVInt();
            this.m_characterItemData = (LogicCharacterItemData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_equipmentLevel);
            ByteStreamHelper.WriteDataReference(encoder, this.m_characterItemData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "characterItem", this.m_characterItemData);
            jsonObject.Put("equipmentLevel", new LogicJSONNumber(this.m_equipmentLevel));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_characterItemData = (LogicCharacterItemData) LogicJSONHelper.GetLogicData(jsonObject, "characterItem");
            int requested = LogicJSONHelper.GetInt(jsonObject, "equipmentLevel", 0);
            this.m_equipmentLevel = System.Math.Max(0, System.Math.Min(requested, (this.m_characterItemData?.GetUpgradeLevelCount() ?? 1) - 1));
        }

        public override int GetDeliverableType()
        {
            return 15;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeCharacterItem(level, this.m_characterItemData);
            }

            var owner = level.GetHomeOwnerAvatar();
            bool claimed = owner.CommodityCountChangeHelper(0, this.m_characterItemData, 1) > 0;
            int delta = this.m_equipmentLevel - owner.GetCharacterItemUpgradeLevel(this.m_characterItemData);
            bool upgraded = delta > 0 && owner.CommodityCountChangeHelper(1, this.m_characterItemData, delta, true) > 0;
            if (claimed)
            {
                owner.GetChangeListener().CharacterItemReceived(this.m_characterItemData);
                level.GetGameListener()?.OnCharacterItemClaimed(this.m_characterItemData);
            }
            else if (upgraded)
            {
                int reached = owner.GetCharacterItemUpgradeLevel(this.m_characterItemData);
                owner.GetChangeListener().CharacterItemUpgraded(this.m_characterItemData, reached);
                level.GetGameListener()?.OnCharacterItemUpgraded(this.m_characterItemData, reached);
            }
            return claimed || upgraded;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            var player = level.GetPlayerAvatar();
            return player != null && this.m_characterItemData?.IsClaimable() == true && !player.IsCharacterItemClaimed(this.m_characterItemData);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            var player = level.GetPlayerAvatar();
            var item = this.m_characterItemData;
            if (player == null || item == null || !item.IsClaimable() ||
                player.IsCharacterItemClaimed(item) && this.m_equipmentLevel <= player.GetCharacterItemUpgradeLevel(item))
                return false;

            var allowed = item.GetAllowedCharacters();
            for (int i = 0; i < allowed.Size(); i++)
            {
                if (allowed[i] is LogicHeroData hero && player.GetHeroState(hero) != 0)
                    return item.GetRequiredBlacksmithLevel(this.m_equipmentLevel) - 1 <= player.GetBlacksmithLevel();
            }

            return false;
        }

        public override LogicData GetData()
        {
            return this.m_characterItemData;
        }

        public LogicCharacterItemData GetCharacterItemData()
        {
            return this.m_characterItemData;
        }

        public void SetCharacterItemData(LogicCharacterItemData data)
        {
            this.m_characterItemData = data;
        }
    }
}
