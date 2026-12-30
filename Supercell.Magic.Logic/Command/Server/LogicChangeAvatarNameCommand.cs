using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicChangeAvatarNameCommand : LogicServerCommand
	{
		private string s_avatarName;
		private string s_supercellIdValue;

		public override void Destruct()
		{
			base.Destruct();
			s_avatarName = null;
		}

		public override void Decode(ByteStream stream)
		{
			s_avatarName = stream.ReadString(900000);
			s_supercellIdValue = stream.ReadString(900000);
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteString(s_avatarName);
			encoder.WriteString(s_supercellIdValue);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.SetName(s_avatarName);
				playerAvatar.SetNameSetByUser(true);

				level.GetGameListener().NameChanged(s_avatarName);

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHANGE_AVATAR_NAME;
		}

		public void SetAvatarName(string avatarName)
		{
			s_avatarName = avatarName;
		}
	}
}