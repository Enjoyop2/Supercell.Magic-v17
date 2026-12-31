namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Debug;

    public static class LogicRevokeHelper
    {
        public static bool RevokeBuilding(LogicLevel level, LogicBuildingData data, int upgradeLevel)
        {
            Debugger.Warning("Revoking buildings is not supported");
            return true;
        }

        public static bool RevokeDeco(LogicLevel level, LogicDecoData data)
        {
            if (!level.UnplacedBuildingConsumed(data, 0))
            {
                LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(data.GetVillageType());
                LogicGameObject gameObject = gameObjectManager.GetFirstGameObjectByData(data);

                if (gameObject != null)
                {
                    gameObjectManager.RemoveGameObject(gameObject);
                }
            }

            return true;
        }

        public static bool RevokeResources(LogicLevel level, LogicResourceData data, int amount)
        {
            if (data == LogicDataTables.GetDiamondsData())
            {
                return LogicRevokeHelper.RevokeDiamonds(level, amount);
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (amount >= 1 && playerAvatar != null)
            {
                bool capitalResource = data == LogicDataTables.GetCapitalResourceData();
                int count = capitalResource ? playerAvatar.GetCapitalResources() : playerAvatar.GetResourceCount(data);
                int newCount = count - amount;

                if (newCount < 0 && !LogicDataTables.GetGlobals().RevokeAllowNegativeResources())
                {
                    newCount = 0;
                }

                if (newCount != count && capitalResource)
                {
                    playerAvatar.UseCapitalResource(count - newCount);
                }
                else if (newCount != count)
                {
                    playerAvatar.SetResourceCount(data, newCount);
                    playerAvatar.GetChangeListener().CommodityCountChanged(0, data, newCount);
                }
            }

            return playerAvatar != null;
        }

        public static bool RevokeDiamonds(LogicLevel level, int amount)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (amount >= 1 && playerAvatar != null)
            {
                playerAvatar.SetDiamonds(playerAvatar.GetDiamonds() - amount);

                if (playerAvatar.GetFreeDiamonds() > playerAvatar.GetDiamonds())
                {
                    playerAvatar.SetFreeDiamonds(playerAvatar.GetDiamonds());
                }

                playerAvatar.AddCumulativePurchasedDiamonds(-amount);
            }

            return playerAvatar != null;
        }

        public static bool RevokeBooster(LogicLevel level, LogicBoosterData data, int amount)
        {
            LogicAvatar playerAvatar = level.GetPlayerAvatar();

            if (amount >= 1 && playerAvatar != null)
            {
                int count = playerAvatar.GetBoosterCount(data);
                int newCount = count - amount;

                if (newCount < 0 && !LogicDataTables.GetGlobals().RevokeAllowNegativeBoosters())
                {
                    newCount = 0;
                }

                if (newCount != count)
                {
                    playerAvatar.SetBoosterCount(data, newCount);
                    playerAvatar.GetChangeListener().CommodityCountChanged(0, data, newCount);
                }
            }

            return playerAvatar != null;
        }

        public static bool RevokeSkin(LogicLevel level, LogicSkinData data)
        {
            level.RemoveSkin(data);
            return true;
        }

        public static bool RevokeScenery(LogicLevel level, LogicVillageBackgroundData data)
        {
            level.RemoveVillageBackground(data);
            return true;
        }

        public static bool RevokeBuildingPart(LogicLevel level, LogicBuildingPartData data)
        {
            Debugger.Warning("Revoking building parts is not supported");
            return true;
        }

        public static bool RevokeCharacterItem(LogicLevel level, LogicCharacterItemData data)
        {
            Debugger.Warning("Revoking character items is not supported");
            return true;
        }
    }
}
