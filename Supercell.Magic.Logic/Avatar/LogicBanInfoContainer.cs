namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBanInfoContainer
    {
        private readonly LogicArrayList<LogicBanInformation> m_banInformation = new LogicArrayList<LogicBanInformation>();

        public void AddBanType(int id, int banType, long expirationTime)
        {
            LogicBanInformation entry = this.GetEntry(id);

            if (entry == null)
            {
                var ban = new LogicBanInformation();
                ban.SetId(id);
                entry = ban;
                this.m_banInformation.Add(entry);
            }

            entry.SetBanType(banType);
            entry.SetExpirationTime(expirationTime);
        }

        public void RevokeBan(int id)
        {
            LogicBanInformation entry = this.GetEntry(id);

            if (entry != null)
            {
                entry.SetExpirationTime(0);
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
            for (int i = 0; i < this.m_banInformation.Size(); i++)
            {
                if (this.m_banInformation[i].GetId() == id)
                {
                    return this.m_banInformation[i];
                }
            }

            return null;
        }

        private bool IsActive(int banType, long timestamp)
        {
            for (int i = 0; i < this.m_banInformation.Size(); i++)
            {
                if (this.m_banInformation[i].GetBanType() == banType && this.m_banInformation[i].GetExpirationTime() > timestamp)
                {
                    return true;
                }
            }

            return false;
        }

        public void Decode(ByteStream stream)
        {
            this.m_banInformation.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicBanInformation entry = new LogicBanInformation();
                entry.Decode(stream);
                this.m_banInformation.Add(entry);
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_banInformation.Size());
            for (int i = 0; i < this.m_banInformation.Size(); i++)
                this.m_banInformation[i].Encode(encoder);
        }

        internal void Load(LogicJSONObject json)
        {
            LogicJSONArray entriesJson = json.GetJSONArray("m_banInformation");
            this.m_banInformation.Clear();
            for (int i = 0; entriesJson != null && i < entriesJson.Size(); i++)
            {
                LogicBanInformation entry = new LogicBanInformation();
                entry.Load(entriesJson.GetJSONObject(i));
                this.m_banInformation.Add(entry);
            }
        }

        internal void Save(LogicJSONObject json)
        {
            if (this.m_banInformation.Size() == 0)
            {
                return;
            }

            LogicJSONArray entriesJson = new LogicJSONArray(this.m_banInformation.Size());
            for (int i = 0; i < this.m_banInformation.Size(); i++)
            {
                LogicJSONObject entry = new LogicJSONObject();
                this.m_banInformation[i].Save(entry);
                entriesJson.Add(entry);
            }
            json.Put("m_banInformation", entriesJson);
        }

        public LogicArrayList<LogicBanInformation> GetEntries() => this.m_banInformation;
    }
}
