using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AvatarStreamEntryRemovedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20720;

		private LogicLong m_streamEntryId;

		public AvatarStreamEntryRemovedMessage() : this(0)
		{
			// AvatarStreamEntryRemovedMessage.
		}

		public AvatarStreamEntryRemovedMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarStreamEntryRemovedMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_streamEntryId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_streamEntryId);
		}

		public override short GetMessageType()
		{
			return AvatarStreamEntryRemovedMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntryId = null;
		}

		public LogicLong GetStreamEntryId()
		{
			return m_streamEntryId;
		}

		public void SetStreamEntryId(LogicLong value)
		{
			m_streamEntryId = value;
		}
	}
}