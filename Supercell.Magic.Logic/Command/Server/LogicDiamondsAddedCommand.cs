using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicDiamondsAddedCommand : LogicServerCommand
	{
		private bool b_freeDiamonds;
		private bool b_bundlePackage;
		// Game.i64 only hands the "unused" fields, named by their offset, to an avatar listener that ignores them.
		private bool b_unused96;

		private int i_source;
		private int i_diamondsCount;
		private int i_billingPackageId;
		private int i_unused48;
		private int i_unused52;
		private int i_unused56;
		private int i_unused80;
		private int i_totalSpend;
		private int i_unused88;
		private int i_totalSpendScid;

		private long m_unused104;

		private string s_transactionId;
		private string s_unused64;

		public void SetData(bool free, int diamondCount, int billingPackage, bool bundlePackage, int source, string transactionId)
		{
			b_freeDiamonds = free;
			i_diamondsCount = diamondCount;
			i_billingPackageId = billingPackage;
			b_bundlePackage = bundlePackage;
			i_source = source;
			s_transactionId = transactionId;
		}

		public bool GetFreeDiamonds() => b_freeDiamonds;
		public string GetTransactionId() => s_transactionId;
		public int GetTotalSpend() => i_totalSpend;
		public int GetTotalSpendScid() => i_totalSpendScid;
		public void SetTotalSpend(int value) => i_totalSpend = value;
		public void SetTotalSpendScid(int value) => i_totalSpendScid = value;

		public override void Destruct()
		{
			base.Destruct();
			s_transactionId = null;
		}

		public override void Decode(ByteStream stream)
		{
			i_source = stream.ReadVInt();
			b_freeDiamonds = stream.ReadBoolean();
			i_diamondsCount = stream.ReadInt();
			i_billingPackageId = stream.ReadInt();
			b_bundlePackage = stream.ReadBoolean();
			s_transactionId = stream.ReadString(900000);
			i_unused48 = stream.ReadVInt();
			i_unused52 = stream.ReadVInt();
			i_unused56 = stream.ReadVInt();
			s_unused64 = stream.ReadStringReference(900000);
			i_unused80 = stream.ReadVInt();
			i_totalSpend = stream.ReadVInt();
			i_unused88 = stream.ReadVInt();
			i_totalSpendScid = stream.ReadVInt();
			b_unused96 = stream.ReadBoolean();
			m_unused104 = stream.ReadLongLong();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_source);
			encoder.WriteBoolean(b_freeDiamonds);
			encoder.WriteInt(i_diamondsCount);
			encoder.WriteInt(i_billingPackageId);
			encoder.WriteBoolean(b_bundlePackage);
			encoder.WriteString(s_transactionId);
			encoder.WriteVInt(i_unused48);
			encoder.WriteVInt(i_unused52);
			encoder.WriteVInt(i_unused56);
			encoder.WriteStringReference(s_unused64 ?? string.Empty);
			encoder.WriteVInt(i_unused80);
			encoder.WriteVInt(i_totalSpend);
			encoder.WriteVInt(i_unused88);
			encoder.WriteVInt(i_totalSpendScid);
			encoder.WriteBoolean(b_unused96);
			encoder.WriteLongLong(m_unused104);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.SetDiamonds(playerAvatar.GetDiamonds() + i_diamondsCount);
				playerAvatar.GetChangeListener().FreeDiamondsAdded(i_diamondsCount, 0);

				if (b_freeDiamonds)
				{
					int freeDiamonds = playerAvatar.GetFreeDiamonds();

					if (i_diamondsCount < 0)
					{
						if (freeDiamonds > playerAvatar.GetDiamonds())
						{
							playerAvatar.SetFreeDiamonds(playerAvatar.GetDiamonds());
						}
					}
					else
					{
						playerAvatar.SetFreeDiamonds(freeDiamonds + i_diamondsCount);
					}
				}
				else
				{
					if (i_billingPackageId > 0)
					{
						LogicBillingPackageData billingPackageData = (LogicBillingPackageData)LogicDataTables.GetDataById(i_billingPackageId, LogicDataType.BILLING_PACKAGE);

						if (billingPackageData != null)
						{
							if (billingPackageData.IsRED() && !b_bundlePackage)
							{
								int redPackageState = playerAvatar.GetRedPackageState();
								int newRedPackageState = redPackageState | 0x10;

								if ((redPackageState & 3) != 3)
								{
									newRedPackageState = (int)(newRedPackageState & 0xFFFFFFFC);
								}

								playerAvatar.SetRedPackageState(newRedPackageState);
							}
						}
					}

					playerAvatar.AddCumulativePurchasedDiamonds(i_diamondsCount);
					playerAvatar.SetTotalSpend(i_totalSpend);
					playerAvatar.SetTotalSpendScid(i_totalSpendScid);
					level.GetGameListener().DiamondsBought();
				}

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.DIAMONDS_ADDED;
		}
	}
}