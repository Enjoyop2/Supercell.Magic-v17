using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Adds to the state of the red envelopes.</summary>
	public sealed class LogicSetRedStateCommand : LogicCommand
	{
		private int i_state;

		public override void Decode(ByteStream stream)
		{
			i_state = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_state);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_RED_STATE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetRedStateCommand::execute (0x1008FE1DC)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			playerAvatar.ClearRedPackageQueryState();
			playerAvatar.SetRedPackageState((i_state & 3) | playerAvatar.GetRedPackageState());
			level.GetGameObjectManager().GetTownHall()?.GetListener().RefreshState();
			level.GetGameListener().RefreshRedState();
			return 0;
		}
	}
}