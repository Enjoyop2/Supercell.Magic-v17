using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicResetAvatarNameChangeStateCommand : LogicServerCommand
	{
		private int i_state;

		public LogicResetAvatarNameChangeStateCommand()
		{
			// LogicChangeNameStateCommand.
		}

		public LogicResetAvatarNameChangeStateCommand(int state)
		{
			i_state = state;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_state = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_state);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				level.GetPlayerAvatar().SetNameChangeState(i_state);
				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.RESET_AVATAR_NAME_CHANGE_STATE;
		}
	}
}