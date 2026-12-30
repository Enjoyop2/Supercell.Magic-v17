using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player buys missing resources for gems and then does what they were missing for.</summary>
	public sealed class LogicBuyMultipleResourcesCommand : LogicCommand
	{
		private const int MAX_RESOURCES = 3;

		private readonly LogicArrayList<LogicDataSlot> m_resources;
		private LogicCommand m_command;

		public LogicBuyMultipleResourcesCommand()
		{
			m_resources = new LogicArrayList<LogicDataSlot>();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			int count = stream.ReadVInt();

			if (count > LogicBuyMultipleResourcesCommand.MAX_RESOURCES)
			{
				Debugger.Error("Too many items in array decode, var:m_resources");
			}

			for (int i = 0; i < count; i++)
			{
				if (stream.ReadBoolean())
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);
					m_resources.Add(slot);
				}
			}

			m_command = stream.ReadBoolean() ? LogicCommandManager.DecodeCommand(stream) : null;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_resources.Size());

			for (int i = 0; i < m_resources.Size(); i++)
			{
				encoder.WriteBoolean(true);
				m_resources[i].Encode(encoder);
			}

			encoder.WriteBoolean(m_command != null);

			if (m_command != null)
			{
				LogicCommandManager.EncodeCommand(encoder, m_command);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_MULTIPLE_RESOURCES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuyMultipleResourcesCommand::execute (0x100831B14)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicArrayList<LogicResourceData> fullResources = new LogicArrayList<LogicResourceData>();
			int totalCost = 0;

			for (int i = 0; i < m_resources.Size(); i++)
			{
				LogicResourceData resourceData = m_resources[i].GetData() as LogicResourceData;
				int count = m_resources[i].GetCount();

				if (resourceData == null || !resourceData.IsNormalResource())
				{
					return -2;
				}

				if (count < 0)
				{
					return -3;
				}

				totalCost += LogicGamePlayUtil.GetResourceDiamondCost(count, resourceData);

				if (playerAvatar.GetUnusedResourceCap(resourceData) < count)
				{
					fullResources.Add(resourceData);
				}
			}

			if (fullResources.Size() > 0)
			{
				if (fullResources.Size() == 1)
				{
					level.GetGameListener().NotEnoughResourceStorage(fullResources[0]);
				}
				else
				{
					level.GetGameListener().NotEnoughResourceStorageGeneric();
				}

				return -4;
			}

			if (!playerAvatar.HasEnoughDiamonds(totalCost, true, level))
			{
				return -1;
			}

			playerAvatar.UseDiamonds(totalCost);

			for (int i = 0; i < m_resources.Size(); i++)
			{
				LogicResourceData resourceData = (LogicResourceData)m_resources[i].GetData();
				int count = m_resources[i].GetCount();

				playerAvatar.GetChangeListener().DiamondPurchaseMade(5, resourceData.GetGlobalID(), count, LogicGamePlayUtil.GetResourceDiamondCost(count, resourceData), level.GetVillageType());
				playerAvatar.CommodityCountChangeHelper(0, resourceData, count);
			}

			if (m_command == null)
			{
				level.GetGameListener().ResourcesBought(m_resources);
			}
			else if ((int)m_command.GetCommandType() >= 5000 && (int)m_command.GetCommandType() < 7000)
			{
				m_command.Execute(level);
			}

			return 0;
		}
	}
}