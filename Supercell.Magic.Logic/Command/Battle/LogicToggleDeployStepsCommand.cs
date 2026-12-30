using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Battle
{
	/// <summary>The player switches the help of a practice map on or off, and can start it again.</summary>
	public sealed class LogicToggleDeployStepsCommand : LogicCommand
	{
		private bool b_enabled;
		private bool b_restart;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_enabled = stream.ReadBoolean();
			b_restart = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_enabled);
			encoder.WriteBoolean(b_restart);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_DEPLOY_STEPS;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicToggleDeployStepsCommand::execute (0x1009391B8)
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (!homeOwnerAvatar.IsNpcAvatar())
			{
				return -1;
			}

			LogicNpcData npcData = ((LogicNpcAvatar)homeOwnerAvatar).GetNpcData();
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			playerAvatar.SetDeployStepEnable(npcData, b_enabled);

			if (level.GetValue471())
			{
				level.EndNpcTutorial();
			}
			else if (level.GetBattleLog().GetBattleStarted())
			{
				level.EndBattle(false);
			}

			if (b_restart)
			{
				playerAvatar.GetChangeListener().Slot984(npcData);
				level.GetGameListener().AttackNpcCommandExecuted();
				level.GetGameListener().RestartNpcMatch();
			}

			return 0;
		}
	}
}