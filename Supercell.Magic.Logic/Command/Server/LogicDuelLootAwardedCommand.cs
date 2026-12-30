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
		private int i_goldCount;
		private int i_elixirCount;
		private int i_bonusGoldCount;
		private int i_bonusElixirCount;
		// On the wire at offsets 56 and 24, never read by Game.i64.
		private int i_unused56;
		private int i_unused24;

		private bool b_addToLootCart;

		private LogicLong m_matchId;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			i_goldCount = stream.ReadVInt();
			i_elixirCount = stream.ReadVInt();
			i_bonusGoldCount = stream.ReadVInt();
			i_bonusElixirCount = stream.ReadVInt();
			i_unused56 = stream.ReadVInt();
			i_unused24 = stream.ReadInt();
			m_matchId = stream.ReadLong();
			b_addToLootCart = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_goldCount);
			encoder.WriteVInt(i_elixirCount);
			encoder.WriteVInt(i_bonusGoldCount);
			encoder.WriteVInt(i_bonusElixirCount);
			encoder.WriteVInt(i_unused56);
			encoder.WriteInt(i_unused24);
			encoder.WriteLong(m_matchId);
			encoder.WriteBoolean(b_addToLootCart);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			if (b_addToLootCart)
			{
				LogicVillageObject lootCart = level.GetGameObjectManagerAt(1).GetLootCart();

				if (lootCart == null)
				{
					Debugger.Warning("No loot cart found to put bb defence rewards into.");
					return -3;
				}

				LogicSafeResourceStorageComponent safeResourceStorageComponent = lootCart.GetSafeResourceStorageComponent();
				LogicResourceData elixir2Data = LogicDataTables.GetElixir2Data();

				safeResourceStorageComponent.SetCount(elixir2Data, safeResourceStorageComponent.GetCount(elixir2Data) + i_elixirCount);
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
			i_goldCount = goldCount;
			i_elixirCount = elixirCount;
			i_bonusGoldCount = bonusGoldCount;
			i_bonusElixirCount = bonusElixirCount;
			m_matchId = matchId;
		}
	}
}