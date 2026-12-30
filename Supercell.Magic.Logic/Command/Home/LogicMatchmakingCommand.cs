using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Battle
{
	public sealed class LogicMatchmakingCommand : LogicCommand
	{
		private LogicResourceData m_buyResourceData;
		private int i_buyResourceCount;

		public override void Decode(ByteStream stream)
		{
			m_buyResourceData = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
			i_buyResourceCount = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			ByteStreamHelper.WriteDataReference(encoder, m_buyResourceData);
			encoder.WriteInt(i_buyResourceCount);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.MATCHMAKING;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_buyResourceData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicMatchmakingCommand::execute (0x1008876EC)
			if (level.GetValue1296() != null)
			{
				return -11;
			}

			if (level.GetVillageType() != 0)
			{
				return -32;
			}

			if (level.GetState() != 1 && level.GetState() != 2)
			{
				return -3;
			}

			if (level.GetState() == 2 && !level.GetGameMode().IsInAttackPreparationMode())
			{
				return -22;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar.IsPVPOnAntiSpamCooldown())
			{
				return 142;
			}

			int buyResourceCount = playerAvatar.GetMatchmakingType() == 1 ? 0 : i_buyResourceCount;

			if (m_buyResourceData != null && buyResourceCount > 0 && !m_buyResourceData.IsPremiumCurrency())
			{
				int cost = LogicGamePlayUtil.GetResourceDiamondCost(buyResourceCount, m_buyResourceData);

				if (playerAvatar.GetUnusedResourceCap(m_buyResourceData) < buyResourceCount)
				{
					return -1;
				}

				if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
				{
					return -2;
				}

				playerAvatar.UseDiamonds(cost);
				playerAvatar.GetChangeListener()
							.DiamondPurchaseMade(5, m_buyResourceData.GetGlobalID(), buyResourceCount, cost, level.GetVillageType());
				playerAvatar.CommodityCountChangeHelper(0, m_buyResourceData, buyResourceCount);
			}

			level.GetGameListener().MatchmakingCommandExecuted();
			return 0;
		}
	}
}