using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cde3f0.</summary>
	public sealed class WarLeagueSelectActiveWarMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12900;

		private LogicLong m_targetWarId;

		public WarLeagueSelectActiveWarMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_targetWarId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_targetWarId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_targetWarId = null;
		}

		public LogicLong GetTargetWarId() => m_targetWarId;

		public void SetTargetWarId(LogicLong value) => m_targetWarId = value;
	}
}