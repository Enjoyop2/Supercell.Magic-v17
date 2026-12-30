using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Chooses the troops that defend the Clan Castle in friendly challenges (0) or in the Legend League (1).</summary>
	public sealed class LogicUpdateAllianceCastleCommand : LogicCommand
	{
		private LogicArrayList<LogicUnitSlot> m_units;
		private int i_type;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_units = null;

			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();

				if (count > 50)
				{
					Debugger.Error("Too many items in array decode, var:tmpvar__6");
				}

				m_units = new LogicArrayList<LogicUnitSlot>();

				for (int i = 0; i < count; i++)
				{
					LogicUnitSlot slot = null;

					if (stream.ReadBoolean())
					{
						slot = new LogicUnitSlot(null, 0, 0);
						slot.Decode(stream);
					}

					m_units.Add(slot);
				}
			}

			i_type = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_units != null);

			if (m_units != null)
			{
				encoder.WriteVInt(m_units.Size());

				for (int i = 0; i < m_units.Size(); i++)
				{
					encoder.WriteBoolean(m_units[i] != null);
					m_units[i]?.Encode(encoder);
				}
			}

			encoder.WriteVInt(i_type);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_ALLIANCE_CASTLE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpdateAllianceCastleCommand::execute (0x100949030)
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (m_units != null)
			{
				int housingSpace = 0;

				for (int i = 0; i < m_units.Size(); i++)
				{
					LogicCombatItemData data = (LogicCombatItemData)m_units[i].GetData();

					if (!data.CanBeDonated())
					{
						return -2;
					}

					if (data.GetVillageType() != 0)
					{
						return -3;
					}

					if (data.DisallowDonation(0, homeOwnerAvatar.GetAllianceCastleLevel()))
					{
						return -4;
					}

					housingSpace += data.GetHousingSpace() * m_units[i].GetCount();
				}

				if (housingSpace > homeOwnerAvatar.GetAllianceCastleTotalCapacity())
				{
					return -5;
				}

				if (housingSpace < 0)
				{
					return -7;
				}
			}

			if (i_type == 1)
			{
				level.SetLegendLeagueClanCastleUnits(m_units);
				level.GetGameListener()?.UpdatedLegendaryDefenceSetup();
			}
			else if (i_type == 0)
			{
				level.SetFriendlyChallengeClanCastleUnits(m_units);
				level.GetGameListener()?.UpdatedFriendlyChallengeAllianceCastle();
			}
			else
			{
				return -6;
			}

			return 0;
		}
	}
}