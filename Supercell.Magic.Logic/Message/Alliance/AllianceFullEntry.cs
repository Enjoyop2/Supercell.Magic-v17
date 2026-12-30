using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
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
			m_allianceWarHeaderList = new AllianceWarHeaderList();
		}

		public void Decode(ByteStream stream)
		{
			m_allianceHeaderEntry = new AllianceHeaderEntry();
			m_allianceHeaderEntry.Decode(stream);

			m_allianceDescription = stream.ReadString(900000);

			int memberCount = stream.ReadInt();

			if (memberCount > -1)
			{
				if (memberCount > 50)
				{
					Debugger.Error("Too many members in the alliance");
				}

				m_allianceMembers = new LogicArrayList<AllianceMemberEntry>(memberCount);

				for (int i = 0; i < memberCount; i++)
				{
					AllianceMemberEntry allianceMemberEntry = new AllianceMemberEntry();
					allianceMemberEntry.Decode(stream);
					m_allianceMembers.Add(allianceMemberEntry);
				}
			}

			int count = stream.ReadInt();

			if (count > -1)
			{
				m_leftAllianceMembers = new LogicArrayList<LeftAllianceMemberEntry>(count);

				for (int i = 0; i < count; i++)
				{
					LeftAllianceMemberEntry leftAllianceMemberEntry = new LeftAllianceMemberEntry();
					leftAllianceMemberEntry.Decode(stream);
					m_leftAllianceMembers.Add(leftAllianceMemberEntry);
				}
			}

			m_allianceWarHeaderList = new AllianceWarHeaderList();
			m_allianceWarHeaderList.Decode(stream);

			m_value88 = stream.ReadBoolean();
			m_openArrangedWarRequests = stream.ReadInt();
			m_totalWarCount = stream.ReadInt();
			m_value92 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceCapitalInfo = new AllianceCapitalInfo();
				m_allianceCapitalInfo.Decode(stream);
			}

			m_familyFriendlyChangeAllowed = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_allianceNotice = new AllianceNotice();
				m_allianceNotice.Decode(stream);
			}
		}

		public void Encode(ByteStream stream)
		{
			m_allianceHeaderEntry.Encode(stream);
			stream.WriteString(m_allianceDescription);

			if (m_allianceMembers != null)
			{
				stream.WriteInt(m_allianceMembers.Size());

				for (int i = 0; i < m_allianceMembers.Size(); i++)
				{
					m_allianceMembers[i].Encode(stream);
				}
			}
			else
			{
				stream.WriteInt(-1);
			}

			if (m_leftAllianceMembers != null)
			{
				stream.WriteInt(m_leftAllianceMembers.Size());

				for (int i = 0; i < m_leftAllianceMembers.Size(); i++)
				{
					m_leftAllianceMembers[i].Encode(stream);
				}
			}
			else
			{
				stream.WriteInt(-1);
			}

			m_allianceWarHeaderList.Encode(stream);
			stream.WriteBoolean(m_value88);
			stream.WriteInt(m_openArrangedWarRequests);
			stream.WriteInt(m_totalWarCount);
			stream.WriteInt(m_value92);

			if (m_allianceHeaderEntry.GetDistrictsEnabled() && m_allianceCapitalInfo != null)
			{
				stream.WriteBoolean(true);
				m_allianceCapitalInfo.Encode(stream);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteBoolean(m_familyFriendlyChangeAllowed);

			if (m_allianceNotice != null)
			{
				stream.WriteBoolean(true);
				m_allianceNotice.Encode(stream);
			}
			else
			{
				stream.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			m_allianceHeaderEntry = null;
			m_allianceDescription = null;
			m_allianceMembers = null;
			m_leftAllianceMembers = null;
			m_allianceWarHeaderList = new AllianceWarHeaderList();
			m_value88 = false;
			m_openArrangedWarRequests = 0;
			m_totalWarCount = 0;
			m_value92 = 0;
			m_allianceCapitalInfo = null;
			m_familyFriendlyChangeAllowed = false;
			m_allianceNotice = null;
		}

		public AllianceHeaderEntry GetAllianceHeaderEntry()
		{
			return m_allianceHeaderEntry;
		}

		public void SetAllianceHeaderEntry(AllianceHeaderEntry value)
		{
			m_allianceHeaderEntry = value;
		}

		public string GetAllianceDescription()
		{
			return m_allianceDescription;
		}

		public void SetAllianceDescription(string value)
		{
			m_allianceDescription = value;
		}

		public LogicArrayList<AllianceMemberEntry> GetAllianceMembers()
		{
			return m_allianceMembers;
		}

		public void SetAllianceMembers(LogicArrayList<AllianceMemberEntry> value)
		{
			m_allianceMembers = value;
		}

		public LogicArrayList<LeftAllianceMemberEntry> GetLeftAllianceMembers()
		{
			return m_leftAllianceMembers;
		}

		public void SetLeftAllianceMembers(LogicArrayList<LeftAllianceMemberEntry> value)
		{
			m_leftAllianceMembers = value;
		}

		public AllianceWarHeaderList GetAllianceWarHeaderList()
		{
			return m_allianceWarHeaderList;
		}

		public int GetOpenArrangedWarRequests()
		{
			return m_openArrangedWarRequests;
		}

		public void SetOpenArrangedWarRequests(int value)
		{
			m_openArrangedWarRequests = value;
		}

		public int GetTotalWarCount()
		{
			return m_totalWarCount;
		}

		public void SetTotalWarCount(int value)
		{
			m_totalWarCount = value;
		}

		public AllianceCapitalInfo GetAllianceCapitalInfo()
		{
			return m_allianceCapitalInfo;
		}

		public void SetAllianceCapitalInfo(AllianceCapitalInfo value)
		{
			m_allianceCapitalInfo = value;
		}

		public bool GetFamilyFriendlyChangeAllowed()
		{
			return m_familyFriendlyChangeAllowed;
		}

		public void SetFamilyFriendlyChangeAllowed(bool value)
		{
			m_familyFriendlyChangeAllowed = value;
		}

		public AllianceNotice GetAllianceNotice()
		{
			return m_allianceNotice;
		}

		public void SetAllianceNotice(AllianceNotice value)
		{
			m_allianceNotice = value;
		}

		public AllianceMemberEntry GetAllianceMemberByAvatarId(LogicLong avatarId)
		{
			if (m_allianceMembers != null)
			{
				for (int i = 0; i < m_allianceMembers.Size(); i++)
				{
					if (LogicLong.Equals(m_allianceMembers[i].GetAvatarId(), avatarId))
					{
						return m_allianceMembers[i];
					}
				}
			}

			return null;
		}

		public AllianceFullEntry Clone()
		{
			ByteStream stream = new ByteStream(256);
			Encode(stream);
			stream.ResetOffset();

			AllianceFullEntry clone = new AllianceFullEntry();
			clone.Decode(stream);

			// Not on the wire.
			for (int i = 0; m_allianceMembers != null && i < m_allianceMembers.Size(); i++)
			{
				clone.m_allianceMembers[i].SetLastSeen(m_allianceMembers[i].GetLastSeen());
			}

			return clone;
		}
	}
}