using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 SaveCapitalArmyMessage (0x100cfa154 / 0x100cfa218).</summary>
	public sealed class SaveCapitalArmyMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12387;

		private LogicArrayList<LogicDataSlot> m_preset;

		public SaveCapitalArmyMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicArrayList<LogicDataSlot> GetPreset() => m_preset;

		public void SetPreset(LogicArrayList<LogicDataSlot> value) => m_preset = value;

		public override void Decode()
		{
			base.Decode();
			m_preset = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 200)
					Debugger.Error("Too many items in array decode.");
				m_preset = new LogicArrayList<LogicDataSlot>();
				for (int i = 0; i < count; i++)
				{
					LogicDataSlot item = null;
					if (m_stream.ReadBoolean())
					{
						item = new LogicDataSlot(null, 0);
						item.Decode(m_stream);
					}
					m_preset.Add(item);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_preset != null);
			if (m_preset != null)
			{
				m_stream.WriteVInt(m_preset.Size());
				for (int i = 0; i < m_preset.Size(); i++)
				{
					m_stream.WriteBoolean(m_preset[i] != null);
					m_preset[i]?.Encode(m_stream);
				}
			}
		}
	}
}