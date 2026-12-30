using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicDiamondsAddedCommand : LogicServerCommand
	{
		private bool m_freeDiamonds;
		private bool m_bundlePackage;
		// Game.i64 only hands the "unused" fields, named by their offset, to an avatar listener that ignores them.
		private bool m_unused96;

		private int m_source;
		private int m_diamondsCount;
		private int m_billingPackageId;
		private int m_unused48;
		private int m_unused52;
		private int m_unused56;
		private int m_unused80;
		private int m_totalSpend;
		private int m_unused88;
		private int m_totalSpendScid;

		private long m_unused104;

		private string m_transactionId;
		private string m_unused64;

		public void SetData(bool free, int diamondCount, int billingPackage, bool bundlePackage, int source, string transactionId)
		{
			m_freeDiamonds = free;
			m_diamondsCount = diamondCount;
			m_billingPackageId = billingPackage;
			m_bundlePackage = bundlePackage;
			m_source = source;
			m_transactionId = transactionId;
		}

		public bool GetFreeDiamonds() => m_freeDiamonds;
		public string GetTransactionId() => m_transactionId;
		public int GetTotalSpend() => m_totalSpend;
		public int GetTotalSpendScid() => m_totalSpendScid;
		public void SetTotalSpend(int value) => m_totalSpend = value;
		public void SetTotalSpendScid(int value) => m_totalSpendScid = value;

		public override void Destruct()
		{
			base.Destruct();
			m_transactionId = null;
		}

		public override void Decode(ByteStream stream)
		{
			m_source = stream.ReadVInt();
			m_freeDiamonds = stream.ReadBoolean();
			m_diamondsCount = stream.ReadInt();
			m_billingPackageId = stream.ReadInt();
			m_bundlePackage = stream.ReadBoolean();
			m_transactionId = stream.ReadString(900000);
			m_unused48 = stream.ReadVInt();
			m_unused52 = stream.ReadVInt();
			m_unused56 = stream.ReadVInt();
			m_unused64 = stream.ReadStringReference(900000);
			m_unused80 = stream.ReadVInt();
			m_totalSpend = stream.ReadVInt();
			m_unused88 = stream.ReadVInt();
			m_totalSpendScid = stream.ReadVInt();
			m_unused96 = stream.ReadBoolean();
			m_unused104 = stream.ReadLongLong();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_source);
			encoder.WriteBoolean(m_freeDiamonds);
			encoder.WriteInt(m_diamondsCount);
			encoder.WriteInt(m_billingPackageId);
			encoder.WriteBoolean(m_bundlePackage);
			encoder.WriteString(m_transactionId);
			encoder.WriteVInt(m_unused48);
			encoder.WriteVInt(m_unused52);
			encoder.WriteVInt(m_unused56);
			encoder.WriteStringReference(m_unused64 ?? string.Empty);
			encoder.WriteVInt(m_unused80);
			encoder.WriteVInt(m_totalSpend);
			encoder.WriteVInt(m_unused88);
			encoder.WriteVInt(m_totalSpendScid);
			encoder.WriteBoolean(m_unused96);
			encoder.WriteLongLong(m_unused104);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.SetDiamonds(playerAvatar.GetDiamonds() + m_diamondsCount);
				playerAvatar.GetChangeListener().FreeDiamondsAdded(m_diamondsCount, 0);

				if (m_freeDiamonds)
				{
					int freeDiamonds = playerAvatar.GetFreeDiamonds();

					if (m_diamondsCount < 0)
					{
						if (freeDiamonds > playerAvatar.GetDiamonds())
						{
							playerAvatar.SetFreeDiamonds(playerAvatar.GetDiamonds());
						}
					}
					else
					{
						playerAvatar.SetFreeDiamonds(freeDiamonds + m_diamondsCount);
					}
				}
				else
				{
					if (m_billingPackageId > 0)
					{
						LogicBillingPackageData billingPackageData = (LogicBillingPackageData)LogicDataTables.GetDataById(m_billingPackageId, LogicDataType.BILLING_PACKAGE);

						if (billingPackageData != null)
						{
							if (billingPackageData.IsRED() && !m_bundlePackage)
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

					playerAvatar.AddCumulativePurchasedDiamonds(m_diamondsCount);
					playerAvatar.SetTotalSpend(m_totalSpend);
					playerAvatar.SetTotalSpendScid(m_totalSpendScid);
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