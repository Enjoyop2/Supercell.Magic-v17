using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableScaledResource : LogicDeliverable
	{
		private LogicResourceData m_scaledResourceData;
		private int i_scaledResourceMultiplier;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_scaledResourceMultiplier = stream.ReadVInt();
			m_scaledResourceData = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_scaledResourceMultiplier);
			ByteStreamHelper.WriteDataReference(encoder, m_scaledResourceData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "scaledResource", m_scaledResourceData);
			jsonObject.Put("scaledResourceMultiplier", new LogicJSONNumber(i_scaledResourceMultiplier));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_scaledResourceData = (LogicResourceData)LogicJSONHelper.GetLogicData(jsonObject, "scaledResource");
			i_scaledResourceMultiplier = LogicJSONHelper.GetInt(jsonObject, "scaledResourceMultiplier");
		}

		public override int GetDeliverableType()
		{
			return 7;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return true;
			}

			LogicAvatar avatar = level.GetHomeOwnerAvatar();
			int count = avatar.GetResourceCount(m_scaledResourceData) + i_scaledResourceMultiplier;

			avatar.SetResourceCount(m_scaledResourceData, count);
			avatar.GetChangeListener().CommodityCountChanged(0, m_scaledResourceData, count);

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			LogicAvatar avatar = level.GetHomeOwnerAvatar();
			return !checkLimits || avatar.GetResourceCount(m_scaledResourceData) + i_scaledResourceMultiplier <= avatar.GetResourceCap(m_scaledResourceData);
		}

		public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
		{
			LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(avatar.GetTownHallLevel());
			LogicTownhallLevelData builderHallLevelData = LogicDataTables.GetTownHallLevel(avatar.GetVillage2TownHallLevel());
			LogicDeliverableResource resource = new LogicDeliverableResource();
			int packAmount = 0;

			if (m_scaledResourceData == LogicDataTables.GetGoldData())
				packAmount = townHallLevelData.GetPackGold();
			else if (m_scaledResourceData == LogicDataTables.GetElixirData())
				packAmount = townHallLevelData.GetPackElixir();
			else if (m_scaledResourceData == LogicDataTables.GetDarkElixirData())
				packAmount = townHallLevelData.GetPackDarkElixir();
			else if (m_scaledResourceData == LogicDataTables.GetGold2Data())
				packAmount = builderHallLevelData.GetPackGold2();
			else if (m_scaledResourceData == LogicDataTables.GetElixir2Data())
				packAmount = builderHallLevelData.GetPackElixir2();
			else
				Debugger.Error("Resource cannot be scaled!");

			resource.SetResourceData(m_scaledResourceData);
			resource.SetResourceAmount(i_scaledResourceMultiplier * packAmount / 100);
			resource.SetRevoke(IsRevoke());

			return resource;
		}

		public override LogicData GetData()
		{
			return m_scaledResourceData;
		}

		public LogicResourceData GetScaledResourceData()
		{
			return m_scaledResourceData;
		}

		public void SetScaledResourceData(LogicResourceData data)
		{
			m_scaledResourceData = data;
		}

		public int GetScaledResourceMultiplier()
		{
			return i_scaledResourceMultiplier;
		}

		public void SetScaledResourceMultiplier(int value)
		{
			i_scaledResourceMultiplier = value;
		}
	}
}