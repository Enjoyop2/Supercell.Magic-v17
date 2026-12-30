using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The trophies of the player in the Builder Base.</summary>
	public sealed class LogicBuilderBaseScoreChangedCommand : LogicServerCommand
	{
		private int i_score;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_score = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_score);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUILDER_BASE_SCORE_CHANGED;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuilderBaseScoreChangedCommand::execute (0x1009860C4)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			playerAvatar.SetBuilderBaseTrophies(i_score);
			playerAvatar.GetChangeListener().Slot1224(1, 1);
			return 0;
		}
	}
}