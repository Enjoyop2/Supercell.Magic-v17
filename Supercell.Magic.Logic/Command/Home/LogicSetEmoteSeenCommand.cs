namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetEmoteSeenCommand : LogicCommand
    {
        private int m_emoteId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_emoteId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_emoteId);
        }

        public override int Execute(LogicLevel level)
        {
            var manager = level?.GetPlayerAvatar() != null ? level.GetEmoteManager() : null;
            if (manager == null)
                return -1;
            var emote = LogicDataTables.GetDataById(this.m_emoteId) as LogicEmoteData;
            if (emote == null)
                return -2;
            manager.SetSeen(emote);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_EMOTE_SEEN;
        }
    }
}
