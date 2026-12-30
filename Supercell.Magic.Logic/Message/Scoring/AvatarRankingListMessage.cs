using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26679;

		private LogicArrayList<AvatarRankingEntry> m_avatarRankingList;
		private LogicArrayList<AvatarTournamentResultEntry> m_previousSeasonTopPlayers;
		private int m_tournamentEndTimeSeconds;
		private int m_seasonYear;
		private int m_seasonMonth;
		private int m_prevSeasonYear;
		private int m_prevSeasonMonth;

		public AvatarRankingListMessage() : this(0)
		{
			// AvatarRankingListMessage.
		}

		public AvatarRankingListMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarRankingListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_avatarRankingList = new LogicArrayList<AvatarRankingEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AvatarRankingEntry avatarRankingEntry = new AvatarRankingEntry();
					avatarRankingEntry.Decode(m_stream);
					m_avatarRankingList.Add(avatarRankingEntry);
				}
			}

			int count2 = m_stream.ReadInt();

			if (count2 > -1)
			{
				m_previousSeasonTopPlayers = new LogicArrayList<AvatarTournamentResultEntry>(count2);

				for (int i = 0; i < count2; i++)
				{
					AvatarTournamentResultEntry avatarTournamentResultEntry = new AvatarTournamentResultEntry();
					avatarTournamentResultEntry.Decode(m_stream);
					m_previousSeasonTopPlayers.Add(avatarTournamentResultEntry);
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

			if (m_avatarRankingList != null)
			{
				m_stream.WriteInt(m_avatarRankingList.Size());

				for (int i = 0; i < m_avatarRankingList.Size(); i++)
				{
					m_avatarRankingList[i].Encode(m_stream);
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
			return AvatarRankingListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarRankingList = null;
			m_previousSeasonTopPlayers = null;
			m_tournamentEndTimeSeconds = 0;
			m_seasonYear = 0;
			m_seasonMonth = 0;
			m_prevSeasonYear = 0;
			m_prevSeasonMonth = 0;
		}

		public LogicArrayList<AvatarRankingEntry> RemoveAvatarRankingList()
		{
			LogicArrayList<AvatarRankingEntry> tmp = m_avatarRankingList;
			m_avatarRankingList = null;
			return tmp;
		}

		public void SetAvatarRankingList(LogicArrayList<AvatarRankingEntry> value)
		{
			m_avatarRankingList = value;
		}

		public LogicArrayList<AvatarTournamentResultEntry> RemovePreviousSeasonTopPlayers()
		{
			LogicArrayList<AvatarTournamentResultEntry> tmp = m_previousSeasonTopPlayers;
			m_previousSeasonTopPlayers = null;
			return tmp;
		}

		public void SetPreviousSeasonTopPlayers(LogicArrayList<AvatarTournamentResultEntry> value)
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