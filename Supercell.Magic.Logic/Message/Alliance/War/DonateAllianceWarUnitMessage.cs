using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cd5370 / 0x100cd53b0.</summary>
	public sealed class DonateAllianceWarUnitMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19025;

		private bool b_quickDonate;

		private LogicCharacterData m_allianceWarUnitCharacterData;
		private LogicLong m_avatarId;

		public DonateAllianceWarUnitMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceWarUnitCharacterData = (LogicCharacterData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CHARACTER);
			m_avatarId = m_stream.ReadLong();
			b_quickDonate = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			ByteStreamHelper.WriteDataReference(m_stream, m_allianceWarUnitCharacterData);
			m_stream.WriteLong(m_avatarId);
			m_stream.WriteBoolean(b_quickDonate);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarUnitCharacterData = null;
			m_avatarId = null;
			b_quickDonate = false;
		}

		public LogicCharacterData GetAllianceWarUnitCharacterData() => m_allianceWarUnitCharacterData;

		public void SetAllianceWarUnitCharacterData(LogicCharacterData value) => m_allianceWarUnitCharacterData = value;

		public LogicLong GetAvatarId() => m_avatarId;

		public void SetAvatarId(LogicLong value) => m_avatarId = value;

		public bool GetQuickDonate() => b_quickDonate;

		public void SetQuickDonate(bool value) => b_quickDonate = value;
	}
}