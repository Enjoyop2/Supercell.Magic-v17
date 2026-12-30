using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cc33f8 / 0x100cc3434.</summary>
	public sealed class AllianceWarAttackEventMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25364;

		private int i_value152;

		private AllianceWarMemberEntry m_allianceWarMemberEntry;

		public AllianceWarAttackEventMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceWarMemberEntry = new AllianceWarMemberEntry();
			m_allianceWarMemberEntry.Decode(m_stream);
			i_value152 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_allianceWarMemberEntry.Encode(m_stream);
			m_stream.WriteInt(i_value152);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarMemberEntry = null;
			i_value152 = 0;
		}

		public LogicLong GetWarId() => m_allianceWarMemberEntry?.GetWarId();

		public AllianceWarMemberEntry RemoveAllianceWarMemberEntry()
		{
			AllianceWarMemberEntry value = m_allianceWarMemberEntry;
			m_allianceWarMemberEntry = null;
			return value;
		}

		public void SetAllianceWarMemberEntry(AllianceWarMemberEntry value) => m_allianceWarMemberEntry = value;

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;
	}
}