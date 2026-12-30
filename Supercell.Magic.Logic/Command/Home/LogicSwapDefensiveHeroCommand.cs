using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSwapDefensiveHeroCommand : LogicCommand
	{
		private int m_layoutId;
		private bool m_draft;
		private int m_gameObjectId;
		private LogicHeroData m_heroData;

		public LogicSwapDefensiveHeroCommand()
		{
			m_layoutId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_draft = stream.ReadBoolean();
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			m_layoutId = stream.ReadVInt();
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_draft);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(m_layoutId);
			encoder.WriteVInt(m_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SWAP_DEFENSIVE_HERO;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_heroData = null;
		}

		/// <summary>v17.360.13 LogicSwapDefensiveHeroCommand::execute: a flag that has the hero already takes the replaced one.</summary>
		public override int Execute(LogicLevel level)
		{
			if (m_layoutId < 0 || m_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -2;
			}

			if (m_heroData == null)
			{
				return -3;
			}

			LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
			LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(m_gameObjectId);

			if (gameObject == null)
			{
				return 4;
			}

			if (gameObject.GetGameObjectType() != LogicGameObjectType.HERO_FLAG)
			{
				return -5;
			}

			if (gameObjectManager.GetHeroTavern() == null)
			{
				return -6;
			}

			if (level.GetPlayerAvatar().GetHeroState(m_heroData) == 0)
			{
				return -7;
			}

			LogicHeroFlag heroFlag = (LogicHeroFlag)gameObject;
			LogicHeroData replacedHero = heroFlag.GetDefendingHero(m_layoutId, m_draft);
			LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

			for (int i = 0; i < heroFlags.Size(); i++)
			{
				LogicHeroFlag otherFlag = (LogicHeroFlag)heroFlags[i];

				if (otherFlag.GetDefendingHero(m_layoutId, m_draft) == m_heroData)
				{
					otherFlag.SetDefendingHero(replacedHero, m_layoutId, m_draft);
					break;
				}
			}

			heroFlag.SetDefendingHero(m_heroData, m_layoutId, m_draft);
			return 0;
		}
	}
}