namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    /// <summary>The player takes another name. The first one is free, the next ones cost gems.</summary>
    public sealed class LogicChangeAvatarNameByUserCommand : LogicCommand
    {
        private string m_avatarName;

        public override void Decode(ByteStream stream)
        {
            this.m_avatarName = stream.ReadString(900000);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteString(this.m_avatarName);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_AVATAR_NAME_BY_USER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChangeAvatarNameByUserCommand::execute (0x10084796C)
            if (level.GetState() != 1)
            {
                return -2;
            }

            if (this.m_avatarName == null)
            {
                return -10;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            int errorCode = LogicChangeAvatarNameByUserCommand.IsNameChangeAllowed(level);

            if (errorCode != 0)
            {
                level.GetGameListener().AvatarNameChangeFailed(errorCode);
                return -3;
            }

            int nameChangeState = playerAvatar.GetNameChangeState();
            string oldName = playerAvatar.GetName();

            if (nameChangeState != -1 && oldName == this.m_avatarName)
            {
                level.GetGameListener().AvatarNameChangeFailed(11);
                return -6;
            }

            if (!playerAvatar.GetChangeListener().Slot40(this.m_avatarName))
            {
                level.GetGameListener().AvatarNameChangeFailed(8);
                return -11;
            }

            int cost = LogicDataTables.GetGlobals().GetNameChangeGemCost(nameChangeState);

            if (cost < 0)
            {
                Debugger.Error("Cost cannot be smaller than 0 at this point");
            }
            else if (cost > 0)
            {
                if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
                {
                    level.GetGameListener().AvatarNameChangeFailed(7);
                    return -5;
                }

                playerAvatar.UseDiamonds(cost);
            }

            playerAvatar.SetName(this.m_avatarName);
            playerAvatar.SetNameSetByUser(true);
            playerAvatar.SetNameChangeState(nameChangeState + 1);
            level.GetGameListener().AvatarNameChanged(nameChangeState + 1, null);
            level.SetLastNameChange(level.GetGameMode().GetCurrentTime());
            playerAvatar.GetChangeListener().Slot32(nameChangeState + 1, oldName, this.m_avatarName, cost, level.GetVillageType());
            return 0;
        }

        /// <returns>0, or the code that <see cref="LogicGameListener.AvatarNameChangeFailed" /> gets.</returns>
        public static int IsNameChangeAllowed(LogicLevel level)
        {
            // v17.360.13 LogicChangeAvatarNameByUserCommand::isNameChangeAllowed (0x100847C58)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar.IsNameChangeDisabled())
            {
                return 12;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            int nameChangeState = playerAvatar.GetNameChangeState();

            if (nameChangeState == -1)
            {
                return 0;
            }

            if (nameChangeState < 0)
            {
                return 6;
            }

            if (!globals.EnableNameChange())
            {
                return 8;
            }

            if (playerAvatar.GetTownHallLevel() < globals.GetEnableNameChangeTownHallLevel())
            {
                return 5;
            }

            if (globals.GetNameChangeGemCost(nameChangeState) < 0)
            {
                return 8;
            }

            return LogicChangeAvatarNameByUserCommand.GetNameChangeCooldownRemaining(level) > 0 ? 10 : 0;
        }

        public static int GetNameChangeCooldownRemaining(LogicLevel level)
        {
            // v17.360.13 LogicChangeAvatarNameByUserCommand::getNameChangeCooldownRemaining (0x100847E1C)
            return LogicMath.Max(level.GetLastNameChange() + LogicDataTables.GetGlobals().GetNameChangeCooldownSeconds() - level.GetGameMode().GetCurrentTime(), 0);
        }
    }
}
