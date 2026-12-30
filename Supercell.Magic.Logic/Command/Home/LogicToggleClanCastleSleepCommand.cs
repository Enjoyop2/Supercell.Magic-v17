using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleClanCastleSleepCommand : LogicCommand
	{
		private bool b_sleep;
		private int i_gameObjectId;

		public LogicToggleClanCastleSleepCommand()
		{
			// LogicToggleClanCastleSleepCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_sleep = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_sleep);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_CLAN_CASTLE_SLEEP;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicToggleClanCastleSleepCommand::execute
			if (level.GetHomeOwnerAvatar() != level.GetPlayerAvatar())
			{
				return -3;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -1;
			}

			LogicBunkerComponent bunkerComponent = gameObject.GetBunkerComponent();

			if (bunkerComponent == null)
			{
				return -4;
			}

			bunkerComponent.SetMode(b_sleep ? 1 : 0);
			return 0;
		}
	}
}