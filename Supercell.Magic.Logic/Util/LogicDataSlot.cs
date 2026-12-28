namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicDataSlot
    {
        private LogicData m_data;
        private int m_count;

        public LogicDataSlot(LogicData data, int count)
        {
            this.m_data = data;
            this.m_count = count;
        }

        public LogicDataSlot Clone()
        {
            return new LogicDataSlot(this.m_data, this.m_count);
        }

        public void Destruct()
        {
            this.m_data = null;
        }

        public void Decode(ByteStream stream)
        {
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_count = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_count);
        }

        public static void Encode(LogicArrayList<LogicDataSlot> slots, ChecksumEncoder encoder)
        {
            encoder.WriteVInt(slots.Size());

            for (int i = 0; i < slots.Size(); i++)
            {
                slots[i].Encode(encoder);
            }
        }

        public static void Decode(ByteStream stream, LogicArrayList<LogicDataSlot> slots)
        {
            slots.Clear();

            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot slot = new LogicDataSlot(null, 0);
                slot.Decode(stream);

                if (slot.GetData() != null)
                {
                    slots.Add(slot);
                }
            }
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetCount()
        {
            return this.m_count;
        }

        public void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicDataSlot");

            if (this.m_data != null)
            {
                checksumHelper.WriteValue("globalID", this.m_data.GetGlobalID());
            }

            checksumHelper.WriteValue("m_count", this.m_count);
            checksumHelper.EndObject();
        }

        public void SetCount(int count)
        {
            this.m_count = count;
        }

        /// <returns>-1 when no slot holds the data.</returns>
        public static int GetDataIndex(LogicArrayList<LogicDataSlot> slots, LogicData data)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    return i;
                }
            }

            return -1;
        }

        public static int GetCount(LogicArrayList<LogicDataSlot> slots, LogicData data)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    return slots[i].GetCount();
                }
            }

            return 0;
        }

        /// <summary>The count of the slot number <paramref name="index" /> among those of the data.</summary>
        public static int GetCount(LogicArrayList<LogicDataSlot> slots, LogicData data, int index)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data && index-- <= 0)
                {
                    return slots[i].GetCount();
                }
            }

            return 0;
        }

        public static void SetCount(LogicArrayList<LogicDataSlot> slots, LogicData data, int count)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    slots[i].SetCount(count);
                    return;
                }
            }

            slots.Add(new LogicDataSlot(data, count));
        }

        public static void AddCount(LogicArrayList<LogicDataSlot> slots, LogicData data, int count)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    slots[i].SetCount(slots[i].GetCount() + count);
                    return;
                }
            }

            slots.Add(new LogicDataSlot(data, count));
        }

        public static void CopyArray(LogicArrayList<LogicDataSlot> source, LogicArrayList<LogicDataSlot> destination)
        {
            destination.Clear();

            for (int i = 0; i < source.Size(); i++)
            {
                destination.Add(source[i].Clone());
            }
        }

        public void ReadFromJSON(LogicJSONObject jsonObject)
        {
            LogicJSONNumber id = jsonObject.GetJSONNumber("id");

            if (id != null && id.GetIntValue() != 0)
            {
                this.m_data = LogicDataTables.GetDataById(id.GetIntValue());
            }

            this.m_count = LogicJSONHelper.GetInt(jsonObject, "cnt", 0);
        }

        public void WriteToJSON(LogicJSONObject jsonObject)
        {
            jsonObject.Put("id", new LogicJSONNumber(this.m_data != null ? this.m_data.GetGlobalID() : 0));
            jsonObject.Put("cnt", new LogicJSONNumber(this.m_count));
        }

        public static LogicJSONArray WriteToJSON(LogicArrayList<LogicDataSlot> slots, bool flat)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(flat ? 2 * slots.Size() : slots.Size());

            for (int i = 0; i < slots.Size(); i++)
            {
                if (flat)
                {
                    jsonArray.Add(new LogicJSONNumber(slots[i].m_data != null ? slots[i].m_data.GetGlobalID() : 0));
                    jsonArray.Add(new LogicJSONNumber(slots[i].m_count));
                }
                else
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();
                    slots[i].WriteToJSON(jsonObject);
                    jsonArray.Add(jsonObject);
                }
            }

            return jsonArray;
        }

        public static void ReadFromJSON(LogicJSONArray jsonArray, LogicArrayList<LogicDataSlot> slots)
        {
            slots.Clear();

            if (jsonArray == null || jsonArray.Size() == 0)
            {
                return;
            }

            if (jsonArray.Get(0).GetJSONNodeType() == LogicJSONNodeType.NUMBER)
            {
                for (int i = 0; i + 1 < jsonArray.Size(); i += 2)
                {
                    slots.Add(new LogicDataSlot(LogicDataTables.GetDataById(jsonArray.GetJSONNumber(i).GetIntValue()), jsonArray.GetJSONNumber(i + 1).GetIntValue()));
                }
            }
            else
            {
                for (int i = 0; i < jsonArray.Size(); i++)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.ReadFromJSON(jsonArray.GetJSONObject(i));
                    slots.Add(slot);
                }
            }
        }
    }
}
