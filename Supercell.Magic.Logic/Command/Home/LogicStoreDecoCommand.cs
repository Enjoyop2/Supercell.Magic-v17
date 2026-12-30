using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Takes a decoration or a shoveled obstacle out of a layout.</summary>
	public sealed class LogicStoreDecoCommand : LogicCommand
	{
		private bool m_draft;
		private int m_gameObjectId;
		private int m_layoutId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_draft = stream.ReadBoolean();
			m_gameObjectId = stream.ReadVInt();
			m_layoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_draft);
			encoder.WriteVInt(m_gameObjectId);
			encoder.WriteVInt(m_layoutId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.STORE_DECO;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicStoreDecoCommand::execute (0x100928D08)
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId);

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

			gameObject.SetPositionLayoutXY(-1, -1, 0, m_layoutId, m_draft);

			if (!m_draft && m_layoutId == level.GetActiveLayout(level.GetVillageType()))
			{
				gameObject.SetPositionXY(-512, -512, 0);
				level.GetGameListener().MapChanged();
			}

			return 0;
		}
	}
}