using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimAllianceGamesRewardsCommand : LogicCommand
	{
		private readonly LogicArrayList<int> m_chosenIndices = new LogicArrayList<int>();
		private readonly LogicArrayList<bool> m_chosenGemAlternatives = new LogicArrayList<bool>();

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_chosenGemAlternatives.Clear();

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				m_chosenGemAlternatives.Add(stream.ReadBoolean());
			}

			m_chosenIndices.Clear();

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				m_chosenIndices.Add(stream.ReadVInt());
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_chosenGemAlternatives.Size());

			for (int i = 0; i < m_chosenGemAlternatives.Size(); i++)
			{
				encoder.WriteBoolean(m_chosenGemAlternatives[i]);
			}

			encoder.WriteVInt(m_chosenIndices.Size());

			for (int i = 0; i < m_chosenIndices.Size(); i++)
			{
				encoder.WriteVInt(m_chosenIndices[i]);
			}
		}

		public override int Execute(LogicLevel level)
		{
			if (m_chosenIndices.Size() != m_chosenGemAlternatives.Size())
			{
				return -2;
			}

			return level.GetAllianceGamesManager().ClaimRewards(m_chosenIndices, m_chosenGemAlternatives) ? 0 : -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS;
		}
	}
}