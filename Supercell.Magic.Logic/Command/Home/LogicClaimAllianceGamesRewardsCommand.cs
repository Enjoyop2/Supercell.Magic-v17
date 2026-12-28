namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class LogicClaimAllianceGamesRewardsCommand : LogicCommand
    {
        private readonly LogicArrayList<int> m_chosenIndices = new LogicArrayList<int>();
        private readonly LogicArrayList<bool> m_chosenGemAlternatives = new LogicArrayList<bool>();

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_chosenGemAlternatives.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.m_chosenGemAlternatives.Add(stream.ReadBoolean());
            }

            this.m_chosenIndices.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.m_chosenIndices.Add(stream.ReadVInt());
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_chosenGemAlternatives.Size());

            for (int i = 0; i < this.m_chosenGemAlternatives.Size(); i++)
            {
                encoder.WriteBoolean(this.m_chosenGemAlternatives[i]);
            }

            encoder.WriteVInt(this.m_chosenIndices.Size());

            for (int i = 0; i < this.m_chosenIndices.Size(); i++)
            {
                encoder.WriteVInt(this.m_chosenIndices[i]);
            }
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_chosenIndices.Size() != this.m_chosenGemAlternatives.Size())
            {
                return -2;
            }

            return level.GetAllianceGamesManager().ClaimRewards(this.m_chosenIndices, this.m_chosenGemAlternatives) ? 0 : -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS;
        }
    }
}
