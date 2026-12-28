namespace Supercell.Magic.Logic.Command.Home
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpTrainingCommand : LogicCommand
    {
        private int m_unitType;

        public LogicSpeedUpTrainingCommand()
        {
            // LogicSpeedUpTrainingCommand.
        }

        public override void Decode(ByteStream stream)
        {
            this.m_unitType = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_unitType);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_TRAINING;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
                        if (level.GetVillageType() != 0)
                        {
                            return -32;
                        }

                        LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(this.m_unitType);

                        if (production == null)
                        {
                            return -22;
                        }

                        LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
                        int speedUpCost = production.GetSpeedUpCost();
                        int tutorialCost = LogicDataTables.GetGlobals().GetTutorialTrainingSpeedUpCost();

                        if (!level.GetMissionManager().IsTutorialCompleted() && tutorialCost >= 0 && speedUpCost > 0)
                        {
                            speedUpCost = tutorialCost;
                        }

                        if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, level))
                        {
                            return -1;
                        }

                        int unitCount = 0;

                        for (int i = 0; i < production.GetSlotCount(); i++)
                        {
                            unitCount += production.GetTrainingCount(i);
                        }

                        playerAvatar.UseDiamonds(speedUpCost);
                        production.SpeedUp();
                        playerAvatar.GetChangeListener().DiamondPurchaseMade(this.m_unitType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL ? 7 : 2, 0, unitCount, speedUpCost,
                                                                             level.GetVillageType());
                        return 0;
        }
    }
}