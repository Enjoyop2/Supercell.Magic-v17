namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicDataPair
    {
        private LogicData m_first;
        private LogicData m_second;

        public void Decode(ByteStream stream)
        {
            this.m_first = ByteStreamHelper.ReadDataReference(stream);
            this.m_second = ByteStreamHelper.ReadDataReference(stream);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_first);
            ByteStreamHelper.WriteDataReference(encoder, this.m_second);
        }

        public void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_first = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "f", 0));
            this.m_second = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "s", 0));
        }

        public void WriteToJSON(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "f", this.m_first);
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "s", this.m_second);
        }

        public static LogicJSONArray WriteToJSON(LogicArrayList<LogicDataPair> pairs, bool flat)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(flat ? 2 * pairs.Size() : pairs.Size());

            for (int i = 0; i < pairs.Size(); i++)
            {
                if (flat)
                {
                    jsonArray.Add(new LogicJSONNumber(pairs[i].m_first?.GetGlobalID() ?? 0));
                    jsonArray.Add(new LogicJSONNumber(pairs[i].m_second?.GetGlobalID() ?? 0));
                }
                else
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();
                    pairs[i].WriteToJSON(jsonObject);
                    jsonArray.Add(jsonObject);
                }
            }

            return jsonArray;
        }

        public static void ReadFromJSON(LogicJSONArray jsonArray, LogicArrayList<LogicDataPair> pairs)
        {
            pairs.Clear();

            if (jsonArray == null || jsonArray.Size() == 0)
            {
                return;
            }

            bool flat = jsonArray.Get(0).GetJSONNodeType() == LogicJSONNodeType.NUMBER;

            for (int i = 0; flat ? i + 1 < jsonArray.Size() : i < jsonArray.Size(); i += flat ? 2 : 1)
            {
                LogicDataPair pair = new LogicDataPair();

                if (flat)
                {
                    pair.m_first = LogicDataTables.GetDataById(jsonArray.GetJSONNumber(i).GetIntValue());
                    pair.m_second = LogicDataTables.GetDataById(jsonArray.GetJSONNumber(i + 1).GetIntValue());
                }
                else
                {
                    pair.ReadFromJSON(jsonArray.GetJSONObject(i));
                }

                pairs.Add(pair);
            }
        }

        public static LogicData GetSecond(LogicArrayList<LogicDataPair> pairs, LogicData first)
        {
            int index = LogicDataPair.GetDataIndex(pairs, first);
            return index != -1 ? pairs[index].m_second : null;
        }

        public static void SetSecond(LogicArrayList<LogicDataPair> pairs, LogicData first, LogicData second)
        {
            int index = LogicDataPair.GetDataIndex(pairs, first);

            if (index != -1)
            {
                pairs[index].m_second = second;
            }
            else
            {
                pairs.Add(new LogicDataPair { m_first = first, m_second = second });
            }
        }

        public static int GetDataIndex(LogicArrayList<LogicDataPair> pairs, LogicData first)
        {
            for (int i = 0; i < pairs.Size(); i++)
            {
                if (pairs[i].m_first == first)
                {
                    return i;
                }
            }

            return -1;
        }

        public void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicDataPair");
            if (this.m_first != null)
                checksumHelper.WriteValue("first", this.m_first.GetGlobalID());
            if (this.m_second != null)
                checksumHelper.WriteValue("second", this.m_second.GetGlobalID());
            checksumHelper.EndObject();
        }

        public LogicData GetFirst() => this.m_first;
        public void SetFirst(LogicData value) => this.m_first = value;
        public LogicData GetSecond() => this.m_second;
        public void SetSecond(LogicData value) => this.m_second = value;
    }
}
