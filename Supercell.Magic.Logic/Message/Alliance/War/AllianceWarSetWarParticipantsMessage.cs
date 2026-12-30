using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cd0114 / 0x100cd0194.</summary>
	public sealed class AllianceWarSetWarParticipantsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17998;

		private LogicArrayList<LogicLong> m_participantList;

		public AllianceWarSetWarParticipantsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count >= 61)
			{
				Debugger.Error("Too many participants provided");
			}

			m_participantList = null;

			if (count >= 0)
			{
				m_participantList = new LogicArrayList<LogicLong>(count);

				for (int i = 0; i < count; i++)
				{
					m_participantList.Add(m_stream.ReadLong());
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_participantList?.Size() ?? -1);

			if (m_participantList != null)
			{
				for (int i = 0; i < m_participantList.Size(); i++)
				{
					m_participantList[i].Encode(m_stream);
				}
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_participantList = null;
		}

		public LogicArrayList<LogicLong> GetParticipantList() => m_participantList;

		public void SetParticipantList(LogicArrayList<LogicLong> value) => m_participantList = value;
	}
}