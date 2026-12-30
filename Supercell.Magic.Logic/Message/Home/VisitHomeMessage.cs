using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class VisitHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14322;

		private LogicLong m_homeId;
		private int i_visitType;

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
			i_visitType = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_homeId);
			m_stream.WriteInt(i_visitType);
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
			i_visitType = 0;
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
			return i_visitType;
		}

		public void SetVisitType(int value)
		{
			i_visitType = value;
		}
	}
}