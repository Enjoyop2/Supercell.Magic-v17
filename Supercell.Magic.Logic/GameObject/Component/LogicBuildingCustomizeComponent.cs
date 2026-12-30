using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>v17.360.13 LogicBuildingCustomizeComponent: the parts that a player chose for the house. Only capital houses have them.</summary>
	public class LogicBuildingCustomizeComponent : LogicComponent
	{
		private readonly LogicArrayList<LogicBuildingPartData> m_parts;

		private LogicBuildingPartLayoutData m_layout;

		public LogicBuildingCustomizeComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_parts = new LogicArrayList<LogicBuildingPartData>();
			m_layout = ((LogicBuilding)gameObject).GetBuildingData().GetPartsLayout();
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.BUILDING_CUSTOMIZE;
		}

		public LogicArrayList<LogicBuildingPartData> GetParts()
		{
			return m_parts;
		}

		public void ClearParts()
		{
			m_parts.Clear();
		}

		/// <summary>Every slot of the house gets the part from the list, or the default part of the slot.</summary>
		public void SetParts(LogicArrayList<LogicData> parts)
		{
			// v17.360.13 LogicBuildingCustomizeComponent::setParts
			m_parts.Clear();

			for (int i = 0; i < parts.Size(); i++)
			{
				if (((LogicBuildingPartData)parts[i]).GetLayout() != m_layout)
				{
					Debugger.Error("Trying to set parts with differing layouts.");
					return;
				}
			}

			for (int i = 0; i < m_layout.GetSlotCount(); i++)
			{
				LogicBuildingPartData slotPart = m_layout.GetDefaultPart(i);

				for (int j = 0; j < parts.Size(); j++)
				{
					LogicBuildingPartData part = (LogicBuildingPartData)parts[j];

					if (part.GetSlotIndex() == i)
					{
						slotPart = part;
						break;
					}
				}

				m_parts.Add(slotPart);
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			LogicJSONArray partArray = new LogicJSONArray(m_parts.Size());

			for (int i = 0; i < m_parts.Size(); i++)
			{
				partArray.Add(new LogicJSONNumber(m_parts[i].GetGlobalID()));
			}

			jsonObject.Put("layout", new LogicJSONNumber(m_layout.GetGlobalID()));
			jsonObject.Put("parts", partArray);
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			Save(jsonObject, m_parent.GetVillageType());
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			m_parts.Clear();

			if (LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "layout", 0)) is LogicBuildingPartLayoutData layout)
			{
				m_layout = layout;
			}

			LogicJSONArray partArray = jsonObject.GetJSONArray("parts");

			for (int i = 0; partArray != null && i < partArray.Size(); i++)
			{
				if (partArray.Get(i) is LogicJSONNumber partNumber && LogicDataTables.GetDataById(partNumber.GetIntValue()) is LogicBuildingPartData part)
				{
					m_parts.Add(part);
				}
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			Load(jsonObject);
		}
	}
}