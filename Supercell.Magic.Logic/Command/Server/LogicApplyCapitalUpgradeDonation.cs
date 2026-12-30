using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>A member has paid for an upgrade in the Clan Capital.</summary>
	public sealed class LogicApplyCapitalUpgradeDonation : LogicServerCommand
	{
		private int i_value48;
		private AllianceCapitalUpgradeEntry m_upgradeEntry;
		private string s_value32;

		public void SetValue48(int value) => i_value48 = value;
		public void SetValue32(string value) => s_value32 = value;
		public void SetUpgradeEntry(AllianceCapitalUpgradeEntry value) => m_upgradeEntry = value;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value48 = stream.ReadVInt();

			m_upgradeEntry = null;

			if (stream.ReadBoolean())
			{
				m_upgradeEntry = new AllianceCapitalUpgradeEntry();
				m_upgradeEntry.Decode(stream);
			}

			s_value32 = stream.ReadStringReference(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_value48);

			encoder.WriteBoolean(m_upgradeEntry != null);
			m_upgradeEntry?.Encode(encoder);

			encoder.WriteStringReference(s_value32);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.APPLY_CAPITAL_UPGRADE_DONATION;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicApplyCapitalUpgradeDonation::execute (0x10081CA6C)
			if (m_upgradeEntry == null)
			{
				return -1;
			}

			level.ApplyCapitalUpgrade(m_upgradeEntry, string.Empty, 0);
			level.GetGameListener()?.Slot1928(level.GetCapitalInfo());
			return 0;
		}
	}
}