using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 HomeUpdateCapitalHousePartsMessage (0x100d98258 / 0x100d982c8).</summary>
	public sealed class HomeUpdateCapitalHousePartsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19758;

		private LogicArrayList<LogicData> m_value144 = new LogicArrayList<LogicData>();

		public HomeUpdateCapitalHousePartsMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public LogicArrayList<LogicData> GetValue144() => m_value144;

		public void SetValue144(LogicArrayList<LogicData> value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value144.Clear();
			int count = m_stream.ReadVInt();
			if (count > 16)
				Debugger.Error("Too many items in array decode.");
			for (int i = 0; i < count; i++)
				m_value144.Add(ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BUILDING_PART));
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value144.Size());
			for (int i = 0; i < m_value144.Size(); i++)
				ByteStreamHelper.WriteDataReference(m_stream, m_value144[i]);
		}
	}
}