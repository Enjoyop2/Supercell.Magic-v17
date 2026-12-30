using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cd3398 / 0x100cd33f0.</summary>
	public sealed class AllianceWarVisitFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21389;

		private int m_failureCode;
		private LogicLong m_value152;

		public AllianceWarVisitFailedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_failureCode = m_stream.ReadInt();
			m_value152 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_failureCode);
			m_stream.WriteBoolean(m_value152 != null);

			if (m_value152 != null)
			{
				m_stream.WriteLong(m_value152);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_failureCode = 0;
			m_value152 = null;
		}

		public int GetFailureCode() => m_failureCode;

		public void SetFailureCode(int value) => m_failureCode = value;

		public LogicLong GetValue152() => m_value152;

		public void SetValue152(LogicLong value) => m_value152 = value;
	}
}