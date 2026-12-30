using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100ccc940 / 0x100ccc9b0.</summary>
	public sealed class AllianceWarParticipantsResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27999;

		private int i_result;

		private LogicArrayList<LogicLong> m_value152 = new LogicArrayList<LogicLong>();

		public AllianceWarParticipantsResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			i_result = m_stream.ReadVInt();

			if (i_result == 0)
			{
				int count = m_stream.ReadVInt();
				m_value152.Clear();

				for (int i = 0; i < count; i++)
				{
					m_value152.Add(m_stream.ReadLong());
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteVInt(i_result);

			if (i_result == 0)
			{
				m_stream.WriteVInt(m_value152.Size());

				for (int i = 0; i < m_value152.Size(); i++)
				{
					m_value152[i].Encode(m_stream);
				}
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			i_result = 0;
			m_value152 = null;
		}

		public int GetResult() => i_result;

		public void SetResult(int value) => i_result = value;

		public LogicArrayList<LogicLong> GetValue152() => m_value152;

		public void SetValue152(LogicArrayList<LogicLong> value) => m_value152 = value;
	}
}