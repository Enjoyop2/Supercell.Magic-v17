using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicStartForgeCommand : LogicCommand
	{
		private LogicForgeData m_forgeData;
		private int i_slot;

		public LogicStartForgeCommand()
		{
		}

		internal LogicStartForgeCommand(int slot, LogicForgeData data)
		{
			i_slot = slot;
			m_forgeData = data;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_forgeData = (LogicForgeData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.FORGE);
			i_slot = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_forgeData);
			encoder.WriteVInt(i_slot);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.START_FORGE;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_forgeData = null;
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			LogicForge forge = level.GetForge();

			if (!forge.IsUnlocked())
			{
				return -2;
			}

			// The native code trusts the client that the slot is not negative and that the data exists.
			if (i_slot < 0 || i_slot >= LogicForge.SLOT_COUNT)
			{
				return -3;
			}

			if (m_forgeData == null || !forge.CanStartCrafting(i_slot, m_forgeData))
			{
				return -4;
			}

			if (i_slot >= 1)
			{
				int cost = m_forgeData.GetCost(m_forgeData.GetTier(level), level);

				if (i_slot == LogicForge.BATTLE_PASS_SLOT)
				{
					if (playerAvatar.GetVariableByName("PassPerkAutoForge") <= 0)
					{
						return -6;
					}

					cost -= cost * LogicDataTables.GetGlobals().GetBattlePassAutoForgeSlotDiscountPercentage() / 100;
				}

				if (!playerAvatar.HasEnoughResources(m_forgeData.GetCostResource(), cost, true, this, false))
				{
					return -6;
				}

				// The slot of the season pass works without a builder.
				if (i_slot != LogicForge.BATTLE_PASS_SLOT && !level.HasFreeWorkers(this, level.GetVillageType()))
				{
					return -7;
				}
			}

			forge.StartCrafting(i_slot, m_forgeData);
			return 0;
		}

		public LogicForgeData GetForgeData()
		{
			return m_forgeData;
		}
	}
}