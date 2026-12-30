using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c1c690 / 0x100c1c6b8.</summary>
	public sealed class AllianceDataForFriendlyWarMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24084;

		private AllianceWarEntry m_allianceWarEntry;

		public AllianceDataForFriendlyWarMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceWarEntry = new AllianceWarEntry();
			m_allianceWarEntry.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();

			m_allianceWarEntry.Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarEntry = null;
		}

		public AllianceWarEntry RemoveAllianceWarEntry()
		{
			AllianceWarEntry value = m_allianceWarEntry;
			m_allianceWarEntry = null;
			return value;
		}

		public void SetAllianceWarEntry(AllianceWarEntry value) => m_allianceWarEntry = value;
	}
}