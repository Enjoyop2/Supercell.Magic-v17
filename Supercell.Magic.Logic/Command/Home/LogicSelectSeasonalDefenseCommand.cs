using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Gives a layout another one of the defenses of the season.</summary>
	public sealed class LogicSelectSeasonalDefenseCommand : LogicCommand
	{
		private int i_gameObjectId;
		private int i_layout;
		private bool b_draftMode;
		private bool b_value21;
		private LogicSpecialAbilityData m_archetype;

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicSelectSeasonalDefenseCommand::decode (0x1008D811C)
			base.Decode(stream);
			b_draftMode = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
			m_archetype = (LogicSpecialAbilityData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPECIAL_ABILITY);
			i_layout = stream.ReadVInt();
			b_value21 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_draftMode);
			encoder.WriteVInt(i_gameObjectId);
			ByteStreamHelper.WriteDataReference(encoder, m_archetype);
			encoder.WriteVInt(i_layout);
			encoder.WriteBoolean(b_value21);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_SEASONAL_DEFENSE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectSeasonalDefenseCommand::execute (0x1008D7FC8)
			if (i_layout < 0 || i_layout >= LogicLevel.LAYOUT_COUNT)
			{
				return -2;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null)
			{
				return -1;
			}

			LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject.GetSeasonalDefenseComponent();

			// The client only looks at the type. Every other building would crash there.
			if (seasonalDefenseComponent == null)
			{
				return -3;
			}

			seasonalDefenseComponent.SetArchetype(m_archetype, i_layout, b_draftMode);
			return 0;
		}
	}
}