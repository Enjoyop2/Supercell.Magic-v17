using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class DonateAllianceUnitMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17037;

		private LogicCombatItemData m_allianceUnitCharacterData;
		private LogicLong m_streamId;
		private bool m_quickDonate;

		public DonateAllianceUnitMessage() : this(0)
		{
			// DonateAllianceUnitMessage.
		}

		public DonateAllianceUnitMessage(short messageVersion) : base(messageVersion)
		{
			// DonateAllianceUnitMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int combatItemType = m_stream.ReadInt();
			m_allianceUnitCharacterData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(
				m_stream, combatItemType == 0 || combatItemType == 3 ? LogicDataType.CHARACTER : LogicDataType.SPELL);

			m_streamId = m_stream.ReadLong();
			m_quickDonate = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_allianceUnitCharacterData.GetCombatItemType());
			ByteStreamHelper.WriteDataReference(m_stream, m_allianceUnitCharacterData);

			m_stream.WriteLong(m_streamId);
			m_stream.WriteBoolean(m_quickDonate);
		}

		public override short GetMessageType()
		{
			return DonateAllianceUnitMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceUnitCharacterData = null;
			m_streamId = null;
			m_quickDonate = false;
		}

		public LogicCombatItemData GetAllianceUnitCharacterData()
		{
			return m_allianceUnitCharacterData;
		}

		public void SetAllianceUnitCharacterData(LogicCombatItemData value)
		{
			m_allianceUnitCharacterData = value;
		}

		public LogicLong GetStreamId()
		{
			return m_streamId;
		}

		public void SetStreamId(LogicLong value)
		{
			m_streamId = value;
		}

		public bool GetQuickDonate()
		{
			return m_quickDonate;
		}

		public void SetQuickDonate(bool value)
		{
			m_quickDonate = value;
		}
	}
}