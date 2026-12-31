namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableEmote : LogicDeliverable
    {
        private LogicEmoteData m_emote;
        private int m_emoteId;

        public override int GetDeliverableType() => 29;
        public override LogicData GetData() => this.m_emote;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_emoteId = stream.ReadInt();
            this.m_emote = (LogicEmoteData) LogicDataTables.GetDataById(this.m_emoteId, LogicDataType.EMOTE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_emote?.GetGlobalID() ?? this.m_emoteId);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_emoteId = System.Math.Max(0, LogicJSONHelper.GetInt(jsonObject, "emote", 0));
            this.m_emote = (LogicEmoteData) LogicDataTables.GetDataById(this.m_emoteId, LogicDataType.EMOTE);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            jsonObject.Put("emote", new LogicJSONString((this.m_emote?.GetGlobalID() ?? this.m_emoteId).ToString()));
        }

        // Dormant IDs are valid for delivery only.
        public override bool IsRevokable() => true;

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.m_emote == null
                ? !this.IsRevoke() && this.m_emoteId != 0
                : level.GetPlayerAvatar()?.HasEmote(this.m_emote) != true;
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return this.m_emote != null && level.GetGameMode().GetConfiguration().IsDynamicFeatureFlagOn("Emotes", true)
                   && this.CanBeDeliver(level, false);
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.m_emote == null)
                return !this.IsRevoke() && this.m_emoteId != 0;

            if (this.IsRevoke())
            {
                level.GetEmoteManager().RemoveEmote(this.m_emote);
            }
            else
            {
                level.GetEmoteManager().GiveEmote(this.m_emote, 5, 0, 0);
            }

            return true;
        }
    }
}
