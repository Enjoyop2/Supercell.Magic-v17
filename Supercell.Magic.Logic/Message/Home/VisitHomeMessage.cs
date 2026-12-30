using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class VisitHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14322;

		private LogicLong m_homeId;
		private int m_visitType;

		public VisitHomeMessage() : this(0)
		{
			// VisitHomeMessage.
		}

		public VisitHomeMessage(short messageVersion) : base(messageVersion)
		{
			// VisitHomeMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_homeId = m_stream.ReadLong();
			m_visitType = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_homeId);
			m_stream.WriteInt(m_visitType);
		}

		public override short GetMessageType()
		{
			return VisitHomeMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_homeId = null;
			m_visitType = 0;
		}

		public LogicLong RemoveHomeId()
		{
			LogicLong tmp = m_homeId;
			m_homeId = null;
			return tmp;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public int GetVisitType()
		{
			return m_visitType;
		}

		public void SetVisitType(int value)
		{
			m_visitType = value;
		}
	}
}