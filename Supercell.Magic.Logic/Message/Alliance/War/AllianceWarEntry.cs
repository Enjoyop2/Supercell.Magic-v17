using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarEntry
	{
		private AllianceWarHeaderEntry m_allianceWarHeaderEntry;
		private LogicArrayList<AllianceWarMemberEntry> m_allianceWarMemberList;
		private bool m_allianceExpAvailable;
		private bool m_value1;
		private int m_allianceAttackWinExpMultiplier;
		private int m_allianceExpBonusStarsSmall;
		private int m_allianceExpBonusStarsLarge;
		private int m_allianceExpBonusWarWin;
		private int m_allianceExpBonusPercentSmall;
		private int m_allianceExpBonusPercentLarge;
		private int m_value28;
		private int m_value32;
		private int m_value36;
		private int m_value40;
		private int m_value44;
		private int m_value48;

		public void Decode(ByteStream stream)
		{
			m_allianceWarHeaderEntry = new AllianceWarHeaderEntry();
			m_allianceWarHeaderEntry.Decode(stream);

			int count = stream.ReadVInt();

			if (count >= 1000)
			{
				Debugger.Error("Too many alliance war member entries in AllianceWarEntry");
			}

			m_allianceWarMemberList = null;

			if (count > -1)
			{
				m_allianceWarMemberList = new LogicArrayList<AllianceWarMemberEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceWarMemberEntry allianceWarMemberEntry = new AllianceWarMemberEntry();
					allianceWarMemberEntry.Decode(stream);
					m_allianceWarMemberList.Add(allianceWarMemberEntry);
				}
			}

			m_allianceExpAvailable = stream.ReadBoolean();
			m_value1 = stream.ReadBoolean();
			m_allianceAttackWinExpMultiplier = stream.ReadVInt();
			m_allianceExpBonusStarsSmall = stream.ReadVInt();
			m_allianceExpBonusStarsLarge = stream.ReadVInt();
			m_allianceExpBonusWarWin = stream.ReadVInt();
			m_allianceExpBonusPercentSmall = stream.ReadVInt();
			m_allianceExpBonusPercentLarge = stream.ReadVInt();
			m_value28 = stream.ReadVInt();
			m_value32 = stream.ReadVInt();
			m_value36 = stream.ReadVInt();
			m_value40 = stream.ReadVInt();
			m_value44 = stream.ReadVInt();
			m_value48 = stream.ReadVInt();
		}

		public void Encode(ByteStream stream)
		{
			m_allianceWarHeaderEntry.Encode(stream);

			if (m_allianceWarMemberList != null)
			{
				stream.WriteVInt(m_allianceWarMemberList.Size());

				for (int i = 0; i < m_allianceWarMemberList.Size(); i++)
				{
					m_allianceWarMemberList[i].Encode(stream);
				}
			}
			else
			{
				stream.WriteVInt(-1);
			}

			stream.WriteBoolean(m_allianceExpAvailable);
			stream.WriteBoolean(m_value1);
			stream.WriteVInt(m_allianceAttackWinExpMultiplier);
			stream.WriteVInt(m_allianceExpBonusStarsSmall);
			stream.WriteVInt(m_allianceExpBonusStarsLarge);
			stream.WriteVInt(m_allianceExpBonusWarWin);
			stream.WriteVInt(m_allianceExpBonusPercentSmall);
			stream.WriteVInt(m_allianceExpBonusPercentLarge);
			stream.WriteVInt(m_value28);
			stream.WriteVInt(m_value32);
			stream.WriteVInt(m_value36);
			stream.WriteVInt(m_value40);
			stream.WriteVInt(m_value44);
			stream.WriteVInt(m_value48);
		}

		public void Destruct()
		{
			m_allianceWarHeaderEntry = null;
			m_allianceWarMemberList = null;
			m_allianceExpAvailable = false;
			m_value1 = false;
			m_allianceAttackWinExpMultiplier = 0;
			m_allianceExpBonusStarsSmall = 0;
			m_allianceExpBonusStarsLarge = 0;
			m_allianceExpBonusWarWin = 0;
			m_allianceExpBonusPercentSmall = 0;
			m_allianceExpBonusPercentLarge = 0;
			m_value28 = 0;
			m_value32 = 0;
			m_value36 = 0;
			m_value40 = 0;
			m_value44 = 0;
			m_value48 = 0;
		}

		public AllianceWarHeaderEntry GetAllianceWarHeaderEntry()
		{
			return m_allianceWarHeaderEntry;
		}

		public void SetAllianceWarHeaderEntry(AllianceWarHeaderEntry value)
		{
			m_allianceWarHeaderEntry = value;
		}

		public LogicArrayList<AllianceWarMemberEntry> GetAllianceWarMemberList()
		{
			return m_allianceWarMemberList;
		}

		public void SetAllianceWarMemberList(LogicArrayList<AllianceWarMemberEntry> value)
		{
			m_allianceWarMemberList = value;
		}

		public bool GetAllianceExpAvailable()
		{
			return m_allianceExpAvailable;
		}

		public void SetAllianceExpAvailable(bool value)
		{
			m_allianceExpAvailable = value;
		}

		public void SetValue1(bool value) => m_value1 = value;

		public int GetAllianceAttackWinExpMultiplier()
		{
			return m_allianceAttackWinExpMultiplier;
		}

		public void SetAllianceAttackWinExpMultiplier(int value)
		{
			m_allianceAttackWinExpMultiplier = value;
		}

		public int GetAllianceExpBonusStarsSmall()
		{
			return m_allianceExpBonusStarsSmall;
		}

		public void SetAllianceExpBonusStarsSmall(int value)
		{
			m_allianceExpBonusStarsSmall = value;
		}

		public int GetAllianceExpBonusStarsLarge()
		{
			return m_allianceExpBonusStarsLarge;
		}

		public void SetAllianceExpBonusStarsLarge(int value)
		{
			m_allianceExpBonusStarsLarge = value;
		}

		public int GetAllianceExpBonusWarWin()
		{
			return m_allianceExpBonusWarWin;
		}

		public void SetAllianceExpBonusWarWin(int value)
		{
			m_allianceExpBonusWarWin = value;
		}

		public int GetAllianceExpBonusPercentSmall()
		{
			return m_allianceExpBonusPercentSmall;
		}

		public void SetAllianceExpBonusPercentSmall(int value)
		{
			m_allianceExpBonusPercentSmall = value;
		}

		public int GetAllianceExpBonusPercentLarge()
		{
			return m_allianceExpBonusPercentLarge;
		}

		public void SetAllianceExpBonusPercentLarge(int value)
		{
			m_allianceExpBonusPercentLarge = value;
		}

		public void SetValue28(int value) => m_value28 = value;

		public void SetValue32(int value) => m_value32 = value;

		public void SetValue36(int value) => m_value36 = value;

		public void SetValue40(int value) => m_value40 = value;

		public void SetValue44(int value) => m_value44 = value;

		public void SetValue48(int value) => m_value48 = value;

		public LogicLong GetAllianceId()
		{
			return m_allianceWarHeaderEntry.GetAllianceId();
		}

		public string GetAllianceName()
		{
			return m_allianceWarHeaderEntry.GetAllianceName();
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceWarHeaderEntry.GetAllianceBadgeInfo();
		}

		public int GetAllianceExpLevel()
		{
			return m_allianceWarHeaderEntry.GetAllianceExpLevel();
		}

		public int GetSelectedMemberCount()
		{
			return AllianceWarMemberEntry.GetSelectedMemberCount(m_allianceWarMemberList);
		}
	}
}