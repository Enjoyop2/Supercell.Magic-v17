namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    /// <summary>Uses a magic item that works on the whole home: the army and hero potions, the resource runes and the star jar.</summary>
    public sealed class LogicUseBoosterCommand : LogicCommand
    {
        private LogicBoosterData m_boosterData;

        public override void Decode(ByteStream stream)
        {
            this.m_boosterData = (LogicBoosterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_boosterData);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.USE_BOOSTER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUseBoosterCommand::execute (0x10095C370)
            return level.GetValue1296() != null ? -11 : this.UseBooster(level);
        }

        private int UseBooster(LogicLevel level)
        {
            if (this.m_boosterData == null)
            {
                return -1;
            }

            if (this.m_boosterData == LogicDataTables.GetMaxArmyBoosterData())
            {
                return this.StartArmyBoost(level, false);
            }

            if (this.m_boosterData.GetFillStorageResource() != null)
            {
                return this.FillStorage(level);
            }

            if (this.m_boosterData == LogicDataTables.GetHeroPotionBoosterData())
            {
                return this.StartArmyBoost(level, true);
            }

            return this.m_boosterData.IsChargeBBStarBonus() ? this.ChargeBBStarBonus(level) : -2;
        }

        private int FillStorage(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -11;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!playerAvatar.HasEnoughBoosters(this.m_boosterData, 1, false, level))
            {
                return -13;
            }

            LogicResourceData resourceData = this.m_boosterData.GetFillStorageResource();
            int count = playerAvatar.GetUnusedResourceCap(resourceData);

            if (count < 1)
            {
                return -12;
            }

            playerAvatar.CommodityCountChangeHelper(0, resourceData, count);
            playerAvatar.CommodityCountChangeHelper(0, this.m_boosterData, -1);

            return 0;
        }

        private int ChargeBBStarBonus(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -11;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!playerAvatar.HasEnoughBoosters(this.m_boosterData, 1, false, level))
            {
                return -13;
            }

            if (level.GetMissionManager().IsTutorialV2Active() || level.GetVillageType() != 1 || !playerAvatar.IsBuilderBaseStarBonusCooldownActive())
            {
                return -14;
            }

            playerAvatar.CommodityCountChangeHelper(0, this.m_boosterData, -1);
            playerAvatar.BuilderBaseStarBonusDisableCooldown();

            return 0;
        }

        private int StartArmyBoost(LogicLevel level, bool heroPotion)
        {
            int state = level.GetState();

            if (state != 1 && state != 2 && state != 5)
            {
                return -1;
            }

            LogicClientAvatar avatar = state == 1 ? level.GetPlayerAvatar() : (LogicClientAvatar) level.GetVisitorAvatar();

            if (avatar == null)
            {
                return -1;
            }

            if (state == 5)
            {
                if (heroPotion)
                {
                    avatar.SetBoosterHp(true);
                }
                else
                {
                    avatar.SetMaxedOutArmy(true);
                }

                return 0;
            }

            if (state == 2 && !level.GetGameMode().IsInAttackPreparationMode())
            {
                return -4;
            }

            if (level.GetBattleLog() == null || level.GetBattleLog().HasDeployedUnitsOrSpells())
            {
                return -1;
            }

            int cost = heroPotion ? 1 : LogicDataTables.GetGlobals().GetMaxArmyBoosterCost();

            if (heroPotion ? avatar.IsHeroPotionBoostPaused() : avatar.IsMaxArmyBoostPaused())
            {
                return -1;
            }

            if (!avatar.HasEnoughBoosters(this.m_boosterData, cost, false, null))
            {
                return -1;
            }

            if (heroPotion)
            {
                avatar.SetBoosterHp(true);
                avatar.StartHeroPotionTimer(LogicDataTables.GetGlobals().GetHeroPotionBoosterSecs());
            }
            else
            {
                avatar.SetMaxedOutArmy(true);
                avatar.StartMaxArmyTimer(LogicDataTables.GetGlobals().GetMaxArmyBoosterSecs());
            }

            avatar.CommodityCountChangeHelper(0, this.m_boosterData, -cost);

            return 0;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicUseBoosterCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            this.m_boosterData = (LogicBoosterData) LogicJSONHelper.GetDataFromObject(jsonRoot, "boo", LogicDataType.BOOSTER, null);

            if (this.m_boosterData == null)
            {
                Debugger.Error("Replay LogicUseBoosterCommand load failed! Booster is nullptr!");
            }
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "boo", this.m_boosterData);

            return jsonObject;
        }
    }
}
