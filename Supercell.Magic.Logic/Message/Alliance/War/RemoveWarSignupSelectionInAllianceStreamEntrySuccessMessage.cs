using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100ca4058 / 0x100ca40dc.</summary>
	public sealed class RemoveWarSignupSelectionInAllianceStreamEntrySuccessMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23786;

		private LogicLong m_value152;
		private LogicLong m_value144;

		public RemoveWarSignupSelectionInAllianceStreamEntrySuccessMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_value152 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_value144 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(m_value152 != null);

			if (m_value152 != null)
			{
				m_stream.WriteLong(m_value152);
			}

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

			m_value152 = null;
			m_value144 = null;
		}

		public LogicLong GetValue152() => m_value152;

		public void SetValue152(LogicLong value) => m_value152 = value;

		public LogicLong GetValue144() => m_value144;

		public void SetValue144(LogicLong value) => m_value144 = value;
	}
}