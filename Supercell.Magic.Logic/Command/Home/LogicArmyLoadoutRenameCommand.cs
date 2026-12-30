using System.Linq;

using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Gives a saved army a name.</summary>
	public sealed class LogicArmyLoadoutRenameCommand : LogicCommand
	{
		private const int MAX_NAME_LENGTH = 16;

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
			return LogicCommandType.ARMY_LOADOUT_RENAME;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicArmyLoadoutRenameCommand::execute (0x100822D9C)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -2;
			}

			if (i_loadoutIndex < 0)
			{
				return -3;
			}

			if (i_loadoutIndex >= LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
			{
				return -4;
			}

			if (m_name.Length == 0)
			{
				return -5;
			}

			if (m_name.EnumerateRunes().Count() > LogicArmyLoadoutRenameCommand.MAX_NAME_LENGTH)
			{
				return -6;
			}

			level.GetSavedArmyLoadouts()[i_loadoutIndex].SetCustomName(m_name);
			return 0;
		}
	}
}