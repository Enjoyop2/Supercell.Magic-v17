namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Level;

    /// <summary>The attacker of a war looked long enough: the hidden objects of the base come from the server, and the attack counts.</summary>
    public sealed class LogicWarRequestAttackDataCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_REQUEST_ATTACK_DATA;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicWarRequestAttackDataCommand::execute (0x100961C40)
            level.GetHomeOwnerAvatarChangeListener().Slot616(level.GetWarBuildings(), level.GetWarTraps(), level.GetWarCastleUnits());
            level.GetBattleLog()?.ForceBattleStarted();
            level.SetReadyForAttack(false);
            return 0;
        }
    }
}
