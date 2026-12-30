using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>v17.360.13, LastAvatarTournamentResultsMessage::encode at 0x100ddfe74.</summary>
	public sealed class LastAvatarTournamentResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26782;

		private LogicArrayList<AvatarTournamentResultEntry> m_avatarTournamentResults;
		private int i_avatarTournamentMonth;
		private int i_avatarTournamentYear;

		public LastAvatarTournamentResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			int count = m_stream.ReadInt();
			m_avatarTournamentResults = count < 0 ? null : new LogicArrayList<AvatarTournamentResultEntry>(count);
			for (int i = 0; i < count; i++)
			{
				AvatarTournamentResultEntry entry = new AvatarTournamentResultEntry();
				entry.Decode(m_stream);
				m_avatarTournamentResults.Add(entry);
			}

			i_avatarTournamentMonth = m_stream.ReadInt();
			i_avatarTournamentYear = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			int count = m_avatarTournamentResults?.Size() ?? -1;
			m_stream.WriteInt(count);
			for (int i = 0; i < count; i++)
				m_avatarTournamentResults[i].Encode(m_stream);

			m_stream.WriteInt(i_avatarTournamentMonth);
			m_stream.WriteInt(i_avatarTournamentYear);
		}

		public LogicArrayList<AvatarTournamentResultEntry> RemoveAvatarTournamentResults()
		{
			LogicArrayList<AvatarTournamentResultEntry> results = m_avatarTournamentResults;
			m_avatarTournamentResults = null;
			return results;
		}

		public int GetAvatarTournamentYear()
		{
			return i_avatarTournamentYear;
		}

		public int GetAvatarTournamentMonth()
		{
			return i_avatarTournamentMonth;
		}

		public override short GetMessageType()
		{
			return LastAvatarTournamentResultsMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();
			if (m_avatarTournamentResults != null)
			{
				for (int i = 0; i < m_avatarTournamentResults.Size(); i++)
					m_avatarTournamentResults[i].Destruct();
				m_avatarTournamentResults = null;
			}

			i_avatarTournamentMonth = 0;
			i_avatarTournamentYear = 0;
		}
	}
}