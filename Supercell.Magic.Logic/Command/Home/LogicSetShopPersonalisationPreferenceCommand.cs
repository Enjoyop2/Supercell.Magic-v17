using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Turns the personal offers of the shop on or off.</summary>
	public sealed class LogicSetShopPersonalisationPreferenceCommand : LogicCommand
	{
		private bool b_enabled;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_enabled = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_enabled);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_SHOP_PERSONALISATION_PREFERENCE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetShopPersonalisationPreferenceCommand::execute (0x100903FC4)
			if (level.GetState() != 1)
			{
				return -1;
			}

			level.SetShopPersonalisation(b_enabled);
			level.GetGameListener().ChangedShopPersonalisationPreference(b_enabled);
			return 0;
		}
	}
}