namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player switches the help of a practice map on or off, and can start it again.</summary>
    public sealed class LogicToggleDeployStepsCommand : LogicCommand
    {
        private bool m_enabled;
        private bool m_restart;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_enabled = stream.ReadBoolean();
            this.m_restart = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_enabled);
            encoder.WriteBoolean(this.m_restart);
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

            LogicNpcData npcData = ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            playerAvatar.SetDeployStepEnable(npcData, this.m_enabled);

            if (level.GetValue471())
            {
                level.EndNpcTutorial();
            }
            else if (level.GetBattleLog().GetBattleStarted())
            {
                level.EndBattle(false);
            }

            if (this.m_restart)
            {
                playerAvatar.GetChangeListener().Slot984(npcData);
                level.GetGameListener().AttackNpcCommandExecuted();
                level.GetGameListener().RestartNpcMatch();
            }

            return 0;
        }
    }
}
