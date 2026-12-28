namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicStartForgeCommand : LogicCommand
    {
        private LogicForgeData m_forgeData;
        private int m_slot;

        public LogicStartForgeCommand()
        {
        }

        internal LogicStartForgeCommand(int slot, LogicForgeData data)
        {
            this.m_slot = slot;
            this.m_forgeData = data;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_forgeData = (LogicForgeData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.FORGE);
            this.m_slot = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_forgeData);
            encoder.WriteVInt(this.m_slot);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_FORGE;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_forgeData = null;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            LogicForge forge = level.GetForge();

            if (!forge.IsUnlocked())
            {
                return -2;
            }

            // The native code trusts the client that the slot is not negative and that the data exists.
            if (this.m_slot < 0 || this.m_slot >= LogicForge.SLOT_COUNT)
            {
                return -3;
            }

            if (this.m_forgeData == null || !forge.CanStartCrafting(this.m_slot, this.m_forgeData))
            {
                return -4;
            }

            if (this.m_slot >= 1)
            {
                int cost = this.m_forgeData.GetCost(this.m_forgeData.GetTier(level), level);

                if (this.m_slot == LogicForge.BATTLE_PASS_SLOT)
                {
                    if (playerAvatar.GetVariableByName("PassPerkAutoForge") <= 0)
                    {
                        return -6;
                    }

                    cost -= cost * LogicDataTables.GetGlobals().GetBattlePassAutoForgeSlotDiscountPercentage() / 100;
                }

                if (!playerAvatar.HasEnoughResources(this.m_forgeData.GetCostResource(), cost, true, this, false))
                {
                    return -6;
                }

                // The slot of the season pass works without a builder.
                if (this.m_slot != LogicForge.BATTLE_PASS_SLOT && !level.HasFreeWorkers(this, level.GetVillageType()))
                {
                    return -7;
                }
            }

            forge.StartCrafting(this.m_slot, this.m_forgeData);
            return 0;
        }

        public LogicForgeData GetForgeData()
        {
            return this.m_forgeData;
        }
    }
}
