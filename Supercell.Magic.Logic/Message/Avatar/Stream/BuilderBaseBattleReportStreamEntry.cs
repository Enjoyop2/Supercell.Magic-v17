namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class BuilderBaseBattleReportStreamEntry : AvatarStreamEntry
    {
        private int m_replayShardId;
        private string m_value136;
        private int m_value52;
        private LogicLong m_value64;
        private int m_contentVersion;
        private string m_value72;
        private int m_value92;
        private LogicLong m_value56;
        private string m_battleLogJSON;
        private int m_value80;
        private int m_minorVersion;
        private int m_value88;
        private int m_majorVersion;
        private LogicLong m_replayId;
        private int m_value84;
        private readonly AvatarStreamEntryType m_streamEntryType;

        public BuilderBaseBattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
        {
            this.m_streamEntryType = streamEntryType;
            this.m_replayShardId = -1;
            this.m_value52 = 1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_majorVersion = stream.ReadVInt();
            this.m_contentVersion = stream.ReadVInt();
            this.m_replayShardId = stream.ReadVInt();
            this.m_value72 = stream.ReadString(2048);
            this.m_value56 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value80 = stream.ReadVInt();
            this.m_value88 = stream.ReadVInt();
            this.m_value64 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value84 = stream.ReadVInt();
            this.m_value92 = stream.ReadVInt();
            this.m_battleLogJSON = stream.ReadString(900000);
            this.m_value136 = stream.ReadString(900000);
            this.m_value52 = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_replayId != null);
            if (this.m_replayId != null)
                encoder.WriteLong(this.m_replayId);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteVInt(this.m_contentVersion);
            encoder.WriteVInt(this.m_replayShardId);
            encoder.WriteString(this.m_value72);
            encoder.WriteBoolean(this.m_value56 != null);
            if (this.m_value56 != null)
                encoder.WriteLong(this.m_value56);
            encoder.WriteVInt(this.m_value80);
            encoder.WriteVInt(this.m_value88);
            encoder.WriteBoolean(this.m_value64 != null);
            if (this.m_value64 != null)
                encoder.WriteLong(this.m_value64);
            encoder.WriteVInt(this.m_value84);
            encoder.WriteVInt(this.m_value92);
            encoder.WriteString(this.m_battleLogJSON);
            encoder.WriteString(this.m_value136);
            encoder.WriteVInt(this.m_value52);
            encoder.WriteVInt(this.m_minorVersion);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_replayShardId = -1;
            this.m_value136 = null;
            this.m_value52 = 1;
            this.m_value64 = null;
            this.m_contentVersion = 0;
            this.m_value72 = null;
            this.m_value92 = 0;
            this.m_value56 = null;
            this.m_battleLogJSON = null;
            this.m_value80 = 0;
            this.m_minorVersion = 0;
            this.m_value88 = 0;
            this.m_majorVersion = 0;
            this.m_replayId = null;
            this.m_value84 = 0;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public void SetMajorVersion(int value)
        {
            this.m_majorVersion = value;
        }

        public void SetMinorVersion(int value)
        {
            this.m_minorVersion = value;
        }

        public void SetContentVersion(int value)
        {
            this.m_contentVersion = value;
        }

        public void SetBattleLogJSON(string value)
        {
            this.m_battleLogJSON = value;
        }

        public void SetValue56(LogicLong value)
        {
            this.m_value56 = value;
        }

        public void SetValue64(LogicLong value)
        {
            this.m_value64 = value;
        }

        public void SetValue72(string value)
        {
            this.m_value72 = value;
        }

        public void SetValue80(int value)
        {
            this.m_value80 = value;
        }

        public void SetValue84(int value)
        {
            this.m_value84 = value;
        }

        public void SetValue88(int value)
        {
            this.m_value88 = value;
        }

        public void SetValue92(int value)
        {
            this.m_value92 = value;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return this.m_streamEntryType;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            BuilderBaseBattleReportStreamEntry battleReportEntry = (BuilderBaseBattleReportStreamEntry) entry;

            this.m_battleLogJSON = battleReportEntry.m_battleLogJSON;
            battleReportEntry.m_battleLogJSON = null;
            this.m_value84 = battleReportEntry.m_value84;
            this.m_value88 = battleReportEntry.m_value88;
            this.m_value92 = battleReportEntry.m_value92;
            this.m_replayShardId = battleReportEntry.m_replayShardId;
            this.m_replayId = battleReportEntry.m_replayId;
            battleReportEntry.m_replayId = null;
            this.m_majorVersion = battleReportEntry.m_majorVersion;
            this.m_minorVersion = battleReportEntry.m_minorVersion;
            this.m_contentVersion = battleReportEntry.m_contentVersion;
            this.m_value52 = battleReportEntry.m_value52;
        }
    }
}
