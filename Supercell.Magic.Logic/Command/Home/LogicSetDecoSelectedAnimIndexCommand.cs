using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Changes the look of a decoration that has several.</summary>
	public sealed class LogicSetDecoSelectedAnimIndexCommand : LogicCommand
	{
		private int m_animIndex;
		private int m_gameObjectId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_animIndex = stream.ReadVInt();
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_animIndex);
			encoder.WriteVInt(m_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_DECO_SELECTED_ANIM_INDEX;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetDecoSelectedAnimIndexCommand::execute (0x1008EB7A8)
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId);

			if (gameObject == null)
			{
				return -2;
			}

			if (gameObject.GetGameObjectType() != LogicGameObjectType.DECO)
			{
				return -3;
			}

			LogicDeco deco = (LogicDeco)gameObject;

			if (m_animIndex < 0)
			{
				return -10;
			}

			if (m_animIndex != 0 && m_animIndex >= deco.GetDecoData().GetAnimConfig().GetIdleAnimStart().Size())
			{
				return -11;
			}

			deco.SetSelectedAnimIndex(m_animIndex);
			return 0;
		}
	}
}