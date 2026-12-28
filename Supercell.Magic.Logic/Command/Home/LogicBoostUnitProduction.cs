namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBoostUnitProduction : LogicCommand
    {
        private int m_productionType;
        private int m_boostResource;

        public LogicBoostUnitProduction()
        {
            // LogicBoostUnitProduction.
        }

        public override void Decode(ByteStream stream)
        {
            this.m_productionType = stream.ReadInt();
            this.m_boostResource = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_productionType);
            encoder.WriteInt(this.m_boostResource);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BOOST_UNIT_PRODUCTION;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBoostUnitProduction::execute
            if (level.GetVillageType() != 0)
            {
                return -32;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_boostResource == 1)
            {
                LogicBoosterData boosterData = LogicDataTables.GetTrainingBoosterData();

                if (boosterData == null)
                {
                    return -62;
                }

                int boosterCost = LogicGamePlayUtil.GetBoosterCostForTraining(level);

                if (!playerAvatar.HasEnoughBoosters(boosterData, boosterCost, false, level))
                {
                    return -61;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
                LogicGamePlayUtil.BoostAllProduction(level, -1);
                LogicGamePlayUtil.BoostAllHeroes(level, -1);
                return 0;
            }

            if (this.m_boostResource != 0)
            {
                return -63;
            }

            LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(this.m_productionType);

            if (production == null)
            {
                return -60;
            }

            if (!production.CanBeBoosted())
            {
                return -1;
            }

            int cost = production.GetBoostCost();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -2;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(this.m_productionType != 0 ? 15 : 14, 0, 0, cost, level.GetVillageType());
            production.Boost(production.GetMaxBoostTimeSecs(), false);
            LogicGamePlayUtil.RefreshProductionBuildings(level);
            return 0;
        }
    }
}