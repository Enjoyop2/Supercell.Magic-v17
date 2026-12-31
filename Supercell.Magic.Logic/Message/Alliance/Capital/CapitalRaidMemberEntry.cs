namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidMemberEntry
    {
        private int m_totalLooted;
        private string m_name = string.Empty;
        private LogicLong m_seasonId;
        private LogicArrayList<CapitalRaidAttackReplayEntry> m_attacks;
        private int m_attackCount;
        private int m_attackLimit;
        private int m_bonusAttacks;
        private LogicLong m_avatarId;

        public int GetTotalLooted() => this.m_totalLooted;

        public void SetTotalLooted(int value) => this.m_totalLooted = value;

        public string GetName() => this.m_name;

        public void SetName(string value) => this.m_name = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public LogicArrayList<CapitalRaidAttackReplayEntry> GetAttacks() => this.m_attacks;

        public void SetAttacks(LogicArrayList<CapitalRaidAttackReplayEntry> value) => this.m_attacks = value;

        public int GetAttackCount() => this.m_attackCount;

        public void SetAttackCount(int value) => this.m_attackCount = value;

        public int GetAttackLimit() => this.m_attackLimit;

        public void SetAttackLimit(int value) => this.m_attackLimit = value;

        public int GetBonusAttacks() => this.m_bonusAttacks;

        public void SetBonusAttacks(int value) => this.m_bonusAttacks = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public void Decode(ByteStream stream)
        {
            this.m_attacks = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                if (count > 20)
                    Debugger.Error("Too many items in array decode.");
                this.m_attacks = new LogicArrayList<CapitalRaidAttackReplayEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidAttackReplayEntry item = null;
                    if (stream.ReadBoolean())
                    {
                        item = new CapitalRaidAttackReplayEntry();
                        item.Decode(stream);
                    }
                    this.m_attacks.Add(item);
                }
            }
            this.m_bonusAttacks = stream.ReadVInt();
            this.m_totalLooted = stream.ReadVInt();
            this.m_seasonId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_name = stream.ReadStringReference(900000);
            this.m_attackLimit = stream.ReadVInt();
            this.m_attackCount = stream.ReadVInt();
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_attacks != null);
            if (this.m_attacks != null)
            {
                encoder.WriteVInt(this.m_attacks.Size());
                for (int i = 0; i < this.m_attacks.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_attacks[i] != null);
                    this.m_attacks[i]?.Encode(encoder);
                }
            }
            encoder.WriteVInt(this.m_bonusAttacks);
            encoder.WriteVInt(this.m_totalLooted);
            encoder.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                encoder.WriteLong(this.m_seasonId);
            encoder.WriteStringReference(this.m_name);
            encoder.WriteVInt(this.m_attackLimit);
            encoder.WriteVInt(this.m_attackCount);
            encoder.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                encoder.WriteLong(this.m_avatarId);
        }
    }
}
