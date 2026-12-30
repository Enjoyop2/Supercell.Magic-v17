using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	/// <summary>v17.360.13, UpdateLegendaryMatchmakingStatusMessage::encode at 0x100dac0cc.</summary>
	public sealed class UpdateLegendaryMatchmakingStatusMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26533;

		private int i_value144;
		private LegendsMatchmakingInfo m_matchmakingInfo;

		public UpdateLegendaryMatchmakingStatusMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			i_value144 = m_stream.ReadVInt();
			if (m_stream.ReadBoolean())
			{
				m_matchmakingInfo = new LegendsMatchmakingInfo();
				m_matchmakingInfo.Decode(m_stream);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value144);
			m_stream.WriteBoolean(i_value144 == 1);
			if (i_value144 == 1)
				m_matchmakingInfo.Encode(m_stream);
		}

		public LegendsMatchmakingInfo RemoveMatchmakingInfo()
		{
			LegendsMatchmakingInfo info = m_matchmakingInfo;
			m_matchmakingInfo = null;
			return info;
		}

		public override short GetMessageType()
		{
			return UpdateLegendaryMatchmakingStatusMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();
			i_value144 = 0;
			m_matchmakingInfo = null;
		}
	}
}