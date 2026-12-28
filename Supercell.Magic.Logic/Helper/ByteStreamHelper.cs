namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public static class ByteStreamHelper
    {
        public static void WriteIntArrayList(ChecksumEncoder encoder, LogicArrayList<int> values)
        {
            encoder.WriteVInt(values.Size());
            for (int i = 0; i < values.Size(); i++)
                encoder.WriteVInt(values[i]);
        }

        public static void ReadIntArrayList(ByteStream stream, LogicArrayList<int> values)
        {
            values.Clear();
            int count = stream.ReadVInt();
            for (int i = 0; i < count; i++)
                values.Add(stream.ReadVInt());
        }

        public static LogicData ReadDataReference(ByteStream stream)
        {
            return LogicDataTables.GetDataById(stream.ReadInt());
        }

        public static LogicData ReadDataReference(ByteStream stream, LogicDataType tableIndex)
        {
            int globalId = stream.ReadInt();

            if (GlobalID.GetClassID(globalId) == (int) tableIndex + 1)
                return LogicDataTables.GetDataById(globalId);
            return null;
        }

        public static LogicData ReadDataReference(ByteStream stream, LogicDataType tableIndex, LogicDataType otherTableIndex)
        {
            return LogicDataTables.GetDataById(stream.ReadInt(), tableIndex, otherTableIndex);
        }

        public static void WriteDataReference(ChecksumEncoder encoder, LogicData data)
        {
            encoder.WriteInt(data != null ? data.GetGlobalID() : 0);
        }
    }
}