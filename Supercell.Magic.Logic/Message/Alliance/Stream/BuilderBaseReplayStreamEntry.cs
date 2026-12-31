namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class BuilderBaseReplayStreamEntry : StreamEntry
    {
        private string m_replaySenderName;
        private string m_battleLogJSON;
        private int m_replayShardId;
        private LogicLong m_replayId;
        private int m_minorVersion;
        private string m_message;
        private int m_contentVersion;
        private int m_majorVersion;
        private bool m_attacker;

        public BuilderBaseReplayStreamEntry()
        {
            this.m_replaySenderName = string.Empty;
            this.m_battleLogJSON = string.Empty;
            this.m_message = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_battleLogJSON = stream.ReadStringReference(900000);
            this.m_attacker = stream.ReadBoolean();
            this.m_majorVersion = stream.ReadVInt();
            this.m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_replaySenderName = stream.ReadStringReference(900000);
            this.m_message = stream.ReadStringReference(900000);
            this.m_contentVersion = stream.ReadVInt();
            this.m_replayShardId = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteStringReference(this.m_battleLogJSON);
            encoder.WriteBoolean(this.m_attacker);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteBoolean(this.m_replayId != null);
            if (this.m_replayId != null)
                encoder.WriteLong(this.m_replayId);
            encoder.WriteStringReference(this.m_replaySenderName);
            encoder.WriteStringReference(this.m_message);
            encoder.WriteVInt(this.m_contentVersion);
            encoder.WriteVInt(this.m_replayShardId);
            encoder.WriteVInt(this.m_minorVersion);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_replaySenderName = string.Empty;
            this.m_battleLogJSON = string.Empty;
            this.m_replayShardId = 0;
            this.m_replayId = null;
            this.m_minorVersion = 0;
            this.m_message = string.Empty;
            this.m_contentVersion = 0;
            this.m_majorVersion = 0;
            this.m_attacker = false;
        }

        public void SetReplaySenderName(string value)
        {
            this.m_replaySenderName = value;
        }

        public void SetBattleLogJSON(string value)
        {
            this.m_battleLogJSON = value;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public void SetVersion(int value168, int value172, int value176)
        {
            this.m_majorVersion = value168;
            this.m_minorVersion = value172;
            this.m_contentVersion = value176;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public void SetAttacker(bool value)
        {
            this.m_attacker = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.BUILDER_BASE_REPLAY;
        }
    }
}
