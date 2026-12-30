using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarDuelRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26489;

		private LogicArrayList<AvatarDuelRankingEntry> m_avatarDuelRankingList;
		private LogicArrayList<AvatarDuelTournamentResultEntry> m_previousSeasonTopPlayers;
		private int m_tournamentEndTimeSeconds;
		private int m_seasonYear;
		private int m_seasonMonth;
		private int m_prevSeasonYear;
		private int m_prevSeasonMonth;

		public AvatarDuelRankingListMessage() : this(0)
		{
			// AvatarDuelRankingListMessage.
		}

		public AvatarDuelRankingListMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarDuelRankingListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_avatarDuelRankingList = new LogicArrayList<AvatarDuelRankingEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AvatarDuelRankingEntry avatarDuelRankingEntry = new AvatarDuelRankingEntry();
					avatarDuelRankingEntry.Decode(m_stream);
					m_avatarDuelRankingList.Add(avatarDuelRankingEntry);
				}
			}

			int count2 = m_stream.ReadInt();

			if (count2 > 4999)
			{
				Debugger.Error("Too many top player entries in rank list");
			}

			if (count2 > -1)
			{
				m_previousSeasonTopPlayers = new LogicArrayList<AvatarDuelTournamentResultEntry>(count2);

				for (int i = 0; i < count2; i++)
				{
					AvatarDuelTournamentResultEntry avatarDuelTournamentResultEntry = new AvatarDuelTournamentResultEntry();
					avatarDuelTournamentResultEntry.Decode(m_stream);
					m_previousSeasonTopPlayers.Add(avatarDuelTournamentResultEntry);
				}
			}

			m_tournamentEndTimeSeconds = m_stream.ReadInt();
			m_seasonYear = m_stream.ReadInt();
			m_seasonMonth = m_stream.ReadInt();
			m_prevSeasonYear = m_stream.ReadInt();
			m_prevSeasonMonth = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			if (m_avatarDuelRankingList != null)
			{
				m_stream.WriteInt(m_avatarDuelRankingList.Size());

				for (int i = 0; i < m_avatarDuelRankingList.Size(); i++)
				{
					m_avatarDuelRankingList[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			if (m_previousSeasonTopPlayers != null)
			{
				m_stream.WriteInt(m_previousSeasonTopPlayers.Size());

				for (int i = 0; i < m_previousSeasonTopPlayers.Size(); i++)
				{
					m_previousSeasonTopPlayers[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			m_stream.WriteInt(m_tournamentEndTimeSeconds);
			m_stream.WriteInt(m_seasonYear);
			m_stream.WriteInt(m_seasonMonth);
			m_stream.WriteInt(m_prevSeasonYear);
			m_stream.WriteInt(m_prevSeasonMonth);
		}

		public override short GetMessageType()
		{
			return AvatarDuelRankingListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarDuelRankingList = null;
			m_previousSeasonTopPlayers = null;
			m_tournamentEndTimeSeconds = 0;
			m_seasonYear = 0;
			m_seasonMonth = 0;
			m_prevSeasonYear = 0;
			m_prevSeasonMonth = 0;
		}

		public LogicArrayList<AvatarDuelRankingEntry> RemoveAvatarDuelRankingList()
		{
			LogicArrayList<AvatarDuelRankingEntry> tmp = m_avatarDuelRankingList;
			m_avatarDuelRankingList = null;
			return tmp;
		}

		public void SetAvatarDuelRankingList(LogicArrayList<AvatarDuelRankingEntry> value)
		{
			m_avatarDuelRankingList = value;
		}

		public LogicArrayList<AvatarDuelTournamentResultEntry> RemovePreviousSeasonTopPlayers()
		{
			LogicArrayList<AvatarDuelTournamentResultEntry> tmp = m_previousSeasonTopPlayers;
			m_previousSeasonTopPlayers = null;
			return tmp;
		}

		public void SetPreviousSeasonTopPlayers(LogicArrayList<AvatarDuelTournamentResultEntry> value)
		{
			m_previousSeasonTopPlayers = value;
		}

		public int GetTournamentEndTimeSeconds()
		{
			return m_tournamentEndTimeSeconds;
		}

		public void SetTournamentEndTimeSeconds(int value)
		{
			m_tournamentEndTimeSeconds = value;
		}

		public int GetSeasonYear()
		{
			return m_seasonYear;
		}

		public void SetSeasonYear(int value)
		{
			m_seasonYear = value;
		}

		public int GetSeasonMonth()
		{
			return m_seasonMonth;
		}

		public void SetSeasonMonth(int value)
		{
			m_seasonMonth = value;
		}

		public int GetPrevSeasonYear()
		{
			return m_prevSeasonYear;
		}

		public void SetPrevSeasonYear(int value)
		{
			m_prevSeasonYear = value;
		}

		public int GetPrevSeasonMonth()
		{
			return m_prevSeasonMonth;
		}

		public void SetPrevSeasonMonth(int value)
		{
			m_prevSeasonMonth = value;
		}
	}
}