namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LeagueGroupMemberEntryListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26050;

        private long m_seasonId;
        private int m_maxBattleCount;
        private int m_value164;
        private int m_value144;
        private LogicArrayList<LeagueGroupBattleEntry> m_battles;
        private int m_value168;
        private LogicArrayList<LeagueGroupMemberEntry> m_members;
        private bool m_value160;
        private bool m_value176;

        public LeagueGroupMemberEntryListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 74;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public int GetMaxBattleCount() => this.m_maxBattleCount;

        public void SetMaxBattleCount(int value) => this.m_maxBattleCount = value;

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public LogicArrayList<LeagueGroupBattleEntry> GetBattles() => this.m_battles;

        public void SetBattles(LogicArrayList<LeagueGroupBattleEntry> value) => this.m_battles = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public LogicArrayList<LeagueGroupMemberEntry> GetMembers() => this.m_members;

        public void SetMembers(LogicArrayList<LeagueGroupMemberEntry> value) => this.m_members = value;

        public bool GetValue160() => this.m_value160;

        public void SetValue160(bool value) => this.m_value160 = value;

        public bool GetValue176() => this.m_value176;

        public void SetValue176(bool value) => this.m_value176 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonId = this.m_stream.ReadVLong();
            this.m_maxBattleCount = this.m_stream.ReadVInt();
            this.m_value164 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadVInt();
            this.m_battles = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_battles = new LogicArrayList<LeagueGroupBattleEntry>();
                for (int i = 0; i < count; i++)
                {
                    var entry = this.m_stream.ReadBoolean() ? new LeagueGroupBattleEntry() : null;
                    entry?.Decode(this.m_stream);
                    this.m_battles.Add(entry);
                }
            }
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_members = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_members = new LogicArrayList<LeagueGroupMemberEntry>();
                for (int i = 0; i < count; i++)
                {
                    var entry = this.m_stream.ReadBoolean() ? new LeagueGroupMemberEntry() : null;
                    entry?.Decode(this.m_stream);
                    this.m_members.Add(entry);
                }
            }
            this.m_value160 = this.m_stream.ReadBoolean();
            this.m_value176 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_seasonId);
            this.m_stream.WriteVInt(this.m_maxBattleCount);
            this.m_stream.WriteVInt(this.m_value164);
            this.m_stream.WriteVInt(this.m_value144);
            this.m_stream.WriteBoolean(this.m_battles != null);
            if (this.m_battles != null)
            {
                this.m_stream.WriteVInt(this.m_battles.Size());
                for (int i = 0; i < this.m_battles.Size(); i++)
                {
                    var entry = this.m_battles[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteBoolean(this.m_members != null);
            if (this.m_members != null)
            {
                this.m_stream.WriteVInt(this.m_members.Size());
                for (int i = 0; i < this.m_members.Size(); i++)
                {
                    var entry = this.m_members[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteBoolean(this.m_value160);
            this.m_stream.WriteBoolean(this.m_value176);
        }
    }
}
