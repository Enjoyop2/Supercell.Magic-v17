using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarEntry
	{
		private bool
			b_allianceExpAvailable,
			b_value1;

		private int
			i_allianceAttackWinExpMultiplier,
			i_allianceExpBonusStarsSmall,
			i_allianceExpBonusStarsLarge,
			i_allianceExpBonusWarWin,
			i_allianceExpBonusPercentSmall,
			i_allianceExpBonusPercentLarge,
			i_value28,
			i_value32,
			i_value36,
			i_value40,
			i_value44,
			i_value48;

		private AllianceWarHeaderEntry m_allianceWarHeaderEntry;
		private LogicArrayList<AllianceWarMemberEntry> m_allianceWarMemberList;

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

			b_allianceExpAvailable = stream.ReadBoolean();
			b_value1 = stream.ReadBoolean();
			i_allianceAttackWinExpMultiplier = stream.ReadVInt();
			i_allianceExpBonusStarsSmall = stream.ReadVInt();
			i_allianceExpBonusStarsLarge = stream.ReadVInt();
			i_allianceExpBonusWarWin = stream.ReadVInt();
			i_allianceExpBonusPercentSmall = stream.ReadVInt();
			i_allianceExpBonusPercentLarge = stream.ReadVInt();
			i_value28 = stream.ReadVInt();
			i_value32 = stream.ReadVInt();
			i_value36 = stream.ReadVInt();
			i_value40 = stream.ReadVInt();
			i_value44 = stream.ReadVInt();
			i_value48 = stream.ReadVInt();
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

			stream.WriteBoolean(b_allianceExpAvailable);
			stream.WriteBoolean(b_value1);
			stream.WriteVInt(i_allianceAttackWinExpMultiplier);
			stream.WriteVInt(i_allianceExpBonusStarsSmall);
			stream.WriteVInt(i_allianceExpBonusStarsLarge);
			stream.WriteVInt(i_allianceExpBonusWarWin);
			stream.WriteVInt(i_allianceExpBonusPercentSmall);
			stream.WriteVInt(i_allianceExpBonusPercentLarge);
			stream.WriteVInt(i_value28);
			stream.WriteVInt(i_value32);
			stream.WriteVInt(i_value36);
			stream.WriteVInt(i_value40);
			stream.WriteVInt(i_value44);
			stream.WriteVInt(i_value48);
		}

		public void Destruct()
		{
			m_allianceWarHeaderEntry = null;
			m_allianceWarMemberList = null;
			b_allianceExpAvailable = false;
			b_value1 = false;
			i_allianceAttackWinExpMultiplier = 0;
			i_allianceExpBonusStarsSmall = 0;
			i_allianceExpBonusStarsLarge = 0;
			i_allianceExpBonusWarWin = 0;
			i_allianceExpBonusPercentSmall = 0;
			i_allianceExpBonusPercentLarge = 0;
			i_value28 = 0;
			i_value32 = 0;
			i_value36 = 0;
			i_value40 = 0;
			i_value44 = 0;
			i_value48 = 0;
		}

		public AllianceWarHeaderEntry GetAllianceWarHeaderEntry() =>
			m_allianceWarHeaderEntry;

		public void SetAllianceWarHeaderEntry(AllianceWarHeaderEntry value)
		{
			m_allianceWarHeaderEntry = value;
		}

		public LogicArrayList<AllianceWarMemberEntry> GetAllianceWarMemberList() =>
			m_allianceWarMemberList;

		public void SetAllianceWarMemberList(LogicArrayList<AllianceWarMemberEntry> value)
		{
			m_allianceWarMemberList = value;
		}

		public bool GetAllianceExpAvailable() =>
			b_allianceExpAvailable;

		public void SetAllianceExpAvailable(bool value)
		{
			b_allianceExpAvailable = value;
		}

		public void SetValue1(bool value) => b_value1 = value;

		public int GetAllianceAttackWinExpMultiplier() =>
			i_allianceAttackWinExpMultiplier;

		public void SetAllianceAttackWinExpMultiplier(int value)
		{
			i_allianceAttackWinExpMultiplier = value;
		}

		public int GetAllianceExpBonusStarsSmall() =>
			i_allianceExpBonusStarsSmall;

		public void SetAllianceExpBonusStarsSmall(int value)
		{
			i_allianceExpBonusStarsSmall = value;
		}

		public int GetAllianceExpBonusStarsLarge() =>
			i_allianceExpBonusStarsLarge;

		public void SetAllianceExpBonusStarsLarge(int value)
		{
			i_allianceExpBonusStarsLarge = value;
		}

		public int GetAllianceExpBonusWarWin() =>
			i_allianceExpBonusWarWin;

		public void SetAllianceExpBonusWarWin(int value)
		{
			i_allianceExpBonusWarWin = value;
		}

		public int GetAllianceExpBonusPercentSmall() =>
			i_allianceExpBonusPercentSmall;

		public void SetAllianceExpBonusPercentSmall(int value)
		{
			i_allianceExpBonusPercentSmall = value;
		}

		public int GetAllianceExpBonusPercentLarge() =>
			i_allianceExpBonusPercentLarge;

		public void SetAllianceExpBonusPercentLarge(int value)
		{
			i_allianceExpBonusPercentLarge = value;
		}

		public void SetValue28(int value) => i_value28 = value;

		public void SetValue32(int value) => i_value32 = value;

		public void SetValue36(int value) => i_value36 = value;

		public void SetValue40(int value) => i_value40 = value;

		public void SetValue44(int value) => i_value44 = value;

		public void SetValue48(int value) => i_value48 = value;

		public LogicLong GetAllianceId() =>
			m_allianceWarHeaderEntry.GetAllianceId();

		public string GetAllianceName() =>
			m_allianceWarHeaderEntry.GetAllianceName();

		public int GetAllianceBadgeData() =>
			m_allianceWarHeaderEntry.GetAllianceBadgeInfo();

		public int GetAllianceExpLevel() =>
			m_allianceWarHeaderEntry.GetAllianceExpLevel();

		public int GetSelectedMemberCount() =>
			AllianceWarMemberEntry.GetSelectedMemberCount(m_allianceWarMemberList);
	}
}