using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>
	/// Game.i64 encode/decode at 0x100cc43d0 / 0x100cc4410.
	/// Vtable 0x101778ca8 resolves the message type at 0x100cc4478 and the service node at 0x10036b700.
	/// </summary>
	public sealed class AllianceWarAttackEventNotificationMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21000;

		private int i_value160;

		private LogicLong m_value144;
		private long m_value152;

		public AllianceWarAttackEventNotificationMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_value144 = m_stream.ReadLong();
			m_value152 = m_stream.ReadLongLong();
			i_value160 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_value144);
			m_stream.WriteLongLong(m_value152);
			m_stream.WriteInt(i_value160);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_value144 = null;
			m_value152 = 0;
			i_value160 = 0;
		}

		public LogicLong GetValue144() => m_value144;

		public void SetValue144(LogicLong value) => m_value144 = value;

		public long GetValue152() => m_value152;

		public void SetValue152(long value) => m_value152 = value;

		public int GetValue160() => i_value160;

		public void SetValue160(int value) => i_value160 = value;
	}
}