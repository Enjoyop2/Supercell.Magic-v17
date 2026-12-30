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
		private int i_tournamentEndTimeSeconds;
		private int i_seasonYear;
		private int i_seasonMonth;
		private int i_prevSeasonYear;
		private int i_prevSeasonMonth;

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

			i_tournamentEndTimeSeconds = m_stream.ReadInt();
			i_seasonYear = m_stream.ReadInt();
			i_seasonMonth = m_stream.ReadInt();
			i_prevSeasonYear = m_stream.ReadInt();
			i_prevSeasonMonth = m_stream.ReadInt();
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

			m_stream.WriteInt(i_tournamentEndTimeSeconds);
			m_stream.WriteInt(i_seasonYear);
			m_stream.WriteInt(i_seasonMonth);
			m_stream.WriteInt(i_prevSeasonYear);
			m_stream.WriteInt(i_prevSeasonMonth);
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
			i_tournamentEndTimeSeconds = 0;
			i_seasonYear = 0;
			i_seasonMonth = 0;
			i_prevSeasonYear = 0;
			i_prevSeasonMonth = 0;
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
			return i_tournamentEndTimeSeconds;
		}

		public void SetTournamentEndTimeSeconds(int value)
		{
			i_tournamentEndTimeSeconds = value;
		}

		public int GetSeasonYear()
		{
			return i_seasonYear;
		}

		public void SetSeasonYear(int value)
		{
			i_seasonYear = value;
		}

		public int GetSeasonMonth()
		{
			return i_seasonMonth;
		}

		public void SetSeasonMonth(int value)
		{
			i_seasonMonth = value;
		}

		public int GetPrevSeasonYear()
		{
			return i_prevSeasonYear;
		}

		public void SetPrevSeasonYear(int value)
		{
			i_prevSeasonYear = value;
		}

		public int GetPrevSeasonMonth()
		{
			return i_prevSeasonMonth;
		}

		public void SetPrevSeasonMonth(int value)
		{
			i_prevSeasonMonth = value;
		}
	}
}