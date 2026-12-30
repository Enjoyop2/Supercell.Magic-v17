using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100ce0968.</summary>
	public sealed class WarLeagueWarEntryUpdatedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29025;

		private WarLeagueWarEntry m_warLeagueWarEntry;

		public WarLeagueWarEntryUpdatedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_warLeagueWarEntry = new WarLeagueWarEntry();
			m_warLeagueWarEntry.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_warLeagueWarEntry.Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 45;

		public override void Destruct()
		{
			base.Destruct();
			m_warLeagueWarEntry = null;
		}

		public WarLeagueWarEntry GetWarLeagueWarEntry() => m_warLeagueWarEntry;

		public void SetWarLeagueWarEntry(WarLeagueWarEntry value) => m_warLeagueWarEntry = value;

		public WarLeagueWarEntry RemoveWarLeagueWarEntry()
		{
			WarLeagueWarEntry value = m_warLeagueWarEntry;
			m_warLeagueWarEntry = null;
			return value;
		}
	}
}