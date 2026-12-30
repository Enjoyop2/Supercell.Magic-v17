using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c2b6f0.</summary>
	public sealed class AllianceGamesTaskUpdatedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27915;

		private AllianceGamesTaskEntry m_taskEntry;
		private AllianceMemberEntry m_memberEntry;

		public AllianceGamesTaskUpdatedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_taskEntry = new AllianceGamesTaskEntry();
			m_taskEntry.Decode(m_stream);
			if (m_stream.ReadBoolean())
			{
				m_memberEntry = new AllianceMemberEntry();
				m_memberEntry.Decode(m_stream);
			}
			else
			{
				m_memberEntry = null;
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_taskEntry.Encode(m_stream);
			m_stream.WriteBoolean(m_memberEntry != null);
			if (m_memberEntry != null)
			{
				m_memberEntry.Encode(m_stream);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_taskEntry = null;
			m_memberEntry = null;
		}

		public AllianceGamesTaskEntry GetTaskEntry() => m_taskEntry;

		public void SetTaskEntry(AllianceGamesTaskEntry value) => m_taskEntry = value;

		public AllianceGamesTaskEntry RemoveTaskEntry()
		{
			AllianceGamesTaskEntry value = m_taskEntry;
			m_taskEntry = null;
			return value;
		}

		public AllianceMemberEntry GetMemberEntry() => m_memberEntry;

		public void SetMemberEntry(AllianceMemberEntry value) => m_memberEntry = value;

		public AllianceMemberEntry RemoveMemberEntry()
		{
			AllianceMemberEntry value = m_memberEntry;
			m_memberEntry = null;
			return value;
		}
	}
}