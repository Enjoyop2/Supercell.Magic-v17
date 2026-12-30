using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicBuyResourcesCommand : LogicCommand
	{
		private LogicCommand m_command;
		private LogicResourceData m_resourceData;
		private LogicResourceData m_resource2Data;

		private int m_resourceCount;
		private int m_resource2Count;

		public LogicBuyResourcesCommand()
		{
			// LogicBuyResourcesCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_resourceCount = stream.ReadVInt();
			m_resource2Count = stream.ReadVInt();
			m_resource2Data = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
			m_resourceData = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);

			if (stream.ReadBoolean())
			{
				m_command = LogicCommandManager.DecodeCommand(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_resourceCount);
			encoder.WriteVInt(m_resource2Count);
			ByteStreamHelper.WriteDataReference(encoder, m_resource2Data);
			ByteStreamHelper.WriteDataReference(encoder, m_resourceData);
			encoder.WriteBoolean(m_command != null);

			if (m_command != null)
			{
				LogicCommandManager.EncodeCommand(encoder, m_command);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_RESOURCES;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_command != null)
			{
				m_command.Destruct();
				m_command = null;
			}

			m_resourceData = null;
			m_resource2Data = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuyResourcesCommand::execute
			if (m_resourceData != null && !m_resourceData.IsNormalResource())
			{
				return -2;
			}

			if (m_resource2Data != null && !m_resource2Data.IsNormalResource())
			{
				return -3;
			}

			if (m_resourceData == null || m_resourceCount <= 0)
			{
				return -1;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			bool buySecondResource = m_resource2Data != null && m_resource2Count > 0;

			if (playerAvatar.GetUnusedResourceCap(m_resourceData) < m_resourceCount ||
				buySecondResource && playerAvatar.GetUnusedResourceCap(m_resource2Data) < m_resource2Count)
			{
				return -1;
			}

			int resourceCost = LogicGamePlayUtil.GetResourceDiamondCost(m_resourceCount, m_resourceData);
			int resource2Cost = buySecondResource ? LogicGamePlayUtil.GetResourceDiamondCost(m_resource2Count, m_resource2Data) : 0;

			if (!playerAvatar.HasEnoughDiamonds(resourceCost + resource2Cost, true, level))
			{
				return -1;
			}

			playerAvatar.UseDiamonds(resourceCost + resource2Cost);
			playerAvatar.GetChangeListener().DiamondPurchaseMade(5, m_resourceData.GetGlobalID(), m_resourceCount, resourceCost, level.GetVillageType());

			if (buySecondResource)
			{
				playerAvatar.GetChangeListener().DiamondPurchaseMade(5, m_resource2Data.GetGlobalID(), m_resource2Count, resource2Cost, level.GetVillageType());
			}

			playerAvatar.CommodityCountChangeHelper(0, m_resourceData, m_resourceCount);

			if (buySecondResource)
			{
				playerAvatar.CommodityCountChangeHelper(0, m_resource2Data, m_resource2Count);
			}

			if (m_command != null)
			{
				int commandType = (int)m_command.GetCommandType();

				if (commandType >= 5000 && commandType < 7000)
				{
					m_command.Execute(level);
				}
			}

			return 0;
		}
	}
}