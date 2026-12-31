namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBreakShieldCommand : LogicCommand
    {
        private int m_matchmakingType;
        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_matchmakingType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_matchmakingType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BREAK_SHIELD;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetVillageType() == 0)
            {
                if (level.GetGameListener() == null)
                    return -34;
                if (this.m_matchmakingType == 1)
                {
                    level.GetGameListener().ShieldBroken();
                    return 0;
                }
                if (this.m_matchmakingType != 0)
                    return -33;

                LogicGameMode gameMode = level.GetGameMode();

                if (gameMode.GetShieldRemainingSeconds() <= 0)
                {
                    gameMode.SetShieldRemainingSeconds(0);
                    gameMode.SetVillageGuardRemainingSeconds(0);

                    gameMode.GetLevel().GetHome().GetChangeListener().ShieldActivated(0, 0);
                }
                else
                {
                    int guardTime = gameMode.GetVillageGuardRemainingSeconds();

                    gameMode.SetShieldRemainingSeconds(0);
                    gameMode.SetVillageGuardRemainingSeconds(guardTime);
                    gameMode.SetPersonalBreakRemainingSeconds(LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds());

                    level.GetHome().GetChangeListener().ShieldActivated(0, guardTime);
                }

                return 0;
            }

            return -32;
        }
    }
}