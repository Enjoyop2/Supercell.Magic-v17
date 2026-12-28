namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    /// <summary>Puts the loot of a defense into the loot cart of the Builder Base.</summary>
    public sealed class LogicBuilderBaseDefenseLootAwardedCommand : LogicServerCommand
    {
        private const int BANK_MULTIPLIER = 125; // row of variables.csv

        private int m_elixirCount;
        private LogicLong m_rewardId;

        public LogicBuilderBaseDefenseLootAwardedCommand()
        {
        }

        internal LogicBuilderBaseDefenseLootAwardedCommand(LogicLong rewardId, int elixirCount)
        {
            this.m_rewardId = rewardId;
            this.m_elixirCount = elixirCount;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_elixirCount = stream.ReadVInt();
            this.m_rewardId = stream.ReadLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_elixirCount);
            encoder.WriteLong(this.m_rewardId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUILDER_BASE_DEFENSE_LOOT_AWARDED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuilderBaseDefenseLootAwardedCommand::execute (0x100984F94)
            LogicVillageObject lootCart = level.GetGameObjectManagerAt(1).GetLootCart();

            if (lootCart == null)
            {
                Debugger.Warning("No loot cart found to put bb defence rewards into.");
                return -2;
            }

            LogicSafeResourceStorageComponent storageComponent = lootCart.GetSafeResourceStorageComponent();

            if (storageComponent == null)
            {
                Debugger.Warning("BB Loot cart doesn't have a safe resource storage component.");
                return -1;
            }

            LogicResourceData elixirData = LogicDataTables.GetElixir2Data();
            int prevCount = storageComponent.GetCount(elixirData);
            int count = LogicMath.Min(prevCount + this.m_elixirCount, storageComponent.GetMax(elixirData));

            storageComponent.SetCount(elixirData, count);

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int bankMultiplier = playerAvatar.GetVariableById(LogicBuilderBaseDefenseLootAwardedCommand.BANK_MULTIPLIER);

            playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetBankedElixir2Data(), bankMultiplier * (count - prevCount));
            playerAvatar.GetChangeListener().Slot496(this.m_rewardId, count);
            return 0;
        }
    }
}
