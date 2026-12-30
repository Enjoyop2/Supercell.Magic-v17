using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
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
			m_heroData = data;
			m_slot = slot;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_slot = stream.ReadVInt();
			m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_slot);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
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

			if (m_heroData == heroTavernComponent.GetHeroFromAttackingLineUp(m_slot))
			{
				return 0;
			}

			if (m_heroData == null)
			{
				return -4;
			}

			if (level.GetPlayerAvatar().GetHeroState(m_heroData) == 0)
			{
				return -5;
			}

			if (m_heroData.GetVillageType() != 0)
			{
				return -6;
			}

			heroTavernComponent.AddHeroToAttackingLineUp(m_heroData, m_slot);
			return 0;
		}
	}
}