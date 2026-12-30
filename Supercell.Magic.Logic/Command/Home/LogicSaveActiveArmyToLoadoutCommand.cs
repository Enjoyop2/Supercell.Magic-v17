using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Saves the active army under a name.</summary>
	public sealed class LogicSaveActiveArmyToLoadoutCommand : LogicCommand
	{
		private string m_name = string.Empty;
		private int i_loadoutIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_name = stream.ReadStringReference(64);
			i_loadoutIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteStringReference(m_name);
			encoder.WriteVInt(i_loadoutIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SAVE_ACTIVE_ARMY_TO_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSaveActiveArmyToLoadoutCommand::execute (0x1008BCE68)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (i_loadoutIndex < 0)
			{
				return -3;
			}

			if (i_loadoutIndex >= LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
			{
				return -4;
			}

			LogicArmyLoadout activeArmyLoadout = level.GetActiveArmyLoadout();
			level.ValidateArmyLoadout(activeArmyLoadout, 0);

			if (activeArmyLoadout.IsEmpty())
			{
				return -5;
			}

			level.SetSavedArmyLoadout(activeArmyLoadout, i_loadoutIndex, m_name);
			return 0;
		}
	}
}