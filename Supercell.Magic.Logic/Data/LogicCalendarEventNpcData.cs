using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	// Nested to allow the event codec to use the private NPC fields at their native offsets.
	public partial class LogicNpcData
	{
		public sealed class LogicCalendarEventNpcData : LogicNpcData
		{
			private readonly LogicArrayList<LogicDeployStepData> m_deployStepDatas = new();
			private int m_eventId;
			private LogicNpcData m_eventSlot;

			public LogicCalendarEventNpcData(CSVRow row, LogicDataTable table) : base(row, table)
			{
			}

			public void SetDeployStepDatas(LogicArrayList<LogicDeployStepData> steps)
			{
				m_deployStepDatas.Clear();
				for (int i = 0; i < steps.Size(); i++)
					m_deployStepDatas.Add(steps[i].Clone());
			}

			public override void CreateReferences()
			{
				base.CreateReferences();
				m_deploySteps.Clear();
				for (int i = 0; i < m_deployStepDatas.Size(); i++)
					m_deploySteps.Add(m_deployStepDatas[i]);
			}

			public void SetEventSlot(LogicNpcData slot) => m_eventSlot = slot;
			public LogicNpcData GetEventSlot() => m_eventSlot;
			public void SetEventId(int eventId) => m_eventId = eventId;

			public LogicCalendarEventNpcData() : this(null, null)
			{
			}

			// Copy the event payload owned by the NPC avatar (0x1009E0094).
			public LogicCalendarEventNpcData Clone()
			{
				var copy = new LogicCalendarEventNpcData
				{
					m_type = TYPE_CHALLENGE,
					m_eventId = m_eventId,
					m_eventSlot = m_eventSlot,
					m_goldCount = m_goldCount,
					m_elixirCount = m_elixirCount,
					m_darkElixirCount = m_darkElixirCount,
					m_playerName = m_playerName,
					m_allianceName = m_allianceName,
					m_allianceBadge = m_allianceBadge,
					m_useFullMapSize = m_useFullMapSize,
					m_attackTimeSeconds = m_attackTimeSeconds,
					m_villageType = m_villageType,
					m_capitalDistrict = m_capitalDistrict,
					m_directHeroControls = m_directHeroControls,
					m_allowSpecialBuildings = m_allowSpecialBuildings
				};
				copy.m_unitCount.AddAll(GetClonedUnits());
				copy.m_allianceUnitCount.AddAll(GetClonedAllianceUnits());
				copy.m_fixedArmyUnits.AddAll(LogicUnitSlot.CloneArray(m_fixedArmyUnits));
				copy.m_fixedArmyAllianceUnits.AddAll(LogicUnitSlot.CloneArray(m_fixedArmyAllianceUnits));
				copy.m_fixedArmyPets.AddAll(LogicUnitSlot.CloneArray(m_fixedArmyPets));
				copy.m_fixedArmyGear.AddAll(LogicUnitSlot.CloneArray(m_fixedArmyGear));
				copy.m_defendingHeroLevels.AddAll(GetClonedDefendingHeroLevels());
				copy.m_fixedArmySkins.AddAll(m_fixedArmySkins);
				copy.m_defendingHeroSkins.AddAll(m_defendingHeroSkins);
				copy.m_villageBackgrounds.AddAll(m_villageBackgrounds);
				copy.SetDeployStepDatas(m_deployStepDatas);
				for (int i = 0; i < copy.m_deployStepDatas.Size(); i++)
					copy.m_deploySteps.Add(copy.m_deployStepDatas[i]);
				return copy;
			}

			// LogicCalendarEventNpcData::encode (0x1009DF23C).
			public void Encode(ChecksumEncoder encoder)
			{
				encoder.WriteVInt(m_eventId);
				ByteStreamHelper.WriteDataReference(encoder, m_eventSlot);
				encoder.WriteVInt(m_goldCount);
				encoder.WriteVInt(m_elixirCount);
				encoder.WriteVInt(m_darkElixirCount);
				encoder.WriteString(m_playerName);
				encoder.WriteString(m_allianceName);
				encoder.WriteInt(m_allianceBadge);
				encoder.WriteBoolean(m_useFullMapSize);
				encoder.WriteVInt(m_attackTimeSeconds);
				encoder.WriteByte((byte)m_villageType);

				encoder.WriteVInt(m_unitCount.Size());
				for (int i = 0; i < m_unitCount.Size(); i++)
					m_unitCount[i].Encode(encoder);

				encoder.WriteVInt(m_allianceUnitCount.Size());
				for (int i = 0; i < m_allianceUnitCount.Size(); i++)
					m_allianceUnitCount[i].Encode(encoder);

				encoder.WriteVInt(m_fixedArmyUnits.Size());
				for (int i = 0; i < m_fixedArmyUnits.Size(); i++)
					m_fixedArmyUnits[i].Encode(encoder);

				encoder.WriteVInt(m_fixedArmyAllianceUnits.Size());
				for (int i = 0; i < m_fixedArmyAllianceUnits.Size(); i++)
					m_fixedArmyAllianceUnits[i].Encode(encoder);

				encoder.WriteVInt(m_fixedArmyPets.Size());
				for (int i = 0; i < m_fixedArmyPets.Size(); i++)
					m_fixedArmyPets[i].Encode(encoder);

				encoder.WriteVInt(m_fixedArmyGear.Size());
				for (int i = 0; i < m_fixedArmyGear.Size(); i++)
					m_fixedArmyGear[i].Encode(encoder);

				encoder.WriteVInt(m_defendingHeroLevels.Size());
				for (int i = 0; i < m_defendingHeroLevels.Size(); i++)
					m_defendingHeroLevels[i].Encode(encoder);

				encoder.WriteVInt(m_fixedArmySkins.Size());
				for (int i = 0; i < m_fixedArmySkins.Size(); i++)
					ByteStreamHelper.WriteDataReference(encoder, m_fixedArmySkins[i]);

				encoder.WriteVInt(m_defendingHeroSkins.Size());
				for (int i = 0; i < m_defendingHeroSkins.Size(); i++)
					ByteStreamHelper.WriteDataReference(encoder, m_defendingHeroSkins[i]);

				encoder.WriteVInt(m_villageBackgrounds.Size());
				for (int i = 0; i < m_villageBackgrounds.Size(); i++)
					ByteStreamHelper.WriteDataReference(encoder, m_villageBackgrounds[i]);

				encoder.WriteVInt(m_deployStepDatas.Size());
				for (int i = 0; i < m_deployStepDatas.Size(); i++)
					m_deployStepDatas[i].Encode(encoder);

				ByteStreamHelper.WriteDataReference(encoder, m_capitalDistrict);
				encoder.WriteBoolean(m_directHeroControls);
				encoder.WriteBoolean(m_allowSpecialBuildings);
			}

			// LogicCalendarEventNpcData::decode (0x1009DF4CC).
			public void Decode(ByteStream stream)
			{
				m_type = TYPE_CHALLENGE;
				m_eventId = stream.ReadVInt();
				m_eventSlot = (LogicNpcData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC);
				m_goldCount = stream.ReadVInt();
				m_elixirCount = stream.ReadVInt();
				m_darkElixirCount = stream.ReadVInt();
				m_playerName = stream.ReadString(900000);
				m_allianceName = stream.ReadString(900000);
				m_allianceBadge = stream.ReadInt();
				m_useFullMapSize = stream.ReadBoolean();
				m_attackTimeSeconds = stream.ReadVInt();
				m_villageType = stream.ReadByte();

				int count;
				count = stream.ReadVInt();
				m_unitCount.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);
					m_unitCount.Add(slot);
				}

				count = stream.ReadVInt();
				m_allianceUnitCount.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicUnitSlot(null, 0, 0);
					slot.Decode(stream);
					m_allianceUnitCount.Add(slot);
				}

				count = stream.ReadVInt();
				m_fixedArmyUnits.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicUnitSlot(null, 0, 0);
					slot.Decode(stream);
					m_fixedArmyUnits.Add(slot);
				}

				count = stream.ReadVInt();
				m_fixedArmyAllianceUnits.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicUnitSlot(null, 0, 0);
					slot.Decode(stream);
					m_fixedArmyAllianceUnits.Add(slot);
				}

				count = stream.ReadVInt();
				m_fixedArmyPets.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicUnitSlot(null, 0, 0);
					slot.Decode(stream);
					m_fixedArmyPets.Add(slot);
				}

				count = stream.ReadVInt();
				m_fixedArmyGear.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicUnitSlot(null, 0, 0);
					slot.Decode(stream);
					m_fixedArmyGear.Add(slot);
				}

				count = stream.ReadVInt();
				m_defendingHeroLevels.Clear();
				for (int i = 0; i < count && i < 1024; i++)
				{
					var slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);
					m_defendingHeroLevels.Add(slot);
				}

				count = stream.ReadVInt();
				m_fixedArmySkins.Clear();
				for (int i = 0; i < count; i++)
					m_fixedArmySkins.Add((LogicSkinData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN));

				count = stream.ReadVInt();
				m_defendingHeroSkins.Clear();
				for (int i = 0; i < count; i++)
					m_defendingHeroSkins.Add((LogicSkinData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN));

				count = stream.ReadVInt();
				m_villageBackgrounds.Clear();
				for (int i = 0; i < count; i++)
					m_villageBackgrounds.Add((LogicVillageBackgroundData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND));

				count = stream.ReadVInt();
				m_deployStepDatas.Clear();
				m_deploySteps.Clear();
				for (int i = 0; i < count; i++)
				{
					var step = new LogicDeployStepData();
					step.Decode(stream);
					m_deployStepDatas.Add(step);
					m_deploySteps.Add(step);
				}

				m_capitalDistrict = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
				m_directHeroControls = stream.ReadBoolean();
				m_allowSpecialBuildings = stream.ReadBoolean();
			}
		}
	}
}