using System.Linq;

using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicNamePresetCommand : LogicCommand
	{
		private int i_presetId;
		private string s_name;

		public override void Decode(ByteStream stream)
		{
			i_presetId = stream.ReadInt();
			s_name = stream.ReadStringReference(900000);

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_presetId);
			encoder.WriteStringReference(s_name);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.NAME_PRESET;
		}

		public override void Destruct()
		{
			base.Destruct();
			s_name = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (i_presetId < 1)
			{
				return -1;
			}

			if (i_presetId > 6)
			{
				return -2;
			}

			if (s_name.EnumerateRunes().Count() > 16)
			{
				return -4;
			}

			level.SetArmyPresetName(i_presetId, s_name);
			return 0;
		}
	}
}