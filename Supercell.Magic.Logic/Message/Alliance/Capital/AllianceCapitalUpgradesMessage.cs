using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AllianceCapitalUpgradesMessage (0x100c175a8 / 0x100c1766c).</summary>
	public sealed class AllianceCapitalUpgradesMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27381;

		private LogicArrayList<AllianceCapitalUpgradeEntry> m_value144;

		public AllianceCapitalUpgradesMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicArrayList<AllianceCapitalUpgradeEntry> GetValue144() => m_value144;

		public void SetValue144(LogicArrayList<AllianceCapitalUpgradeEntry> value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value144 = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 1024)
					Debugger.Error("Too many items in array decode.");
				m_value144 = new LogicArrayList<AllianceCapitalUpgradeEntry>();
				for (int i = 0; i < count; i++)
				{
					AllianceCapitalUpgradeEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new AllianceCapitalUpgradeEntry();
						item.Decode(m_stream);
					}
					m_value144.Add(item);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_value144 != null);
			if (m_value144 != null)
			{
				m_stream.WriteVInt(m_value144.Size());
				for (int i = 0; i < m_value144.Size(); i++)
				{
					m_stream.WriteBoolean(m_value144[i] != null);
					m_value144[i]?.Encode(m_stream);
				}
			}
		}
	}
}