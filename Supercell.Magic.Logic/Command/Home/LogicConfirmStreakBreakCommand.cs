namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicConfirmStreakBreakCommand : LogicCommand
    {
        private bool m_continueStreak;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_continueStreak = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_continueStreak);
        }

        public override int Execute(LogicLevel level)
        {
            LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

            if (streakEventManager.GetEvent() == null)
            {
                return -1;
            }

            if (this.m_continueStreak)
            {
                LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
                int cost = streakEventManager.GetContinueStreakGemCost();

                if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
                {
                    return -3;
                }

                playerAvatar.UseDiamonds(cost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(30, streakEventManager.GetEvent().GetId(), streakEventManager.GetCurrentStreakTier(), cost, level.GetVillageType());
            }

            streakEventManager.StreakBreakSeen(this.m_continueStreak);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CONFIRM_STREAK_BREAK;
        }
    }
}
