namespace Supercell.Magic.Servers.Core.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Error = Supercell.Magic.Logic.Message.Avatar.AvatarNameCheckResponseMessage.ErrorCode;

    public static class PlayerName
    {
        public static string Trim(string input) => input?.Trim() ?? string.Empty;

        // Preserve spaces inside the displayed name. Collapse whitespace only for the word filter.
        public static Error Validate(LogicClientAvatar player, string input, int lastChange, int now, out string name)
        {
            name = Trim(input);
            if (name.Length < 2)
                return Error.NAME_TOO_SHORT;
            if (input.Length > 16)
                return Error.NAME_TOO_LONG;
            if (player.GetBanInformation().IsAllianceModificationDisabled(now) ||
                !WordCensorUtil.IsValidMessage(StringUtil.RemoveMultipleSpaces(name)))
                return Error.INVALID_NAME;

            int state = player.GetNameChangeState();
            if (state == -1)
                return 0;

            LogicGlobals globals = LogicDataTables.GetGlobals();
            if (player.GetTownHallLevel() < globals.GetEnableNameChangeTownHallLevel())
                return Error.NAME_TH_LEVEL_TOO_LOW;
            if (state < 0 || !globals.EnableNameChange() || name == player.GetName() ||
                (long)lastChange + globals.GetNameChangeCooldownSeconds() > now)
                return Error.NAME_ALREADY_CHANGED;

            int cost = globals.GetNameChangeGemCost(state);
            if (cost < 0 || cost > player.GetDiamonds() ||
                cost > 0 && !LogicDataTables.GetGlobalByName("PAID_NAME_CHANGES_ENABLED", null).GetBooleanValue())
                return Error.NAME_ALREADY_CHANGED;

            return 0;
        }
    }
}
