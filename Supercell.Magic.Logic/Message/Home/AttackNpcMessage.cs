using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class AttackNpcMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14955;

		private LogicNpcData m_npcData;

		public AttackNpcMessage() : this(0)
		{
			// AttackNpcMessage.
		}

		public AttackNpcMessage(short messageVersion) : base(messageVersion)
		{
			// AttackNpcMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_npcData = (LogicNpcData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.NPC);
		}

		public override void Encode()
		{
			base.Encode();
			ByteStreamHelper.WriteDataReference(m_stream, m_npcData);
		}

		public override short GetMessageType()
		{
			return AttackNpcMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_npcData = null;
		}

		public LogicNpcData GetNpcData()
		{
			return m_npcData;
		}

		public void SetNpcData(LogicNpcData data)
		{
			m_npcData = data;
		}
	}
}