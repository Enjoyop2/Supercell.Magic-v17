using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cc650c / 0x100cc6644.</summary>
	public sealed class AllianceWarAttackVillageHiddenObjectDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22804;

		private LogicJSONArray m_buildingList;
		private LogicJSONArray m_trapList;
		private LogicArrayList<LogicUnitSlot> m_unitList;

		public AllianceWarAttackVillageHiddenObjectDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			string buildingListJson = m_stream.ReadInt() >= 0 ? m_stream.ReadString(900000) : null;
			m_buildingList = string.IsNullOrEmpty(buildingListJson) ? null : LogicJSONParser.ParseArray(buildingListJson);

			string trapListJson = m_stream.ReadInt() >= 0 ? m_stream.ReadString(900000) : null;
			m_trapList = string.IsNullOrEmpty(trapListJson) ? null : LogicJSONParser.ParseArray(trapListJson);

			int count = m_stream.ReadInt();

			m_unitList = null;

			if (count >= 0)
			{
				m_unitList = new LogicArrayList<LogicUnitSlot>();

				for (int i = 0; i < count; i++)
				{
					LogicUnitSlot entry = new LogicUnitSlot(null, 0, 0);
					entry.Decode(m_stream);
					m_unitList.Add(entry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_buildingList?.Size() ?? -1);

			if (m_buildingList != null)
			{
				m_stream.WriteString(LogicJSONParser.CreateJSONString(m_buildingList, 1024));
			}

			m_stream.WriteInt(m_trapList?.Size() ?? -1);

			if (m_trapList != null)
			{
				m_stream.WriteString(LogicJSONParser.CreateJSONString(m_trapList, 1024));
			}

			m_stream.WriteInt(m_unitList?.Size() ?? -1);

			if (m_unitList != null)
			{
				for (int i = 0; i < m_unitList.Size(); i++)
				{
					m_unitList[i].Encode(m_stream);
				}
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_buildingList = null;
			m_trapList = null;
			m_unitList = null;
		}

		public LogicJSONArray RemoveBuildingList()
		{
			LogicJSONArray value = m_buildingList;
			m_buildingList = null;
			return value;
		}

		public void SetBuildingList(LogicJSONArray value) => m_buildingList = value;

		public LogicJSONArray RemoveTrapList()
		{
			LogicJSONArray value = m_trapList;
			m_trapList = null;
			return value;
		}

		public void SetTrapList(LogicJSONArray value) => m_trapList = value;

		public LogicArrayList<LogicUnitSlot> RemoveUnitList()
		{
			LogicArrayList<LogicUnitSlot> value = m_unitList;
			m_unitList = null;
			return value;
		}

		public void SetUnitList(LogicArrayList<LogicUnitSlot> value) => m_unitList = value;
	}
}