using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c44924 / 0x100c44964.</summary>
	public sealed class AllianceWarRemoveOthersDonationMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16371;

		private int i_allianceWarUnitLevel;

		private LogicLong m_targetPlayerId;
		private LogicCharacterData m_allianceWarUnitCharacterData;

		public AllianceWarRemoveOthersDonationMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_targetPlayerId = m_stream.ReadLong();
			m_allianceWarUnitCharacterData = (LogicCharacterData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CHARACTER);
			i_allianceWarUnitLevel = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_targetPlayerId);
			ByteStreamHelper.WriteDataReference(m_stream, m_allianceWarUnitCharacterData);
			m_stream.WriteInt(i_allianceWarUnitLevel);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_targetPlayerId = null;
			m_allianceWarUnitCharacterData = null;
			i_allianceWarUnitLevel = 0;
		}

		public LogicLong GetTargetPlayerId() => m_targetPlayerId;

		public void SetTargetPlayerId(LogicLong value) => m_targetPlayerId = value;

		public LogicCharacterData GetAllianceWarUnitCharacterData() => m_allianceWarUnitCharacterData;

		public void SetAllianceWarUnitCharacterData(LogicCharacterData value) => m_allianceWarUnitCharacterData = value;

		public int GetAllianceWarUnitLevel() => i_allianceWarUnitLevel;

		public void SetAllianceWarUnitLevel(int value) => i_allianceWarUnitLevel = value;
	}
}