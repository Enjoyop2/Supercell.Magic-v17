using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Gives a pet to a hero, or takes the pet away.</summary>
	public sealed class LogicChangePetCommand : LogicCommand
	{
		private LogicPetData m_petData;
		private LogicHeroData m_heroData;

		public LogicChangePetCommand()
		{
		}

		internal LogicChangePetCommand(LogicHeroData hero, LogicPetData pet)
		{
			m_heroData = hero;
			m_petData = pet;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_petData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET) as LogicPetData;
			m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_petData);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHANGE_PET;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicChangePetCommand::execute (0x10084ADF8)
			if (m_heroData == null)
			{
				return -1;
			}

			if (level.GetGameObjectManagerAt(0).GetPetShop() == null)
			{
				return -3;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar.GetHeroState(m_heroData) == 0)
			{
				return -8;
			}

			if (playerAvatar.GetPet(m_heroData, false) == m_petData)
			{
				return -4;
			}

			if (m_petData != null)
			{
				if (m_petData.IsSecondaryTroop() || m_petData.IsDeprecated() || m_petData.IsEnableByCalendar())
				{
					return -2;
				}

				if (playerAvatar.GetPetShopLevel() < m_petData.GetRequiredLaboratoryLevel(0))
				{
					return -5;
				}

				if (m_petData.GetVillageType() != m_heroData.GetVillageType())
				{
					return -6;
				}

				for (LogicHeroData hero = playerAvatar.GetHeroForPet(m_petData); hero != null; hero = playerAvatar.GetHeroForPet(m_petData))
				{
					playerAvatar.SetPet(hero, 0);
					playerAvatar.GetChangeListener().CommodityCountChanged(112, hero, 0);
				}
			}

			int petId = m_petData?.GetGlobalID() ?? 0;

			playerAvatar.SetPet(m_heroData, petId);
			playerAvatar.GetChangeListener().CommodityCountChanged(112, m_heroData, petId);
			level.GetGameListener().OnPetChanged(m_heroData, m_petData);
			return 0;
		}
	}
}