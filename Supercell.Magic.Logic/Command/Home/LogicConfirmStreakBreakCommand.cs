using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicConfirmStreakBreakCommand : LogicCommand
	{
		private bool b_continueStreak;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_continueStreak = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_continueStreak);
		}

		public override int Execute(LogicLevel level)
		{
			LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

			if (streakEventManager.GetEvent() == null)
			{
				return -1;
			}

			if (b_continueStreak)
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

			streakEventManager.StreakBreakSeen(b_continueStreak);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CONFIRM_STREAK_BREAK;
		}
	}
}