namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicDataPair
    {
        public LogicData First { get; set; }
        public LogicData Second { get; set; }

        public void Decode(ByteStream stream)
        {
            this.First = ByteStreamHelper.ReadDataReference(stream);
            this.Second = ByteStreamHelper.ReadDataReference(stream);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.First);
            ByteStreamHelper.WriteDataReference(encoder, this.Second);
        }

        public void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.First = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "f", 0));
            this.Second = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "s", 0));
        }

        public void WriteToJSON(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "f", this.First);
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "s", this.Second);
        }

        public static LogicJSONArray WriteToJSON(LogicArrayList<LogicDataPair> pairs, bool flat)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(flat ? 2 * pairs.Size() : pairs.Size());

            for (int i = 0; i < pairs.Size(); i++)
            {
                if (flat)
                {
                    jsonArray.Add(new LogicJSONNumber(pairs[i].First?.GetGlobalID() ?? 0));
                    jsonArray.Add(new LogicJSONNumber(pairs[i].Second?.GetGlobalID() ?? 0));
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
                    pair.First = LogicDataTables.GetDataById(jsonArray.GetJSONNumber(i).GetIntValue());
                    pair.Second = LogicDataTables.GetDataById(jsonArray.GetJSONNumber(i + 1).GetIntValue());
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
            return index != -1 ? pairs[index].Second : null;
        }

        public static void SetSecond(LogicArrayList<LogicDataPair> pairs, LogicData first, LogicData second)
        {
            int index = LogicDataPair.GetDataIndex(pairs, first);

            if (index != -1)
            {
                pairs[index].Second = second;
            }
            else
            {
                pairs.Add(new LogicDataPair { First = first, Second = second });
            }
        }

        public static int GetDataIndex(LogicArrayList<LogicDataPair> pairs, LogicData first)
        {
            for (int i = 0; i < pairs.Size(); i++)
            {
                if (pairs[i].First == first)
                {
                    return i;
                }
            }

            return -1;
        }

        public void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicDataPair");
            if (this.First != null)
                checksumHelper.WriteValue("first", this.First.GetGlobalID());
            if (this.Second != null)
                checksumHelper.WriteValue("second", this.Second.GetGlobalID());
            checksumHelper.EndObject();
        }
    }
}
