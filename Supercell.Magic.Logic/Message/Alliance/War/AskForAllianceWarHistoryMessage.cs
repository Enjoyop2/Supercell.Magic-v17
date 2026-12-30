using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c4b530 / 0x100c4b558.</summary>
	public sealed class AskForAllianceWarHistoryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18622;

		private LogicLong m_allianceId;

		public AskForAllianceWarHistoryMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_allianceId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
		}

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;
	}
}