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
			private readonly LogicArrayList<LogicDeployStepData>
				m_deployStepDatas = new();

			private int
				i_eventId;

			private LogicNpcData
				m_eventSlot;

			public LogicCalendarEventNpcData(CSVRow row, LogicDataTable table) : base(row, table)
			{
			}

			public LogicCalendarEventNpcData() : this(null, null)
			{
			}


			public override void CreateReferences()
			{
				base.CreateReferences();
				m_deploySteps.Clear();
				for (int i = 0; i < m_deployStepDatas.Size(); i++)
				{
					m_deploySteps.Add(m_deployStepDatas[i]);
				}
			}

			public void SetDeployStepDatas(LogicArrayList<LogicDeployStepData> steps)
			{
				m_deployStepDatas.Clear();
				for (int i = 0; i < steps.Size(); i++)
				{
					m_deployStepDatas.Add(steps[i].Clone());
				}
			}

			public void SetEventSlot(LogicNpcData slot) =>
				m_eventSlot = slot;


			public LogicNpcData GetEventSlot() =>
				m_eventSlot;


			public void SetEventId(int eventId) =>
				i_eventId = eventId;


			// Copy the event payload owned by the NPC avatar (0x1009E0094).
			public LogicCalendarEventNpcData Clone()
			{
				var copy = new LogicCalendarEventNpcData
				{
					i_type = TYPE_CHALLENGE,
					i_eventId = i_eventId,
					m_eventSlot = m_eventSlot,
					i_goldCount = i_goldCount,
					i_elixirCount = i_elixirCount,
					i_darkElixirCount = i_darkElixirCount,
					s_playerName = s_playerName,
					s_allianceName = s_allianceName,
					i_allianceBadge = i_allianceBadge,
					b_useFullMapSize = b_useFullMapSize,
					i_attackTimeSeconds = i_attackTimeSeconds,
					i_villageType = i_villageType,
					m_capitalDistrict = m_capitalDistrict,
					b_directHeroControls = b_directHeroControls,
					b_allowSpecialBuildings = b_allowSpecialBuildings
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
				{
					copy.m_deploySteps.Add(copy.m_deployStepDatas[i]);
				}
				return copy;
			}

			// LogicCalendarEventNpcData::encode (0x1009DF23C).
			public void Encode(ChecksumEncoder encoder)
			{
				encoder.WriteVInt(i_eventId);
				ByteStreamHelper.WriteDataReference(encoder, m_eventSlot);
				encoder.WriteVInt(i_goldCount);
				encoder.WriteVInt(i_elixirCount);
				encoder.WriteVInt(i_darkElixirCount);
				encoder.WriteString(s_playerName);
				encoder.WriteString(s_allianceName);
				encoder.WriteInt(i_allianceBadge);
				encoder.WriteBoolean(b_useFullMapSize);
				encoder.WriteVInt(i_attackTimeSeconds);
				encoder.WriteByte((byte)i_villageType);

				encoder.WriteVInt(m_unitCount.Size());
				for (int i = 0; i < m_unitCount.Size(); i++)
				{
					m_unitCount[i].Encode(encoder);
				}

				encoder.WriteVInt(m_allianceUnitCount.Size());
				for (int i = 0; i < m_allianceUnitCount.Size(); i++)
				{
					m_allianceUnitCount[i].Encode(encoder);
				}

				encoder.WriteVInt(m_fixedArmyUnits.Size());
				for (int i = 0; i < m_fixedArmyUnits.Size(); i++)
				{
					m_fixedArmyUnits[i].Encode(encoder);
				}

				encoder.WriteVInt(m_fixedArmyAllianceUnits.Size());
				for (int i = 0; i < m_fixedArmyAllianceUnits.Size(); i++)
				{
					m_fixedArmyAllianceUnits[i].Encode(encoder);
				}

				encoder.WriteVInt(m_fixedArmyPets.Size());
				for (int i = 0; i < m_fixedArmyPets.Size(); i++)
				{
					m_fixedArmyPets[i].Encode(encoder);
				}

				encoder.WriteVInt(m_fixedArmyGear.Size());
				for (int i = 0; i < m_fixedArmyGear.Size(); i++)
				{
					m_fixedArmyGear[i].Encode(encoder);
				}

				encoder.WriteVInt(m_defendingHeroLevels.Size());
				for (int i = 0; i < m_defendingHeroLevels.Size(); i++)
				{
					m_defendingHeroLevels[i].Encode(encoder);
				}

				encoder.WriteVInt(m_fixedArmySkins.Size());
				for (int i = 0; i < m_fixedArmySkins.Size(); i++)
				{
					ByteStreamHelper.WriteDataReference(encoder, m_fixedArmySkins[i]);
				}

				encoder.WriteVInt(m_defendingHeroSkins.Size());
				for (int i = 0; i < m_defendingHeroSkins.Size(); i++)
				{
					ByteStreamHelper.WriteDataReference(encoder, m_defendingHeroSkins[i]);
				}

				encoder.WriteVInt(m_villageBackgrounds.Size());
				for (int i = 0; i < m_villageBackgrounds.Size(); i++)
				{
					ByteStreamHelper.WriteDataReference(encoder, m_villageBackgrounds[i]);
				}

				encoder.WriteVInt(m_deployStepDatas.Size());
				for (int i = 0; i < m_deployStepDatas.Size(); i++)
				{
					m_deployStepDatas[i].Encode(encoder);
				}

				ByteStreamHelper.WriteDataReference(encoder, m_capitalDistrict);
				encoder.WriteBoolean(b_directHeroControls);
				encoder.WriteBoolean(b_allowSpecialBuildings);
			}

			// LogicCalendarEventNpcData::decode (0x1009DF4CC).
			public void Decode(ByteStream stream)
			{
				i_type = TYPE_CHALLENGE;
				i_eventId = stream.ReadVInt();
				m_eventSlot = (LogicNpcData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC);
				i_goldCount = stream.ReadVInt();
				i_elixirCount = stream.ReadVInt();
				i_darkElixirCount = stream.ReadVInt();
				s_playerName = stream.ReadString(900000);
				s_allianceName = stream.ReadString(900000);
				i_allianceBadge = stream.ReadInt();
				b_useFullMapSize = stream.ReadBoolean();
				i_attackTimeSeconds = stream.ReadVInt();
				i_villageType = stream.ReadByte();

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
				b_directHeroControls = stream.ReadBoolean();
				b_allowSpecialBuildings = stream.ReadBoolean();
			}
		}
	}
}