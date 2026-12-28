namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed partial class LogicDebugCommand
    {
        private static void LoadTestStartOfferPurchase(LogicLevel level)
        {
            LogicArrayList<LogicOffer> offers = level.GetOfferManager().GetActiveOffers();
            if (offers == null)
                return;

            LogicArrayList<LogicOffer> available = new LogicArrayList<LogicOffer>();
            for (int i = 0; i < offers.Size(); i++)
            {
                if (offers[i].IsAvailable())
                    available.Add(offers[i]);
            }

            if (available.Size() > 0)
            {
                int index = level.GetLogicTime().GetTick() % available.Size();
                LogicStartOfferPurchaseCommand.StartPurchase(level, available[index].GetUid(), false);
            }
        }

        private static void ChangeAntiSpamCooldown(LogicLevel level, int variableId, int seconds)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            int until = LogicMath.Max(avatar.GetVariableById(variableId), level.GetGameMode().GetCurrentTime());
            avatar.SetVariableById(variableId, until + seconds);
        }
    }
}
