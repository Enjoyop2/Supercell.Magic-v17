namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicWarRequestAttackDataCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_REQUEST_ATTACK_DATA;
        }

        public override int Execute(LogicLevel level)
        {
            level.GetHomeOwnerAvatarChangeListener().WarAttackDataRequested(level.GetWarBuildings(), level.GetWarTraps(), level.GetWarCastleUnits());
            level.GetBattleLog()?.ForceBattleStarted();
            level.SetReadyForAttack(false);
            return 0;
        }
    }
}
