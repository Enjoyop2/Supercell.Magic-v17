namespace Supercell.Magic.Titan.CSV
{
    using System;
    using System.Buffers.Binary;
    using System.IO;
    using System.Text;

    public static class CSVIndex
    {
        private const int Text = 0, Integer = 1, Boolean = 2;

        // Slot numbers refer to FlatBuffer fields.
        private static readonly (int Slot, string Name, int Type)[] Effects =
        {
            (2, "Looping", Boolean), (3, "Targeted", Boolean), (4, "AttachToParent", Boolean),
            (5, "CameraShake", Integer), (6, "CameraShakeTimeMS", Integer), (7, "CameraShakeInReplay", Boolean),
            (11, "PitchIncrease", Integer), (13, "SpawnLimit", Integer), (14, "MaxInstances", Integer),
            (15, "Beam", Boolean), (16, "DestroyWhenParentDies", Boolean), (17, "SortInFrontOfParent", Boolean),
            (18, "DetachAfterStart", Boolean), (19, "StopSound", Boolean), (20, "OrientToParent", Boolean),
            (21, "OffsetFromGunBone", Boolean), (22, "FadeMusic", Boolean), (24, "MinLifeTime", Integer),
            (25, "SoundDelay", Integer), (26, "OffsetX", Integer), (27, "OffsetY", Integer), (28, "OffsetZ", Integer),
            (29, "Scale", Integer), (30, "LifeTimeScale", Integer), (31, "FadeIn", Integer), (32, "FadeOut", Integer)
        };

        private static readonly (int Slot, string Name, int Type)[] Emitters =
        {
            (1, "ParticleCount", Integer), (2, "EmissionTime", Integer), (3, "MinLife", Integer), (4, "MaxLife", Integer),
            (5, "MinHorizAngle", Integer), (6, "MaxHorizAngle", Integer), (7, "MinVertAngle", Integer), (8, "MaxVertAngle", Integer),
            (9, "MinSpeed", Integer), (10, "MaxSpeed", Integer), (11, "StartX", Integer), (12, "StartY", Integer),
            (13, "StartZ", Integer), (14, "TargetedEndZ", Integer), (15, "Gravity", Integer), (16, "OrientToMovement", Boolean),
            (18, "BounceFromGround", Boolean), (19, "IsIsoParticle", Boolean), (22, "Inertia", Integer), (23, "Slowdown", Integer),
            (24, "StartRadiusMin", Integer), (25, "StartRadiusMax", Integer), (26, "StartScale", Integer),
            (27, "EndScale", Integer), (28, "MinRotate", Integer), (29, "MaxRotate", Integer), (30, "ParticleFadeOutTime", Integer),
            (31, "ScaleTimeline", Boolean), (32, "FadeInTime", Integer), (33, "FadeOutTime", Integer), (34, "StartAngleMin", Integer),
            (35, "StartAngleMax", Integer), (36, "ScaleRandomMin", Integer), (37, "ScaleRandomMax", Integer),
            (38, "Alpha", Integer), (39, "OrientToEmission", Boolean)
        };

        private static readonly (int Slot, string Name, int Type)[] Decorations =
        {
            (0, "Width", Integer), (1, "Height", Integer), (2, "PassableSubtilesAtEdge", Integer),
            (3, "RequiredExpLevel", Integer), (4, "RequiredTownHallLevel", Integer), (5, "MaxCount", Integer),
            (12, "BuildResource", Text), (13, "BuildCost", Integer), (14, "CollectionItemSeason", Text),
            (18, "IsRed", Boolean), (19, "NotInShop", Boolean), (20, "LightsOn", Boolean), (21, "DecoPath", Boolean),
            (22, "EnabledByCalendar", Boolean), (23, "BaseGfx", Integer), (24, "RedMul", Integer),
            (25, "GreenMul", Integer), (26, "BlueMul", Integer), (30, "ActiveEffectDelay", Integer),
            (31, "NationalFlag", Boolean), (32, "BPReward", Boolean), (33, "UseObjectBottomLayer", Boolean),
            (34, "IsFadedAndPassableInCombat", Boolean), (35, "IsSelectHighlightDisabled", Boolean), (36, "TriggerInstanceName", Text)
        };

        public static CSVNode Load(byte[] data, string fileName, int classId)
        {
            ReadOnlySpan<byte> bytes = data;
            if (ReadInt(bytes, 0) != 1)
                throw new InvalidDataException($"Unsupported index version in {fileName}");

            int count = ReadInt(bytes, 20);
            int keys = ReadInt(bytes, 24);
            if (count < 0 || count > keys || keys > (bytes.Length - 36) / 17)
                throw new InvalidDataException($"Invalid index counts in {fileName}");

            // One extra byte per 128-bit key, including dependencies.
            int position = 28 + keys * 17;
            if (ReadInt(bytes, position) != 1)
                throw new InvalidDataException($"Expected one data type in {fileName}");
            position += 4;
            string name = ReadString(bytes, ref position);
            var fields = name switch
            {
                "logic-effect-data" when classId == 9 => Effects,
                "logic-particle-emitter-data" when classId == 10 => Emitters,
                "logic-deco-data" when classId == 18 => Decorations,
                "logic-capital-deco-data" when classId == 64 => Decorations,
                _ => throw new InvalidDataException($"Unexpected type {name} in {fileName}")
            };
            if (ReadInt(bytes, position) != count)
                throw new InvalidDataException($"Invalid row count in {fileName}");

            CSVNode node = new CSVNode(fileName, count);
            CSVTable table = node.GetTable();
            void Column(string column, int type)
            {
                table.AddColumn(column);
                table.AddColumnType(type);
            }

            Column("Name", Text);
            Column("TID", Text);
            Column("InfoTID", Text);
            Column("GlobalID", Integer);
            if (fields == Decorations)
            {
                Column("VillageType", Integer);
                Column("Stage", Integer);
            }
            foreach (var field in fields)
                Column(field.Name, field.Type);

            position += 4;
            for (int i = 0; i < keys; i++)
            {
                int key = 28 + 16 * i;
                int id = ReadInt(bytes, key);
                if (id / 1000000 != classId || ReadInt(bytes, key + 4) != 0 || BinaryPrimitives.ReadInt64LittleEndian(bytes.Slice(key + 8)) != long.MinValue)
                    continue;

                int length = checked(16 + ReadInt(bytes, position + 12));
                var record = bytes.Slice(position, length);
                position += length;
                int start = 17 + record[16];
                int offset = start + 4;
                var header = record.Slice(0, checked(offset + ReadInt(record, start)));
                table.CreateRow();
                for (int j = 0; j < 3; j++)
                    table.GetCSVColumn(j).AddStringValue(ReadString(header, ref offset));
                table.GetCSVColumn(3).AddIntegerValue(id);

                offset = header.Length;
                int column = 4;
                if (fields == Decorations)
                {
                    var gameObject = ReadBuffer(record, ref offset);
                    table.GetCSVColumn(column++).AddIntegerValue(ReadIntField(gameObject, 0));
                    // The CSV reader subtracts one from levels.
                    table.GetCSVColumn(column++).AddIntegerValue(ReadIntField(gameObject, 1) + 1);
                }

                var buffer = ReadBuffer(record, ref offset);
                foreach (var field in fields)
                {
                    var target = table.GetCSVColumn(column++);
                    int address = Field(buffer, field.Slot);
                    switch (field.Type)
                    {
                        case Integer:
                            int value = address == 0 ? 0 : ReadInt(buffer, address);
                            target.AddIntegerValue(field.Name == "RequiredTownHallLevel" ? value + 1 : value);
                            break;
                        case Boolean:
                            bool flag = address != 0 && buffer[address] != 0;
                            target.AddBooleanValue(field.Name == "NotInShop" ? !flag : flag);
                            break;
                        case Text:
                            int text = address == 0 ? 0 : checked(address + ReadInt(buffer, address));
                            target.AddStringValue(text == 0 ? string.Empty : ReadString(buffer, ref text));
                            break;
                    }
                }
                if (classId == 64)
                    ReadBuffer(record, ref offset);
                if (offset != length)
                    throw new InvalidDataException($"Invalid record size for {id} in {fileName}");
            }
            if (table.GetRowCount() != count || position != bytes.Length)
                throw new InvalidDataException($"Incomplete index in {fileName}");
            return node;
        }

        private static int ReadInt(ReadOnlySpan<byte> data, int offset)
        {
            return BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset));
        }

        private static string ReadString(ReadOnlySpan<byte> data, ref int offset)
        {
            int length = ReadInt(data, offset);
            string value = Encoding.UTF8.GetString(data.Slice(offset + 4, length));
            offset += length + 4;
            return value;
        }

        // High nibble gives the padding before each FlatBuffer.
        private static ReadOnlySpan<byte> ReadBuffer(ReadOnlySpan<byte> record, ref int offset)
        {
            int size = ReadInt(record, offset);
            int start = offset + 4 + (size >>> 28);
            offset = start + (size & 0x0fffffff);
            return record.Slice(start, offset - start);
        }

        private static int Field(ReadOnlySpan<byte> buffer, int slot)
        {
            int root = ReadInt(buffer, 0);
            int directory = checked(root - ReadInt(buffer, root));
            int entry = 4 + 2 * slot;
            if (entry >= BinaryPrimitives.ReadUInt16LittleEndian(buffer.Slice(directory)))
                return 0;
            int offset = BinaryPrimitives.ReadUInt16LittleEndian(buffer.Slice(directory + entry));
            return offset == 0 ? 0 : root + offset;
        }

        private static int ReadIntField(ReadOnlySpan<byte> buffer, int slot)
        {
            int address = Field(buffer, slot);
            return address == 0 ? 0 : ReadInt(buffer, address);
        }
    }
}
