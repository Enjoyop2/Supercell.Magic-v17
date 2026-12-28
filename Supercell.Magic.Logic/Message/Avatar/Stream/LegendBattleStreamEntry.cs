namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LegendBattleStreamEntry : AvatarStreamEntry
    {
        private int m_state;
        private int m_tournamentId;
        private int m_dayNumber;
        private string m_battleLogJSON;
        private string m_replayJSON;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private string m_allianceName;
        private int m_replayShardId;
        private LogicLong m_replayId;
        private readonly AvatarStreamEntryType m_streamEntryType;

        public LegendBattleStreamEntry(AvatarStreamEntryType streamEntryType)
        {
            this.m_streamEntryType = streamEntryType;
            this.m_tournamentId = -1;
            this.m_dayNumber = -1;
            this.m_allianceName = string.Empty;
            this.m_replayShardId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_state = stream.ReadInt();
            this.m_tournamentId = stream.ReadInt();
            this.m_dayNumber = stream.ReadInt();
            this.m_battleLogJSON = stream.ReadString(900000);
            this.m_majorVersion = stream.ReadInt();
            this.m_minorVersion = stream.ReadInt();
            this.m_contentVersion = stream.ReadInt();
            this.m_allianceName = stream.ReadStringReference(900000);

            if (stream.ReadBoolean())
            {
                this.m_replayShardId = stream.ReadInt();
                this.m_replayId = stream.ReadLong();
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_state);
            encoder.WriteInt(this.m_tournamentId);
            encoder.WriteInt(this.m_dayNumber);
            encoder.WriteString(this.m_battleLogJSON);
            encoder.WriteInt(this.m_majorVersion);
            encoder.WriteInt(this.m_minorVersion);
            encoder.WriteInt(this.m_contentVersion);
            encoder.WriteStringReference(this.m_allianceName);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteInt(this.m_replayShardId);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_state = 0;
            this.m_tournamentId = -1;
            this.m_dayNumber = -1;
            this.m_battleLogJSON = null;
            this.m_replayJSON = null;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_allianceName = string.Empty;
            this.m_replayShardId = -1;
            this.m_replayId = null;
        }

        public int GetState()
        {
            return this.m_state;
        }

        public int GetTournamentId()
        {
            return this.m_tournamentId;
        }

        public int GetDayNumber()
        {
            return this.m_dayNumber;
        }

        public string GetBattleLogJSON()
        {
            return this.m_battleLogJSON;
        }

        public string GetReplayJSON()
        {
            return this.m_replayJSON;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public int GetMinorVersion()
        {
            return this.m_minorVersion;
        }

        public int GetContentVersion()
        {
            return this.m_contentVersion;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return this.m_streamEntryType;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            if (entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_DEFENDER_BATTLE || entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_ATTACKER_BATTLE)
            {
                LegendBattleStreamEntry legendBattleEntry = (LegendBattleStreamEntry) entry;

                this.m_state = legendBattleEntry.m_state;
                this.m_replayShardId = legendBattleEntry.m_replayId != null ? legendBattleEntry.m_replayShardId : -1;
                this.m_replayId = legendBattleEntry.m_replayId?.Clone();
                this.m_battleLogJSON = legendBattleEntry.m_battleLogJSON;
                this.m_majorVersion = legendBattleEntry.m_majorVersion;
                this.m_minorVersion = legendBattleEntry.m_minorVersion;
                this.m_contentVersion = legendBattleEntry.m_contentVersion;
            }
        }
    }
}
