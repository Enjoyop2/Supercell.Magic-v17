namespace Supercell.Magic.Servers.Stream.Logic
{
    using System;
    using System.Linq;
    using System.Text;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Stream.Session;
    using Supercell.Magic.Titan.Math;

    internal static class ClanNotices
    {
        private const int InternalError = 1;
        private const int NoPermission = 2;
        private const int Full = 3;
        private const int Throttled = 4;

        private static bool CanEdit(Alliance clan, LogicLong memberId)
        {
            return clan != null && clan.Members.TryGetValue(memberId, out var member) &&
                   member.GetRole() is LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER;
        }

        internal static void Save(AllianceSession session, SaveAllianceNoticeMessage message)
        {
            Alliance clan = session.Alliance;
            string text = message.GetCustomDescription() ?? string.Empty;
            // AllianceEditNoticePopup (0x10012DAB0) allows six backgrounds and 250 characters.
            // false, 0, null is sent automatically when the leader opens the editor for the first time.
            int error = InternalError;
            if (!CanEdit(clan, session.AccountId))
                error = NoPermission;
            else if (session.LogicClientAvatar.GetBanInformation().IsAllianceModificationDisabled(TimeUtil.GetTimestamp()))
                error = 4; // TID_PLAYER_MUTED_HUD_MESSAGE
            else if (message.GetBackground() is >= 0 and < 6 && text.EnumerateRunes().Count() <= 250 &&
                     !text.Any(char.IsControl) && (!message.GetUseCustomDescription() || !string.IsNullOrWhiteSpace(text)) &&
                     (text.Length == 0 || WordCensorUtil.IsValidMessage(StringUtil.RemoveMultipleSpaces(text.Trim()))))
            {
                var draft = clan.Notice ?? new AllianceNoticeState();
                if (Commit(clan, draft with
                {
                    Background = message.GetBackground(),
                    UseCustomDescription = message.GetUseCustomDescription(),
                    CustomDescription = text
                }))
                    return;
            }
            var failed = new SaveAllianceNoticeFailedMessage();
            failed.SetErrorCode(error);
            session.SendPiranhaMessage(failed, 1);
        }

        internal static int Publish(PublishAllianceNoticeRequestMessage request)
        {
            if (!AllianceManager.TryGet(request.AllianceId, out var clan) || !CanEdit(clan, request.MemberId))
                return NoPermission;
            if (clan.IsFull())
                return Full;

            var globals = AllianceNoticeBoard.Globals;
            if (request.Cost != globals.GetAllianceNoticePublishingCostInGold())
                return InternalError;

            int now = TimeUtil.GetTimestamp();
            var draft = clan.Notice ?? new AllianceNoticeState();
            if (CoolingDown(draft, now))
                return Throttled;

            var publication = draft with
            {
                Id = Guid.NewGuid().ToString(),
                PublishedAt = now,
                ExpiresAt = now + globals.GetAllianceNoticeExpireTimeInMinutes() * 60
            };
            return Commit(clan, publication) ? 0 : InternalError;
        }

        internal static void Unpublish(AllianceSession session)
        {
            Alliance clan = session.Alliance;
            int now = TimeUtil.GetTimestamp();
            int error = InternalError;
            if (!CanEdit(clan, session.AccountId) || session.LogicClientAvatar.GetBanInformation().IsAllianceModificationDisabled(now))
                error = NoPermission;
            else if (clan.Notice?.IsActive(now) == true)
            {
                if (CoolingDown(clan.Notice, now))
                    error = Throttled;
                else if (Commit(clan, clan.Notice.Unpublish()))
                    return;
            }
            var failed = new UnpublishAllianceNoticeFailedMessage();
            failed.SetErrorCode(error);
            session.SendPiranhaMessage(failed, 1);
        }

        // The only live setting for publication changes is the unpublish cooldown.
        private static bool CoolingDown(AllianceNoticeState notice, int now) =>
            notice.PublishedAt > 0 && now - notice.PublishedAt <= AllianceNoticeBoard.Globals.GetAllianceNoticeUnpublishCooldownInSeconds();

        private static bool Commit(Alliance clan, AllianceNoticeState notice)
        {
            var previous = clan.Notice;
            clan.Notice = notice;
            if (!AllianceManager.Save(clan))
            {
                clan.Notice = previous;
                return false;
            }
            clan.SendPiranhaMessage(clan.GetAllianceFulEntryUpdateMessage(), 1);
            return true;
        }
    }
}
