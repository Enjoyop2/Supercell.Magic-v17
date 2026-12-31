namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetActionEmoteCommand : LogicCommand
    {
        private int m_emoteId;
        private int m_slot = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_emoteId = stream.ReadVInt();
            this.m_slot = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_emoteId);
            encoder.WriteVInt(this.m_slot);
        }

        public override int Execute(LogicLevel level)
        {
            var manager = level?.GetPlayerAvatar() != null ? level.GetEmoteManager() : null;
            if (manager == null)
                return -1;
            if (!level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("Emotes", true))
                return -3;
            if ((uint) this.m_slot > 5)
                return -2;

            var emote = LogicDataTables.GetDataById(this.m_emoteId) as LogicEmoteData;
            if (manager.SetActionEmote(this.m_slot, emote))
                level.ActionEmoteChanged(this.m_slot, emote);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ACTION_EMOTE;
        }
    }
}
