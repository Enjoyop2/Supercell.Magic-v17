using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetLayoutStateCommand : LogicCommand
	{
		private int m_layoutId;
		private int m_state;

		private bool m_updateListener;

		public override void Decode(ByteStream stream)
		{
			m_layoutId = stream.ReadInt();
			m_state = stream.ReadInt();
			m_updateListener = stream.ReadBoolean();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_layoutId);
			encoder.WriteInt(m_state);
			encoder.WriteBoolean(m_updateListener);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LAYOUT_STATE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetLayoutStateCommand::execute
			if (m_layoutId < 0 || m_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -13;
			}

			if (m_state != 0 && m_state != 1)
			{
				return -14;
			}

			switch (m_layoutId)
			{
				case 6:
					return -10;
				case 7:
					return -11;
				case 12:
					return -21;
			}

			if (level.IsLayoutLocked(m_layoutId))
			{
				return -12;
			}

			if (m_state == 0)
			{
				LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

				for (int i = 0; i < layoutComponents.Size(); i++)
				{
					layoutComponents[i].GetParent().SetPositionLayoutXY(-1, -1, m_layoutId, true);
				}

				LogicArrayList<LogicComponent> seasonalDefenseComponents = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

				for (int i = 0; i < seasonalDefenseComponents.Size(); i++)
				{
					((LogicSeasonalDefenseComponent)seasonalDefenseComponents[i]).RefreshState(m_layoutId, false);
				}
			}

			level.SetLayoutState(m_layoutId, level.GetVillageType(), m_state);
			return 0;
		}
	}
}