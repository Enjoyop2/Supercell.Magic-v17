using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicBuyDecoCommand : LogicCommand
	{
		private int i_x;
		private int i_y;
		private int i_stage;
		private LogicDecoData m_decoData;

		public LogicBuyDecoCommand()
		{
			// LogicBuyDecoCommand.
		}

		public LogicBuyDecoCommand(int x, int y, LogicDecoData decoData, int stage = 0)
		{
			i_x = x;
			i_y = y;
			i_stage = stage;
			m_decoData = decoData;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicBuyDecoCommand::decode (0x10082e4d8)
			base.Decode(stream);
			i_y = stream.ReadVInt();
			m_decoData = (LogicDecoData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.DECO);
			i_stage = stream.ReadVInt();
			i_x = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_y);
			ByteStreamHelper.WriteDataReference(encoder, m_decoData);
			encoder.WriteVInt(i_stage);
			encoder.WriteVInt(i_x);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_DECO;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_x = 0;
			i_y = 0;
			m_decoData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuyDecoCommand::execute
			int villageType = level.GetVillageType();

			if (m_decoData == null)
			{
				return -1;
			}

			if (!m_decoData.IsEnabledInVillageType(villageType) || !m_decoData.IsEnabledOnStage(i_stage))
			{
				return -32;
			}

			if (!level.IsStageUnlocked(villageType, i_stage))
			{
				return -2;
			}

			int width = m_decoData.GetWidth();
			int height = m_decoData.GetHeight();

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicResourceData buildResourceData = m_decoData.GetBuildResource();
			int buildCost = m_decoData.GetBuildCost();

			if (!m_decoData.IsInShop() || !level.IsValidPlaceForDecoration(i_x, i_y, i_stage, width, height, null) ||
				!playerAvatar.HasEnoughResources(buildResourceData, buildCost, true, this, false) || level.IsDecoCapReached(m_decoData, true))
			{
				return -1;
			}

			if (buildResourceData.IsPremiumCurrency())
			{
				playerAvatar.UseDiamonds(buildCost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(1, m_decoData.GetGlobalID(), 0, buildCost, villageType);
			}
			else
			{
				playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildCost);
			}

			LogicDeco deco = (LogicDeco)LogicGameObjectFactory.CreateGameObject(m_decoData, level, villageType, i_stage);

			deco.SetInitialPosition(i_x << 9, i_y << 9);
			level.GetGameObjectManager().AddGameObject(deco, -1);
			deco.OnDecoPlaced();

			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					LogicObstacle tallGrass = level.GetTileMap(i_stage).GetTile(i_x + i, i_y + j)?.GetTallGrass();

					if (tallGrass != null)
					{
						level.GetGameObjectManager().RemoveGameObject(tallGrass);
					}
				}
			}

			return 0;
		}
	}
}