namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    /// <summary>Empties every camp of the Builder Base.</summary>
    public sealed class LogicRemoveAllTroopsVillage2Command : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_ALL_TROOPS_VILLAGE2;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicRemoveAllTroopsVillage2Command::execute (0x1008AB488)
            if (level.GetVillageType() != 1)
            {
                return -1;
            }

            LogicArrayList<LogicComponent> components = level.GetGameObjectManagerAt(1).GetComponentManager().GetComponents(LogicComponentType.VILLAGE2_UNIT);

            for (int i = 0; i < components.Size(); i++)
            {
                ((LogicVillage2UnitComponent) components[i]).SetUnitType(null);
                components[i].GetParent().GetListener()?.ExtraCharacterRemoveAll();
            }

            level.GetPlayerAvatar()?.SetSelectedBuilderBaseHero(null);
            level.GetGameListener().BuilderBaseUnitsChanged();
            return 0;
        }
    }
}
