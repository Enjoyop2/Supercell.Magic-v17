using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cb0b58 / 0x100cb0bc4.</summary>
	public sealed class WarSignupViaAllianceStreamEntryFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27360;

		private int i_value152;

		private LogicLong m_value144;

		public WarSignupViaAllianceStreamEntryFailedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			i_value152 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteVInt(i_value152);
			m_stream.WriteBoolean(m_value144 != null);

			if (m_value144 != null)
			{
				m_stream.WriteLong(m_value144);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			i_value152 = 0;
			m_value144 = null;
		}

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;

		public LogicLong GetValue144() => m_value144;

		public void SetValue144(LogicLong value) => m_value144 = value;
	}
}