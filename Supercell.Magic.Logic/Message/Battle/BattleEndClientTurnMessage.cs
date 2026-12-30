using Supercell.Magic.Logic.Message.Home;

namespace Supercell.Magic.Logic.Message.Battle
{
	public class BattleEndClientTurnMessage : BaseEndClientTurnMessage
	{
		public const int MESSAGE_TYPE = 12243;

		public BattleEndClientTurnMessage() : this(0)
		{
			// BattleEndClientTurnMessage.
		}

		public BattleEndClientTurnMessage(short messageVersion) : base(messageVersion)
		{
			// BattleEndClientTurnMessage.
		}

		public override short GetMessageType()
		{
			return BattleEndClientTurnMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 27;
		}
	}
}