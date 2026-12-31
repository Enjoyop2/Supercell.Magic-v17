namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarHeaderList
    {
        private readonly LogicArrayList<AllianceWarHeaderData> m_warHeaders;
        private readonly LogicArrayList<AllianceWarHeaderData> m_raidHeaders;

        public AllianceWarHeaderList()
        {
            this.m_warHeaders = new LogicArrayList<AllianceWarHeaderData>();
            this.m_raidHeaders = new LogicArrayList<AllianceWarHeaderData>();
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
                this.m_warHeaders.Add(data);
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
                this.m_raidHeaders.Add(data);
            }
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_warHeaders.Size());

            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                this.m_warHeaders[i].Encode(stream);
            }

            stream.WriteVInt(this.m_raidHeaders.Size());

            for (int i = 0; i < this.m_raidHeaders.Size(); i++)
            {
                this.m_raidHeaders[i].Encode(stream);
            }
        }

        public void Destruct()
        {
            this.Clear();
        }

        public void Clear()
        {
            this.m_warHeaders.Clear();
            this.m_raidHeaders.Clear();
        }

        public void Add(AllianceWarHeaderData data)
        {
            int type = data.GetAllianceWarType();

            LogicArrayList<AllianceWarHeaderData> list = AllianceWarHeaderData.IsRaidType(type) ? this.m_raidHeaders : this.m_warHeaders;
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

            LogicArrayList<AllianceWarHeaderData> list = AllianceWarHeaderData.IsRaidType(type) ? this.m_raidHeaders : this.m_warHeaders;
            int pos = this.GetPos(list, id, type);

            return pos >= 0 ? list[pos] : null;
        }

        public AllianceWarHeaderData Get(long stateId)
        {
            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                if (this.m_warHeaders[i].GetAllianceWarStateId() == stateId)
                {
                    return this.m_warHeaders[i];
                }
            }

            for (int i = 0; i < this.m_raidHeaders.Size(); i++)
            {
                if (this.m_raidHeaders[i].GetAllianceWarStateId() == stateId)
                {
                    return this.m_raidHeaders[i];
                }
            }

            return null;
        }

        public void Remove(long stateId)
        {
            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                if (this.m_warHeaders[i].GetAllianceWarStateId() == stateId)
                {
                    this.m_warHeaders.Remove(i);
                    break;
                }
            }

            for (int i = 0; i < this.m_raidHeaders.Size(); i++)
            {
                if (this.m_raidHeaders[i].GetAllianceWarStateId() == stateId)
                {
                    this.m_raidHeaders.Remove(i);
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

            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                if (this.m_warHeaders[i].GetAllianceWarType() == type)
                {
                    ++count;
                }
            }

            return count;
        }

        public AllianceWarHeaderData GetFirstWarWithType(int type)
        {
            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                if (this.m_warHeaders[i].GetAllianceWarType() == type)
                {
                    return this.m_warHeaders[i];
                }
            }

            return null;
        }

        public AllianceWarHeaderData GetCurrentWar()
        {
            return this.m_warHeaders.Size() != 0 ? this.m_warHeaders[0] : null;
        }

        public AllianceWarHeaderData GetCurrentClientRelevantWar()
        {
            AllianceWarHeaderData data = null;

            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                data = this.m_warHeaders[i];

                if (data.GetAllianceWarType() != 3 && data.GetAllianceWarState() != 6)
                {
                    break;
                }
            }

            return data;
        }

        public AllianceWarHeaderData GetCurrentClientRelevantRaid()
        {
            AllianceWarHeaderData data = null;

            for (int i = 0; i < this.m_raidHeaders.Size(); i++)
            {
                data = this.m_raidHeaders[i];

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

            for (int i = 0; i < this.m_warHeaders.Size(); i++)
            {
                clone.Add(this.m_warHeaders[i].Clone());
            }

            for (int i = 0; i < this.m_raidHeaders.Size(); i++)
            {
                clone.Add(this.m_raidHeaders[i].Clone());
            }

            return clone;
        }
    }
}
