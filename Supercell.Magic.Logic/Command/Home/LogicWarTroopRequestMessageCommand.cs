using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicWarTroopRequestMessageCommand : LogicCommand
	{
		private string s_message;

		public override void Decode(ByteStream stream)
		{
			s_message = stream.ReadStringReference(900000);
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteStringReference(s_message);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.WAR_TROOP_REQUEST_MESSAGE;
		}

		public override void Destruct()
		{
			base.Destruct();
			s_message = null;
		}

		public override int Execute(LogicLevel level)
		{
			level.SetWarTroopRequestMessage(s_message);

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.GetChangeListener().WarTroopRequestMessageChanged(s_message);
			}

			return 0;
		}
	}
}