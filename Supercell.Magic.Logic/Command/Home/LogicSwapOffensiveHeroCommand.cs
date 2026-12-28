namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Puts a hero into a place of the army that attacks.</summary>
    public sealed class LogicSwapOffensiveHeroCommand : LogicCommand
    {
        private int m_slot;
        private LogicHeroData m_heroData;

        public LogicSwapOffensiveHeroCommand()
        {
        }

        public LogicSwapOffensiveHeroCommand(LogicHeroData data, int slot)
        {
            this.m_heroData = data;
            this.m_slot = slot;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_slot = stream.ReadVInt();
            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_slot);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWAP_OFFENSIVE_HERO;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSwapOffensiveHeroCommand::execute (0x10092EB00)
            LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent == null)
            {
                return -3;
            }

            if (this.m_heroData == heroTavernComponent.GetHeroFromAttackingLineUp(this.m_slot))
            {
                return 0;
            }

            if (this.m_heroData == null)
            {
                return -4;
            }

            if (level.GetPlayerAvatar().GetHeroState(this.m_heroData) == 0)
            {
                return -5;
            }

            if (this.m_heroData.GetVillageType() != 0)
            {
                return -6;
            }

            heroTavernComponent.AddHeroToAttackingLineUp(this.m_heroData, this.m_slot);
            return 0;
        }
    }
}
