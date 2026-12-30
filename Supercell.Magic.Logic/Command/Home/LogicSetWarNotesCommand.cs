using System.Linq;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Somebody of the clan writes notes for a target of the war.</summary>
	public sealed class LogicSetWarNotesCommand : LogicCommand
	{
		private string s_notes;
		private LogicLong m_id;

		public override void Decode(ByteStream stream)
		{
			s_notes = stream.ReadString(900000);
			m_id = stream.ReadLong();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteString(s_notes);
			encoder.WriteLong(m_id);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_WAR_NOTES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetWarNotesCommand::execute (0x100907E10)
			if (!LogicSetWarNotesCommand.CanEditNotes(level.GetHomeOwnerAvatar()))
			{
				return -1;
			}

			if (!LogicDataTables.GetGlobals().IsWarToolsEnabled())
			{
				return -3;
			}

			if (s_notes == null || s_notes.EnumerateRunes().Count() > 160)
			{
				return -2;
			}

			level.GetGameListener().Slot1272(m_id, s_notes);
			return 0;
		}

		public static bool CanEditNotes(LogicAvatar avatar)
		{
			// v17.360.13 LogicSetWarNotesCommand::canEditNotes (0x100907EF4)
			LogicGlobals globals = LogicDataTables.GetGlobals();

			switch (avatar.GetAllianceRole())
			{
				case LogicAvatarAllianceRole.LEADER:
				case LogicAvatarAllianceRole.CO_LEADER:
					return true;
				case LogicAvatarAllianceRole.ELDER:
					return globals.CanElderEditWarToolsNotes();
				case LogicAvatarAllianceRole.MEMBER:
					return globals.CanMemberEditWarToolsNotes();
				default:
					return false;
			}
		}
	}
}