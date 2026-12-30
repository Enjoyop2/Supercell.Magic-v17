using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceExpEarnedCommand : LogicServerCommand
	{
		// Game.i64 only hands the "unused" fields, named by their offset, to a game listener that ignores them.
		private int i_unused24;
		private int i_unused28;
		private int i_allianceExpLevel;
		private bool b_callListener;

		public LogicAllianceExpEarnedCommand()
		{
			// LogicAllianceExpEarnedCommand.
		}

		public LogicAllianceExpEarnedCommand(int expLevel)
		{
			i_allianceExpLevel = expLevel;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			i_unused24 = stream.ReadInt();
			i_unused28 = stream.ReadInt();
			i_allianceExpLevel = stream.ReadInt();
			b_callListener = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_unused24);
			encoder.WriteInt(i_unused28);
			encoder.WriteInt(i_allianceExpLevel);
			encoder.WriteBoolean(b_callListener);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null && playerAvatar.IsInAlliance())
			{
				playerAvatar.SetAllianceExpLevel(i_allianceExpLevel);

				if (b_callListener)
				{
					playerAvatar.GetChangeListener().AllianceLevelChanged(i_allianceExpLevel);
				}

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_EXP_EARNED;
		}
	}
}