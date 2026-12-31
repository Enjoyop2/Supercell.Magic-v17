namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceFullEntry
    {
        private AllianceHeaderEntry m_allianceHeaderEntry;
        private string m_allianceDescription;
        private LogicArrayList<AllianceMemberEntry> m_allianceMembers;
        private LogicArrayList<LeftAllianceMemberEntry> m_leftAllianceMembers;
        private AllianceWarHeaderList m_allianceWarHeaderList;
        private bool m_value88;
        private int m_openArrangedWarRequests;
        private int m_totalWarCount;
        private int m_value92;
        private AllianceCapitalInfo m_allianceCapitalInfo;
        private bool m_familyFriendlyChangeAllowed;
        private AllianceNotice m_allianceNotice;

        public AllianceFullEntry()
        {
            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
        }

        public void Decode(ByteStream stream)
        {
            this.m_allianceHeaderEntry = new AllianceHeaderEntry();
            this.m_allianceHeaderEntry.Decode(stream);

            this.m_allianceDescription = stream.ReadString(900000);

            int memberCount = stream.ReadInt();
            this.m_allianceMembers = null;

            if (memberCount > -1)
            {
                if (memberCount > 50)
                {
                    Debugger.Error("Too many members in the alliance");
                }

                this.m_allianceMembers = new LogicArrayList<AllianceMemberEntry>(memberCount);

                for (int i = 0; i < memberCount; i++)
                {
                    AllianceMemberEntry allianceMemberEntry = new AllianceMemberEntry();
                    allianceMemberEntry.Decode(stream);
                    this.m_allianceMembers.Add(allianceMemberEntry);
                }
            }

            int count = stream.ReadInt();
            this.m_leftAllianceMembers = null;

            if (count > -1)
            {
                this.m_leftAllianceMembers = new LogicArrayList<LeftAllianceMemberEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    LeftAllianceMemberEntry leftAllianceMemberEntry = new LeftAllianceMemberEntry();
                    leftAllianceMemberEntry.Decode(stream);
                    this.m_leftAllianceMembers.Add(leftAllianceMemberEntry);
                }
            }

            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
            this.m_allianceWarHeaderList.Decode(stream);

            this.m_value88 = stream.ReadBoolean();
            this.m_openArrangedWarRequests = stream.ReadInt();
            this.m_totalWarCount = stream.ReadInt();
            this.m_value92 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_allianceCapitalInfo = new AllianceCapitalInfo();
                this.m_allianceCapitalInfo.Decode(stream);
            }

            this.m_familyFriendlyChangeAllowed = stream.ReadBoolean();

            if (stream.ReadBoolean())
            {
                this.m_allianceNotice = new AllianceNotice();
                this.m_allianceNotice.Decode(stream);
            }
        }

        public void Encode(ByteStream stream)
        {
            this.m_allianceHeaderEntry.Encode(stream);
            stream.WriteString(this.m_allianceDescription);

            if (this.m_allianceMembers != null)
            {
                stream.WriteInt(this.m_allianceMembers.Size());

                for (int i = 0; i < this.m_allianceMembers.Size(); i++)
                {
                    this.m_allianceMembers[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteInt(-1);
            }

            if (this.m_leftAllianceMembers != null)
            {
                stream.WriteInt(this.m_leftAllianceMembers.Size());

                for (int i = 0; i < this.m_leftAllianceMembers.Size(); i++)
                {
                    this.m_leftAllianceMembers[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteInt(-1);
            }

            this.m_allianceWarHeaderList.Encode(stream);
            stream.WriteBoolean(this.m_value88);
            stream.WriteInt(this.m_openArrangedWarRequests);
            stream.WriteInt(this.m_totalWarCount);
            stream.WriteInt(this.m_value92);

            if (this.m_allianceHeaderEntry.GetDistrictsEnabled() && this.m_allianceCapitalInfo != null)
            {
                stream.WriteBoolean(true);
                this.m_allianceCapitalInfo.Encode(stream);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            stream.WriteBoolean(this.m_familyFriendlyChangeAllowed);

            if (this.m_allianceNotice != null)
            {
                stream.WriteBoolean(true);
                this.m_allianceNotice.Encode(stream);
            }
            else
            {
                stream.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_allianceHeaderEntry = null;
            this.m_allianceDescription = null;
            this.m_allianceMembers = null;
            this.m_leftAllianceMembers = null;
            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
            this.m_value88 = false;
            this.m_openArrangedWarRequests = 0;
            this.m_totalWarCount = 0;
            this.m_value92 = 0;
            this.m_allianceCapitalInfo = null;
            this.m_familyFriendlyChangeAllowed = false;
            this.m_allianceNotice = null;
        }

        public AllianceHeaderEntry GetAllianceHeaderEntry()
        {
            return this.m_allianceHeaderEntry;
        }

        public void SetAllianceHeaderEntry(AllianceHeaderEntry value)
        {
            this.m_allianceHeaderEntry = value;
        }

        public string GetAllianceDescription()
        {
            return this.m_allianceDescription;
        }

        public void SetAllianceDescription(string value)
        {
            this.m_allianceDescription = value;
        }

        public LogicArrayList<AllianceMemberEntry> GetAllianceMembers()
        {
            return this.m_allianceMembers;
        }

        public void SetAllianceMembers(LogicArrayList<AllianceMemberEntry> value)
        {
            this.m_allianceMembers = value;
        }

        public LogicArrayList<LeftAllianceMemberEntry> GetLeftAllianceMembers()
        {
            return this.m_leftAllianceMembers;
        }

        public void SetLeftAllianceMembers(LogicArrayList<LeftAllianceMemberEntry> value)
        {
            this.m_leftAllianceMembers = value;
        }

        public AllianceWarHeaderList GetAllianceWarHeaderList()
        {
            return this.m_allianceWarHeaderList;
        }

        public int GetOpenArrangedWarRequests()
        {
            return this.m_openArrangedWarRequests;
        }

        public void SetOpenArrangedWarRequests(int value)
        {
            this.m_openArrangedWarRequests = value;
        }

        public int GetTotalWarCount()
        {
            return this.m_totalWarCount;
        }

        public void SetTotalWarCount(int value)
        {
            this.m_totalWarCount = value;
        }

        public AllianceCapitalInfo GetAllianceCapitalInfo()
        {
            return this.m_allianceCapitalInfo;
        }

        public void SetAllianceCapitalInfo(AllianceCapitalInfo value)
        {
            this.m_allianceCapitalInfo = value;
        }

        public bool GetFamilyFriendlyChangeAllowed()
        {
            return this.m_familyFriendlyChangeAllowed;
        }

        public void SetFamilyFriendlyChangeAllowed(bool value)
        {
            this.m_familyFriendlyChangeAllowed = value;
        }

        public AllianceNotice GetAllianceNotice()
        {
            return this.m_allianceNotice;
        }

        public void SetAllianceNotice(AllianceNotice value)
        {
            this.m_allianceNotice = value;
        }

        public AllianceMemberEntry GetAllianceMemberByAvatarId(LogicLong avatarId)
        {
            if (this.m_allianceMembers != null)
            {
                for (int i = 0; i < this.m_allianceMembers.Size(); i++)
                {
                    if (LogicLong.Equals(this.m_allianceMembers[i].GetAvatarId(), avatarId))
                    {
                        return this.m_allianceMembers[i];
                    }
                }
            }

            return null;
        }

        public AllianceFullEntry Clone()
        {
            ByteStream stream = new ByteStream(256);
            this.Encode(stream);
            stream.ResetOffset();

            AllianceFullEntry clone = new AllianceFullEntry();
            clone.Decode(stream);

            // Omitted from the stream.
            for (int i = 0; this.m_allianceMembers != null && i < this.m_allianceMembers.Size(); i++)
            {
                clone.m_allianceMembers[i].SetLastSeen(this.m_allianceMembers[i].GetLastSeen());
            }

            return clone;
        }
    }
}
