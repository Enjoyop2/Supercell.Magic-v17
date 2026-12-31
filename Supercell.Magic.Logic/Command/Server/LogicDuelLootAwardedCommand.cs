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

    public class LogicDuelLootAwardedCommand : LogicServerCommand
    {
        private int m_goldCount;
        private int m_elixirCount;
        private int m_bonusGoldCount;
        private int m_bonusElixirCount;
        private int m_unused56;
        private int m_unused24;

        private bool m_addToLootCart;

        private LogicLong m_matchId;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_goldCount = stream.ReadVInt();
            this.m_elixirCount = stream.ReadVInt();
            this.m_bonusGoldCount = stream.ReadVInt();
            this.m_bonusElixirCount = stream.ReadVInt();
            this.m_unused56 = stream.ReadVInt();
            this.m_unused24 = stream.ReadInt();
            this.m_matchId = stream.ReadLong();
            this.m_addToLootCart = stream.ReadBoolean();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_goldCount);
            encoder.WriteVInt(this.m_elixirCount);
            encoder.WriteVInt(this.m_bonusGoldCount);
            encoder.WriteVInt(this.m_bonusElixirCount);
            encoder.WriteVInt(this.m_unused56);
            encoder.WriteInt(this.m_unused24);
            encoder.WriteLong(this.m_matchId);
            encoder.WriteBoolean(this.m_addToLootCart);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_addToLootCart)
            {
                LogicVillageObject lootCart = level.GetGameObjectManagerAt(1).GetLootCart();

                if (lootCart == null)
                {
                    Debugger.Warning("No loot cart found to put bb defence rewards into.");
                    return -3;
                }

                LogicSafeResourceStorageComponent safeResourceStorageComponent = lootCart.GetSafeResourceStorageComponent();
                if (safeResourceStorageComponent == null)
                    return -2;
                LogicResourceData elixir2Data = LogicDataTables.GetElixir2Data();

                safeResourceStorageComponent.SetCount(elixir2Data, safeResourceStorageComponent.GetCount(elixir2Data) + this.m_elixirCount);
                return 0;
            }

            return level.GetPlayerAvatar() != null ? 0 : -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.DUEL_LOOT_AWARDED;
        }

        public void SetDatas(int goldCount, int elixirCount, int bonusGoldCount, int bonusElixirCount, LogicLong matchId)
        {
            this.m_goldCount = goldCount;
            this.m_elixirCount = elixirCount;
            this.m_bonusGoldCount = bonusGoldCount;
            this.m_bonusElixirCount = bonusElixirCount;
            this.m_matchId = matchId;
        }
    }
}