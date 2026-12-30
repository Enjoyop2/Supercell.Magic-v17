using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Takes a decoration or a shoveled obstacle out of a layout.</summary>
	public sealed class LogicStoreDecoCommand : LogicCommand
	{
		private bool b_draft;
		private int i_gameObjectId;
		private int i_layoutId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_draft = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
			i_layoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_draft);
			encoder.WriteVInt(i_gameObjectId);
			encoder.WriteVInt(i_layoutId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.STORE_DECO;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicStoreDecoCommand::execute (0x100928D08)
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null)
			{
				return -4;
			}

			if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
			{
				if (!((LogicObstacle)gameObject).IsShoveled())
				{
					return -3;
				}
			}
			else if (gameObject.GetGameObjectType() != LogicGameObjectType.DECO)
			{
				return -1;
			}
			else if (!((LogicDeco)gameObject).IsStoringAllowed())
			{
				return -2;
			}

			gameObject.SetPositionLayoutXY(-1, -1, 0, i_layoutId, b_draft);

			if (!b_draft && i_layoutId == level.GetActiveLayout(level.GetVillageType()))
			{
				gameObject.SetPositionXY(-512, -512, 0);
				level.GetGameListener().MapChanged();
			}

			return 0;
		}
	}
}