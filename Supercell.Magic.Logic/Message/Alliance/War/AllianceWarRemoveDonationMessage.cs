using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c439b4 / 0x100c439e8.</summary>
	public sealed class AllianceWarRemoveDonationMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16351;

		private int i_allianceWarUnitLevel;

		private LogicCharacterData m_allianceWarUnitCharacterData;

		public AllianceWarRemoveDonationMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceWarUnitCharacterData = (LogicCharacterData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CHARACTER);
			i_allianceWarUnitLevel = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			ByteStreamHelper.WriteDataReference(m_stream, m_allianceWarUnitCharacterData);
			m_stream.WriteInt(i_allianceWarUnitLevel);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarUnitCharacterData = null;
			i_allianceWarUnitLevel = 0;
		}

		public LogicCharacterData GetAllianceWarUnitCharacterData() => m_allianceWarUnitCharacterData;

		public void SetAllianceWarUnitCharacterData(LogicCharacterData value) => m_allianceWarUnitCharacterData = value;

		public int GetAllianceWarUnitLevel() => i_allianceWarUnitLevel;

		public void SetAllianceWarUnitLevel(int value) => i_allianceWarUnitLevel = value;
	}
}