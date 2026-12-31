namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    // JSON stores parallel arrays. The stream interleaves pairs.
    internal sealed class LogicPendingHeroProgressionAttack
    {
        private readonly LogicArrayList<(int Id, int Stars)> m_heroes = new();
        private readonly LogicArrayList<(int Id, int Stars)> m_equipment = new();

        internal bool IsEmpty() => this.m_heroes.Size() == 0 && this.m_equipment.Size() == 0;

        internal void SetHeroStars(LogicHeroData data, int stars) => LogicPendingHeroProgressionAttack.SetStars(this.m_heroes, data.GetGlobalID(), stars);

        internal void SetEquipmentStars(LogicCharacterItemData data, int stars) => LogicPendingHeroProgressionAttack.SetStars(this.m_equipment, data.GetGlobalID(), stars);

        internal int GetHeroCount() => this.m_heroes.Size();
        internal int GetHeroId(int index) => this.m_heroes[index].Id;
        internal int GetEquipmentCount() => this.m_equipment.Size();
        internal int GetEquipmentId(int index) => this.m_equipment[index].Id;

        internal int GetHeroStars(LogicData data) => LogicPendingHeroProgressionAttack.GetStars(this.m_heroes, data);

        internal int GetEquipmentStars(LogicData data) => LogicPendingHeroProgressionAttack.GetStars(this.m_equipment, data);

        internal void AddStars(int stars, LogicArrayList<int> heroIds, LogicArrayList<int> equipmentIds)
        {
            for (int i = 0; i < heroIds.Size(); i++)
            {
                LogicPendingHeroProgressionAttack.AddStars(this.m_heroes, heroIds[i], stars);
            }

            for (int i = 0; i < equipmentIds.Size(); i++)
            {
                LogicPendingHeroProgressionAttack.AddStars(this.m_equipment, equipmentIds[i], stars);
            }
        }

        private static int GetIndex(LogicArrayList<(int Id, int Stars)> entries, int id)
        {
            int index = 0;

            while (index < entries.Size() && entries[index].Id != id)
            {
                index += 1;
            }

            return index < entries.Size() ? index : -1;
        }

        private static int GetStars(LogicArrayList<(int Id, int Stars)> entries, LogicData data)
        {
            int index = data != null ? LogicPendingHeroProgressionAttack.GetIndex(entries, data.GetGlobalID()) : -1;
            return index != -1 ? entries[index].Stars : 0;
        }

        private static void AddStars(LogicArrayList<(int Id, int Stars)> entries, int id, int stars)
        {
            int index = LogicPendingHeroProgressionAttack.GetIndex(entries, id);
            LogicPendingHeroProgressionAttack.SetStars(entries, id, (index != -1 ? entries[index].Stars : 0) + stars);
        }

        private static void SetStars(LogicArrayList<(int Id, int Stars)> entries, int id, int stars)
        {
            int index = LogicPendingHeroProgressionAttack.GetIndex(entries, id);

            if (index != -1)
            {
                if (stars < 1)
                {
                    entries.Remove(index);
                }
                else
                {
                    entries[index] = (id, stars);
                }
            }
            else if (stars >= 1)
            {
                entries.Add((id, stars));
            }
        }

        internal void Encode(ChecksumEncoder encoder)
        {
            foreach (var entries in new[] { this.m_heroes, this.m_equipment })
            {
                encoder.WriteVInt(entries.Size());
                for (int i = 0; i < entries.Size(); i++)
                {
                    encoder.WriteVInt(entries[i].Id);
                    encoder.WriteVInt(entries[i].Stars);
                }
            }
        }

        internal void Decode(ByteStream stream)
        {
            foreach (var entries in new[] { this.m_heroes, this.m_equipment })
            {
                entries.Clear();
                for (int count = stream.ReadVInt(); count > 0; count--)
                    entries.Add((stream.ReadVInt(), stream.ReadVInt()));
            }
        }

        internal LogicJSONObject CreateJson()
        {
            LogicJSONObject json = new LogicJSONObject();
            foreach (var (key, entries) in new[] { ("hero", this.m_heroes), ("equipment", this.m_equipment) })
            {
                LogicJSONArray ids = new LogicJSONArray(entries.Size());
                LogicJSONArray stars = new LogicJSONArray(entries.Size());
                for (int i = 0; i < entries.Size(); i++)
                {
                    ids.Add(new LogicJSONNumber(entries[i].Id));
                    stars.Add(new LogicJSONNumber(entries[i].Stars));
                }

                json.Put(key + "_ids", ids);
                json.Put(key + "_stars", stars);
            }
            return json;
        }

        internal void ParseJson(LogicJSONObject json)
        {
            foreach (var (key, entries) in new[] { ("hero", this.m_heroes), ("equipment", this.m_equipment) })
            {
                entries.Clear();
                LogicJSONArray ids = json.GetJSONArray(key + "_ids");
                LogicJSONArray stars = json.GetJSONArray(key + "_stars");
                if (ids == null || stars == null)
                    continue;

                for (int i = 0; i < ids.Size() && i < stars.Size(); i++)
                    entries.Add((ids.GetJSONNumber(i).GetIntValue(), stars.GetJSONNumber(i).GetIntValue()));
            }
        }
    }
}
