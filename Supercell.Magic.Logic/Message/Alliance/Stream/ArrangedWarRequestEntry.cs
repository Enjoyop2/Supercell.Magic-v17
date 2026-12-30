using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ArrangedWarRequestEntry : StreamEntry
	{
		private LogicLong m_allianceId;
		private int m_allianceBadgeData;
		private int m_allianceExpLevel;
		private int m_state;
		private int m_cwSize;
		private int m_warDuration;
		private int m_prepDuration;
		private int m_numberOfAttacks;
		private string m_allianceName;
		private string m_value144;
		private string m_responderName;
		private LogicData m_value160;

		public ArrangedWarRequestEntry()
		{
			m_state = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			m_allianceBadgeData = stream.ReadVInt();
			m_allianceExpLevel = stream.ReadVInt();
			m_state = stream.ReadVInt();
			m_cwSize = stream.ReadVInt();
			m_warDuration = stream.ReadVInt();
			m_prepDuration = stream.ReadVInt();
			m_numberOfAttacks = stream.ReadVInt();
			m_allianceName = stream.ReadString(900000);
			m_value144 = stream.ReadString(900000);
			m_responderName = stream.ReadString(900000);

			if (!stream.IsAtEnd())
			{
				m_value160 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteVInt(m_allianceBadgeData);
			encoder.WriteVInt(m_allianceExpLevel);
			encoder.WriteVInt(m_state);
			encoder.WriteVInt(m_cwSize);
			encoder.WriteVInt(m_warDuration);
			encoder.WriteVInt(m_prepDuration);
			encoder.WriteVInt(m_numberOfAttacks);
			encoder.WriteString(m_allianceName);
			encoder.WriteString(m_value144);
			encoder.WriteString(m_responderName);
			ByteStreamHelper.WriteDataReference(encoder, m_value160);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_allianceBadgeData = 0;
			m_allianceExpLevel = 0;
			m_state = 1;
			m_cwSize = 0;
			m_warDuration = 0;
			m_prepDuration = 0;
			m_numberOfAttacks = 0;
			m_allianceName = null;
			m_value144 = null;
			m_responderName = null;
			m_value160 = null;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value) => m_allianceBadgeData = value;

		public int GetAllianceExpLevel()
		{
			return m_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value) => m_allianceExpLevel = value;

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

		public void SetValue144(string value) => m_value144 = value;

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

		public void SetValue160(LogicData value) => m_value160 = value;

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ARRANGED_WAR_REQUEST;
		}
	}
}