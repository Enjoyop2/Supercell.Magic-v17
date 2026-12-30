using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class AttackMatchedHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17782;

		private bool m_value144;
		private LogicReengagementReducedDifficulty m_value152;

		public AttackMatchedHomeMessage() : this(0)
		{
			// AttackMatchedHomeMessage.
		}

		public AttackMatchedHomeMessage(short messageVersion) : base(messageVersion)
		{
			// AttackMatchedHomeMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_value144 = m_stream.ReadBoolean();

			if (m_stream.ReadBoolean())
			{
				m_value152 = new LogicReengagementReducedDifficulty();
				m_value152.Decode(m_stream);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(m_value144);

			if (m_value152 != null)
			{
				m_stream.WriteBoolean(true);
				m_value152.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return AttackMatchedHomeMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value144 = false;
			m_value152 = null;
		}

		public bool GetValue144()
		{
			return m_value144;
		}

		public void SetValue144(bool value)
		{
			m_value144 = value;
		}

		public LogicReengagementReducedDifficulty GetValue152()
		{
			return m_value152;
		}

		public void SetValue152(LogicReengagementReducedDifficulty value)
		{
			m_value152 = value;
		}
	}
}