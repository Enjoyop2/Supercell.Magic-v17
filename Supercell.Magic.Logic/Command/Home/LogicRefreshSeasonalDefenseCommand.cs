using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player looks at another layout, and the platform becomes the defense that it is there.</summary>
	public sealed class LogicRefreshSeasonalDefenseCommand : LogicCommand
	{
		private int i_layout;
		private bool b_draftMode;

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicRefreshSeasonalDefenseCommand::decode (0x1008A91D4)
			base.Decode(stream);
			b_draftMode = stream.ReadBoolean();
			i_layout = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_draftMode);
			encoder.WriteVInt(i_layout);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REFRESH_SEASONAL_DEFENSE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicRefreshSeasonalDefenseCommand::execute (0x1008A90F4)
			if (i_layout < 0 || i_layout >= LogicLevel.LAYOUT_COUNT)
			{
				return -1;
			}

			LogicArrayList<LogicComponent> components = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

			for (int i = 0; i < components.Size(); i++)
			{
				((LogicSeasonalDefenseComponent)components[i]).RefreshState(i_layout, b_draftMode);
			}

			return 0;
		}
	}
}