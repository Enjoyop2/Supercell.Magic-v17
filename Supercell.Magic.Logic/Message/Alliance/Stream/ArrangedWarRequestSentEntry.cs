using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ArrangedWarRequestSentEntry : StreamEntry
	{
		private LogicLong m_allianceId;
		private int m_value104;
		private int m_value108;
		private int m_state;
		private int m_cwSize;
		private int m_warDuration;
		private int m_prepDuration;
		private int m_numberOfAttacks;
		private string m_allianceName;
		private string m_responderName;
		private LogicData m_value168;

		public ArrangedWarRequestSentEntry()
		{
			m_state = 1;
			m_allianceName = string.Empty;
			m_responderName = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			m_value104 = stream.ReadVInt();
			m_value108 = stream.ReadVInt();
			m_state = stream.ReadVInt();
			m_cwSize = stream.ReadVInt();
			m_warDuration = stream.ReadVInt();
			m_prepDuration = stream.ReadVInt();
			m_numberOfAttacks = stream.ReadVInt();
			m_allianceName = stream.ReadStringReference(900000);
			m_responderName = stream.ReadStringReference(900000);

			if (!stream.IsAtEnd())
			{
				m_value168 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteVInt(m_value104);
			encoder.WriteVInt(m_value108);
			encoder.WriteVInt(m_state);
			encoder.WriteVInt(m_cwSize);
			encoder.WriteVInt(m_warDuration);
			encoder.WriteVInt(m_prepDuration);
			encoder.WriteVInt(m_numberOfAttacks);
			encoder.WriteStringReference(m_allianceName);
			encoder.WriteStringReference(m_responderName);
			ByteStreamHelper.WriteDataReference(encoder, m_value168);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_value104 = 0;
			m_value108 = 0;
			m_state = 1;
			m_cwSize = 0;
			m_warDuration = 0;
			m_prepDuration = 0;
			m_numberOfAttacks = 0;
			m_allianceName = string.Empty;
			m_responderName = string.Empty;
			m_value168 = null;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public void SetValue104(int value) => m_value104 = value;

		public void SetValue108(int value) => m_value108 = value;

		public int GetState()
		{
			return m_state;
		}

		public void SetState(int value)
		{
			m_state = value;
		}

		public int GetCwSize()
		{
			return m_cwSize;
		}

		public void SetCwSize(int value) => m_cwSize = value;

		public int GetWarDuration()
		{
			return m_warDuration;
		}

		public void SetWarDuration(int value) => m_warDuration = value;

		public int GetPrepDuration()
		{
			return m_prepDuration;
		}

		public void SetPrepDuration(int value) => m_prepDuration = value;

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value) => m_allianceName = value;

		public string GetResponderName()
		{
			return m_responderName;
		}

		public void SetResponderName(string value)
		{
			m_responderName = value;
		}

		public int GetNumberOfAttacks()
		{
			return m_numberOfAttacks != 0 ? m_numberOfAttacks : LogicDataTables.GetGlobals().GetAllianceWarNumAttacks();
		}

		public void SetNumberOfAttacks(int value) => m_numberOfAttacks = value;

		public void SetValue168(LogicData value) => m_value168 = value;

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ARRANGED_WAR_REQUEST_SENT;
		}
	}
}