namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarHeaderList
    {
        private readonly LogicArrayList<AllianceWarHeaderData> m_value0;
        private readonly LogicArrayList<AllianceWarHeaderData> m_value16;

        public AllianceWarHeaderList()
        {
            this.m_value0 = new LogicArrayList<AllianceWarHeaderData>();
            this.m_value16 = new LogicArrayList<AllianceWarHeaderData>();
        }

        public void Decode(ByteStream stream)
        {
            this.Clear();

            int warCount = stream.ReadVInt();

            if (warCount > 100)
            {
                Debugger.Error("Too many wars in the alliance");
            }

            for (int i = 0; i < warCount; i++)
            {
                AllianceWarHeaderData data = new AllianceWarHeaderData();
                data.Decode(stream);
                this.m_value0.Add(data);
            }

            int raidCount = stream.ReadVInt();

            if (raidCount > 200)
            {
                Debugger.Error("Too many raids in the alliance");
            }

            for (int i = 0; i < raidCount; i++)
            {
                AllianceWarHeaderData data = new AllianceWarHeaderData();
                data.Decode(stream);
                this.m_value16.Add(data);
            }
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value0.Size());

            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                this.m_value0[i].Encode(stream);
            }

            stream.WriteVInt(this.m_value16.Size());

            for (int i = 0; i < this.m_value16.Size(); i++)
            {
                this.m_value16[i].Encode(stream);
            }
        }

        public void Destruct()
        {
            this.Clear();
        }

        public void Clear()
        {
            this.m_value0.Clear();
            this.m_value16.Clear();
        }

        /// <summary>Replaces the entry that has the same id and type, or adds a new one.</summary>
        public void Add(AllianceWarHeaderData data)
        {
            int type = data.GetAllianceWarType();

            LogicArrayList<AllianceWarHeaderData> list = AllianceWarHeaderData.IsRaidType(type) ? this.m_value16 : this.m_value0;
            int pos = this.GetPos(list, data.GetAllianceWarId(), type);

            if (pos >= 0)
            {
                list[pos] = data;
            }
            else
            {
                list.Add(data);
            }
        }

        public AllianceWarHeaderData Get(LogicLong id, int type)
        {
            if (id == null)
            {
                return null;
            }

            LogicArrayList<AllianceWarHeaderData> list = AllianceWarHeaderData.IsRaidType(type) ? this.m_value16 : this.m_value0;
            int pos = this.GetPos(list, id, type);

            return pos >= 0 ? list[pos] : null;
        }

        public AllianceWarHeaderData Get(long stateId)
        {
            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (this.m_value0[i].GetAllianceWarStateId() == stateId)
                {
                    return this.m_value0[i];
                }
            }

            for (int i = 0; i < this.m_value16.Size(); i++)
            {
                if (this.m_value16[i].GetAllianceWarStateId() == stateId)
                {
                    return this.m_value16[i];
                }
            }

            return null;
        }

        public void Remove(long stateId)
        {
            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (this.m_value0[i].GetAllianceWarStateId() == stateId)
                {
                    this.m_value0.Remove(i);
                    break;
                }
            }

            for (int i = 0; i < this.m_value16.Size(); i++)
            {
                if (this.m_value16[i].GetAllianceWarStateId() == stateId)
                {
                    this.m_value16.Remove(i);
                    break;
                }
            }
        }

        public int GetPos(LogicArrayList<AllianceWarHeaderData> list, LogicLong id, int type)
        {
            for (int i = 0; i < list.Size(); i++)
            {
                if (list[i].GetAllianceWarType() == type && LogicLong.Equals(list[i].GetAllianceWarId(), id))
                {
                    return i;
                }
            }

            return -1;
        }

        public int GetNumWarsWithType(int type)
        {
            int count = 0;

            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (this.m_value0[i].GetAllianceWarType() == type)
                {
                    ++count;
                }
            }

            return count;
        }

        public AllianceWarHeaderData GetFirstWarWithType(int type)
        {
            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (this.m_value0[i].GetAllianceWarType() == type)
                {
                    return this.m_value0[i];
                }
            }

            return null;
        }

        public AllianceWarHeaderData GetCurrentWar()
        {
            return this.m_value0.Size() != 0 ? this.m_value0[0] : null;
        }

        /// <summary>The first war that is not of type 3 and not in state 6. Falls back to the last one looked at.</summary>
        public AllianceWarHeaderData GetCurrentClientRelevantWar()
        {
            AllianceWarHeaderData data = null;

            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                data = this.m_value0[i];

                if (data.GetAllianceWarType() != 3 && data.GetAllianceWarState() != 6)
                {
                    break;
                }
            }

            return data;
        }

        /// <summary>The first raid that is not of type 5 or 6 and not in state 6. Falls back to the last one looked at.</summary>
        public AllianceWarHeaderData GetCurrentClientRelevantRaid()
        {
            AllianceWarHeaderData data = null;

            for (int i = 0; i < this.m_value16.Size(); i++)
            {
                data = this.m_value16[i];

                if (data.GetAllianceWarType() != 6 && data.GetAllianceWarType() != 5 && data.GetAllianceWarState() != 6)
                {
                    break;
                }
            }

            return data;
        }

        public AllianceWarHeaderList Clone()
        {
            AllianceWarHeaderList clone = new AllianceWarHeaderList();

            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                clone.Add(this.m_value0[i].Clone());
            }

            for (int i = 0; i < this.m_value16.Size(); i++)
            {
                clone.Add(this.m_value16[i].Clone());
            }

            return clone;
        }
    }
}
