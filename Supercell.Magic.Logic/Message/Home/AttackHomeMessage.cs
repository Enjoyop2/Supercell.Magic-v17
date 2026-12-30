using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class AttackHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14868;

		private LogicLong m_homeId;
		private int i_attackSource;
		private LogicLong m_avatarStreamEntryId;

		public AttackHomeMessage() : this(0)
		{
			// AttackHomeMessage.
		}

		public AttackHomeMessage(short messageVersion) : base(messageVersion)
		{
			i_attackSource = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_homeId = m_stream.ReadLong();
			i_attackSource = m_stream.ReadInt();
			m_avatarStreamEntryId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_homeId);
			m_stream.WriteInt(i_attackSource);
			m_stream.WriteLong(m_avatarStreamEntryId);
		}

		public override short GetMessageType()
		{
			return AttackHomeMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_homeId = null;
			i_attackSource = -1;
			m_avatarStreamEntryId = null;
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

		public int GetAttackSource()
		{
			return i_attackSource;
		}

		public void SetAttackSource(int value)
		{
			i_attackSource = value;
		}

		public LogicLong GetAvatarStreamEntryId()
		{
			return m_avatarStreamEntryId;
		}

		public void SetAvatarStreamEntryId(LogicLong value)
		{
			m_avatarStreamEntryId = value;
		}
	}
}