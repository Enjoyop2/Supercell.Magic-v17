using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicDuelLootAwardedCommand : LogicServerCommand
	{
		private int m_goldCount;
		private int m_elixirCount;
		private int m_bonusGoldCount;
		private int m_bonusElixirCount;
		// On the wire at offsets 56 and 24, never read by Game.i64.
		private int m_unused56;
		private int m_unused24;

		private bool m_addToLootCart;

		private LogicLong m_matchId;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			m_goldCount = stream.ReadVInt();
			m_elixirCount = stream.ReadVInt();
			m_bonusGoldCount = stream.ReadVInt();
			m_bonusElixirCount = stream.ReadVInt();
			m_unused56 = stream.ReadVInt();
			m_unused24 = stream.ReadInt();
			m_matchId = stream.ReadLong();
			m_addToLootCart = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_goldCount);
			encoder.WriteVInt(m_elixirCount);
			encoder.WriteVInt(m_bonusGoldCount);
			encoder.WriteVInt(m_bonusElixirCount);
			encoder.WriteVInt(m_unused56);
			encoder.WriteInt(m_unused24);
			encoder.WriteLong(m_matchId);
			encoder.WriteBoolean(m_addToLootCart);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			if (m_addToLootCart)
			{
				LogicVillageObject lootCart = level.GetGameObjectManagerAt(1).GetLootCart();

				if (lootCart == null)
				{
					Debugger.Warning("No loot cart found to put bb defence rewards into.");
					return -3;
				}

				LogicSafeResourceStorageComponent safeResourceStorageComponent = lootCart.GetSafeResourceStorageComponent();
				LogicResourceData elixir2Data = LogicDataTables.GetElixir2Data();

				safeResourceStorageComponent.SetCount(elixir2Data, safeResourceStorageComponent.GetCount(elixir2Data) + m_elixirCount);
				return 0;
			}

			return level.GetPlayerAvatar() != null ? 0 : -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.DUEL_LOOT_AWARDED;
		}

		public void SetDatas(int goldCount, int elixirCount, int bonusGoldCount, int bonusElixirCount, LogicLong matchId)
		{
			m_goldCount = goldCount;
			m_elixirCount = elixirCount;
			m_bonusGoldCount = bonusGoldCount;
			m_bonusElixirCount = bonusElixirCount;
			m_matchId = matchId;
		}
	}
}