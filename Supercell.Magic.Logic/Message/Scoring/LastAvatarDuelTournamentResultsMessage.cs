using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>v17.360.13, LastAvatarDuelTournamentResultsMessage::encode at 0x100ddec74.</summary>
	public sealed class LastAvatarDuelTournamentResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23274;

		private LogicArrayList<AvatarDuelTournamentResultEntry> m_avatarDuelTournamentResults;
		private int i_avatarDuelTournamentMonth;
		private int i_avatarDuelTournamentYear;

		public LastAvatarDuelTournamentResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadInt();
			m_avatarDuelTournamentResults = count < 0 ? null : new LogicArrayList<AvatarDuelTournamentResultEntry>(count);
			for (int i = 0; i < count; i++)
			{
				AvatarDuelTournamentResultEntry entry = new AvatarDuelTournamentResultEntry();
				entry.Decode(m_stream);
				m_avatarDuelTournamentResults.Add(entry);
			}

			i_avatarDuelTournamentMonth = m_stream.ReadInt();
			i_avatarDuelTournamentYear = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_avatarDuelTournamentResults?.Size() ?? -1;
			m_stream.WriteInt(count);
			for (int i = 0; i < count; i++)
				m_avatarDuelTournamentResults[i].Encode(m_stream);

			m_stream.WriteInt(i_avatarDuelTournamentMonth);
			m_stream.WriteInt(i_avatarDuelTournamentYear);
		}

		public LogicArrayList<AvatarDuelTournamentResultEntry> RemoveAvatarDuelTournamentResults()
		{
			LogicArrayList<AvatarDuelTournamentResultEntry> results = m_avatarDuelTournamentResults;
			m_avatarDuelTournamentResults = null;
			return results;
		}

		public int GetAvatarDuelTournamentYear()
		{
			return i_avatarDuelTournamentYear;
		}

		public int GetAvatarDuelTournamentMonth()
		{
			return i_avatarDuelTournamentMonth;
		}

		public override short GetMessageType()
		{
			return LastAvatarDuelTournamentResultsMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();
			if (m_avatarDuelTournamentResults != null)
			{
				for (int i = 0; i < m_avatarDuelTournamentResults.Size(); i++)
					m_avatarDuelTournamentResults[i].Destruct();
				m_avatarDuelTournamentResults = null;
			}

			i_avatarDuelTournamentMonth = 0;
			i_avatarDuelTournamentYear = 0;
		}
	}
}