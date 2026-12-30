using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetLayoutStateCommand : LogicCommand
	{
		private int i_layoutId;
		private int i_state;

		private bool b_updateListener;

		public override void Decode(ByteStream stream)
		{
			i_layoutId = stream.ReadInt();
			i_state = stream.ReadInt();
			b_updateListener = stream.ReadBoolean();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_layoutId);
			encoder.WriteInt(i_state);
			encoder.WriteBoolean(b_updateListener);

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
			if (i_layoutId < 0 || i_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -13;
			}

			if (i_state != 0 && i_state != 1)
			{
				return -14;
			}

			switch (i_layoutId)
			{
				case 6:
					return -10;
				case 7:
					return -11;
				case 12:
					return -21;
			}

			if (level.IsLayoutLocked(i_layoutId))
			{
				return -12;
			}

			if (i_state == 0)
			{
				LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

				for (int i = 0; i < layoutComponents.Size(); i++)
				{
					layoutComponents[i].GetParent().SetPositionLayoutXY(-1, -1, i_layoutId, true);
				}

				LogicArrayList<LogicComponent> seasonalDefenseComponents = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

				for (int i = 0; i < seasonalDefenseComponents.Size(); i++)
				{
					((LogicSeasonalDefenseComponent)seasonalDefenseComponents[i]).RefreshState(i_layoutId, false);
				}
			}

			level.SetLayoutState(i_layoutId, level.GetVillageType(), i_state);
			return 0;
		}
	}
}