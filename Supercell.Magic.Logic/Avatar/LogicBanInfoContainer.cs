namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBanInfoContainer
    {
        public LogicArrayList<LogicBanInformation> Entries { get; } = new LogicArrayList<LogicBanInformation>();

        public void AddBanType(int id, int banType, long expirationTime)
        {
            LogicBanInformation entry = this.GetEntry(id);

            if (entry == null)
            {
                entry = new LogicBanInformation { Id = id };
                this.Entries.Add(entry);
            }

            entry.BanType = banType;
            entry.ExpirationTime = expirationTime;
        }

        public void RevokeBan(int id)
        {
            LogicBanInformation entry = this.GetEntry(id);

            if (entry != null)
            {
                entry.ExpirationTime = 0;
            }
        }

        public bool IsChatMuted(long timestamp)
        {
            return this.IsActive(3, timestamp) || this.IsActive(4, timestamp) || this.IsActive(7, timestamp);
        }

        public bool IsAllianceModificationDisabled(long timestamp)
        {
            return this.IsActive(7, timestamp);
        }

        private LogicBanInformation GetEntry(int id)
        {
            for (int i = 0; i < this.Entries.Size(); i++)
            {
                if (this.Entries[i].Id == id)
                {
                    return this.Entries[i];
                }
            }

            return null;
        }

        private bool IsActive(int banType, long timestamp)
        {
            for (int i = 0; i < this.Entries.Size(); i++)
            {
                if (this.Entries[i].BanType == banType && this.Entries[i].ExpirationTime > timestamp)
                {
                    return true;
                }
            }

            return false;
        }

        public void Decode(ByteStream stream)
        {
            this.Entries.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicBanInformation entry = new LogicBanInformation();
                entry.Decode(stream);
                this.Entries.Add(entry);
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.Entries.Size());
            for (int i = 0; i < this.Entries.Size(); i++)
                this.Entries[i].Encode(encoder);
        }

        internal void Load(LogicJSONObject json)
        {
            LogicJSONArray entriesJson = json.GetJSONArray("m_banInformation");
            this.Entries.Clear();
            for (int i = 0; entriesJson != null && i < entriesJson.Size(); i++)
            {
                LogicBanInformation entry = new LogicBanInformation();
                entry.Load(entriesJson.GetJSONObject(i));
                this.Entries.Add(entry);
            }
        }

        internal void Save(LogicJSONObject json)
        {
            if (this.Entries.Size() == 0)
            {
                return;
            }

            LogicJSONArray entriesJson = new LogicJSONArray(this.Entries.Size());
            for (int i = 0; i < this.Entries.Size(); i++)
            {
                LogicJSONObject entry = new LogicJSONObject();
                this.Entries[i].Save(entry);
                entriesJson.Add(entry);
            }
            json.Put("m_banInformation", entriesJson);
        }
    }
}
