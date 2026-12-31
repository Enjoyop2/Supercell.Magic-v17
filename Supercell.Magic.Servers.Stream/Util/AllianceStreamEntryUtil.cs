namespace Supercell.Magic.Servers.Stream.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;

    public class AllianceStreamEntryUtil
    {
        public static void SetSenderInfo(StreamEntry entry, AllianceMemberEntry member)
        {
            entry.SetSenderAvatarId(member.GetAvatarId());
            entry.SetHomeId(member.GetHomeId());
            entry.SetSenderName(member.GetName());
            entry.SetSenderLevel(member.GetExpLevel());
            entry.SetSenderLeagueType(member.GetLeagueType());
            entry.SetSenderRole(member.GetRole());
        }

        public static void SetSenderInfo(StreamEntry entry, LogicClientAvatar avatar)
        {
            entry.SetSenderAvatarId(avatar.GetId());
            entry.SetHomeId(avatar.GetCurrentHomeId());
            entry.SetSenderName(avatar.GetName());
            entry.SetSenderLevel(avatar.GetExpLevel());
            entry.SetSenderLeagueType(avatar.GetLeagueTier());
            entry.SetSenderRole(avatar.GetAllianceRole());
        }
    }
}