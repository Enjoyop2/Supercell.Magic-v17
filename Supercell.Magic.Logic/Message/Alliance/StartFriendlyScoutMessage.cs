using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// Game.i64 v17.360.13 encode at 0x100cfd7b0.
	public sealed class StartFriendlyScoutMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17533;

		private LogicLong m_challengeEntryId;
		// Client-side selection only. The request carries just the entry ID.
		private LogicBattleModifierData m_battleModifierData;

		public StartFriendlyScoutMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Decode()
		{
			base.Decode();
			m_challengeEntryId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_challengeEntryId);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_challengeEntryId = null;
			m_battleModifierData = null;
		}

		public void SetChallengeEntryId(LogicLong value) => m_challengeEntryId = value;

		public void SetBattleModifierData(LogicBattleModifierData value) => m_battleModifierData = value;
	}
}