namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyEmoteCommand : LogicCommand
    {
        private int m_emoteId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_emoteId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_emoteId, 125))
                this.m_emoteId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_emoteId);
        }

        public override int Execute(LogicLevel level)
        {
            var emote = LogicDataTables.GetDataById(this.m_emoteId) as LogicEmoteData;
            if (level == null || emote == null)
                return -1;
            var player = level.GetPlayerAvatar();
            var manager = level?.GetPlayerAvatar() != null ? level.GetEmoteManager() : null;
            if (player == null || manager == null)
                return -2;
            if (!level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("Emotes", true))
                return -7;
            if (player.GetTownHallLevel() < LogicDataTables.GetGlobalByName("EMOTES_MIN_TH", null).GetNumberValue() - 1)
                return -8;

            var resource = emote.GetCostResource();
            int cost = emote.GetCost();
            if (resource == null || cost < 1 || emote.GetDisabled())
                return -3;
            if (manager.HasEmote(emote))
                return -4;
            if (player.GetLeagueTier() < emote.GetMinLeagueTier())
                return -5;
            if (!player.HasEnoughResources(resource, cost, true, this, false))
                return -6;

            manager.AddEmote(emote, 3, resource, cost);
            player.CommodityCountChangeHelper(0, resource, -cost);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_EMOTE;
        }
    }
}
