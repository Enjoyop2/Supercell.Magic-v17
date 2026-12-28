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
        private int m_value120;
        private string m_value72;
        private int m_value92;
        private LogicLong m_value56;
        private string m_value128;
        private int m_value80;
        private int m_value116;
        private int m_value88;
        private int m_value112;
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

            this.m_replayShardId = stream.ReadVInt();
            this.m_value136 = stream.ReadString(900000);
            this.m_value52 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_value64 = stream.ReadLong();
            }

            this.m_value120 = stream.ReadVInt();
            this.m_value72 = stream.ReadString(2048);
            this.m_value92 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_value56 = stream.ReadLong();
            }

            this.m_value128 = stream.ReadString(900000);
            this.m_value80 = stream.ReadVInt();
            this.m_value116 = stream.ReadVInt();
            this.m_value88 = stream.ReadVInt();
            this.m_value112 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_replayId = stream.ReadLong();
            }

            this.m_value84 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_replayShardId);
            encoder.WriteString(this.m_value136);
            encoder.WriteVInt(this.m_value52);

            if (this.m_value64 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value64);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value120);
            encoder.WriteString(this.m_value72);
            encoder.WriteVInt(this.m_value92);

            if (this.m_value56 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value56);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteString(this.m_value128);
            encoder.WriteVInt(this.m_value80);
            encoder.WriteVInt(this.m_value116);
            encoder.WriteVInt(this.m_value88);
            encoder.WriteVInt(this.m_value112);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value84);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_replayShardId = -1;
            this.m_value136 = null;
            this.m_value52 = 1;
            this.m_value64 = null;
            this.m_value120 = 0;
            this.m_value72 = null;
            this.m_value92 = 0;
            this.m_value56 = null;
            this.m_value128 = null;
            this.m_value80 = 0;
            this.m_value116 = 0;
            this.m_value88 = 0;
            this.m_value112 = 0;
            this.m_replayId = null;
            this.m_value84 = 0;
        }

        /// <summary>BuilderBaseBattleLogItem::startReplay (0x10031D42C) asks for the replay with this shard and id.</summary>
        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return this.m_streamEntryType;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            BuilderBaseBattleReportStreamEntry battleReportEntry = (BuilderBaseBattleReportStreamEntry) entry;

            this.m_value128 = battleReportEntry.m_value128;
            battleReportEntry.m_value128 = null;
            this.m_value84 = battleReportEntry.m_value84;
            this.m_value88 = battleReportEntry.m_value88;
            this.m_value92 = battleReportEntry.m_value92;
            this.m_replayShardId = battleReportEntry.m_replayShardId;
            this.m_replayId = battleReportEntry.m_replayId;
            battleReportEntry.m_replayId = null;
            this.m_value112 = battleReportEntry.m_value112;
            this.m_value116 = battleReportEntry.m_value116;
            this.m_value120 = battleReportEntry.m_value120;
            this.m_value52 = battleReportEntry.m_value52;
        }
    }
}
