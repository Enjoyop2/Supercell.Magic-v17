using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicDeco : LogicGameObject
	{
		// The look of a decoration that has several.
		private int i_animationIndex;

		public LogicDeco(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			AddComponent(new LogicLayoutComponent(this));
		}

		public void OnDecoPlaced()
		{
			m_level.GetOfferManager().RefreshStatus();
		}

		public LogicDecoData GetDecoData()
		{
			return (LogicDecoData)m_data;
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			base.Save(jsonObject, villageType);
			jsonObject.Put("ai", new LogicJSONNumber(i_animationIndex));
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			base.SaveToSnapshot(jsonObject, layoutId, saveState);
			jsonObject.Put("ai", new LogicJSONNumber(i_animationIndex));
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);
			i_animationIndex = LogicJSONHelper.GetInt(jsonObject, "ai", 0);
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			base.LoadFromSnapshot(jsonObject, loadState);
			i_animationIndex = LogicJSONHelper.GetInt(jsonObject, "ai", 0);
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.DECO;
		}

		public override int GetWidthInTiles()
		{
			return GetDecoData().GetWidth();
		}

		public override int GetHeightInTiles()
		{
			return GetDecoData().GetHeight();
		}

		public override int PassableSubtilesAtEdge()
		{
			return GetDecoData().GetPassableSubtilesAtEdge();
		}

		public override bool IsPassable()
		{
			// v17.360.13 LogicDeco::isPassable (0x100AF8D28)
			LogicDecoData data = GetDecoData();

			return data.IsFadedAndPassableInCombat() && m_level.IsInCombatState() || data.IsPassable();
		}

		public bool IsStoringAllowed()
		{
			// v17.360.13 LogicDeco::isStoringAllowed (0x100AF8F64)
			return !IsCapitalObject();
		}

		public void SetSelectedAnimIndex(int index)
		{
			i_animationIndex = index;
		}

		public int GetSelectedAnimIndex()
		{
			return i_animationIndex;
		}
	}
}