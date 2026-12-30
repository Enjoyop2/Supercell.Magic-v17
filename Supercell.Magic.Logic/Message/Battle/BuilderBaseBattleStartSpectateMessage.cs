using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Battle
{
	public sealed class BuilderBaseBattleStartSpectateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11359;

		private LogicLong m_streamEntryId;

		public void SetStreamEntryId(LogicLong id)
		{
			m_streamEntryId = id;
		}

		public override void Decode()
		{
			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			m_stream.WriteBoolean(m_streamEntryId != null);
			if (m_streamEntryId != null)
				m_stream.WriteLong(m_streamEntryId);
		}

		public override void Destruct()
		{
			m_streamEntryId = null;
			base.Destruct();
		}

		public BuilderBaseBattleStartSpectateMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;
	}
}