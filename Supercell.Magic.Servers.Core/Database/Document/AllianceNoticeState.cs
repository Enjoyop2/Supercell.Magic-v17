namespace Supercell.Magic.Servers.Core.Database.Document
{
    using System;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Json;

    // The enclosing clan document stores the header, requirements and default description.
    // Keep the draft when a publication ends, but never reuse its join ID on republication.
    public sealed record AllianceNoticeState
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();
        public string CustomDescription { get; init; } = string.Empty;
        public bool UseCustomDescription { get; init; }
        public int Background { get; init; }
        public int PublishedAt { get; init; }
        public int ExpiresAt { get; init; }

        public bool IsActive(int now) => PublishedAt > 0 && PublishedAt <= now && now < ExpiresAt;

        public AllianceNoticeState Unpublish() => this with { Id = Guid.NewGuid().ToString(), ExpiresAt = 0 };

        public AllianceNotice ToEntry(AllianceDocument clan, int now, bool member = false)
        {
            var notice = new AllianceNotice();
            notice.SetNoticeId(Id);
            notice.SetPublishTime(PublishedAt);
            notice.SetExpireTime(IsActive(now) ? ExpiresAt : 0);
            notice.SetBackground(Background);
            notice.SetCustomDescription(member || UseCustomDescription ? CustomDescription : string.Empty);
            notice.SetUseCustomDescription(UseCustomDescription);
            notice.SetAllianceDescription(clan.Description);
            notice.SetAllianceHeaderEntry(clan.Header);
            return notice;
        }

        internal LogicJSONObject Save()
        {
            var obj = new LogicJSONObject();
            obj.Put("id", new LogicJSONString(Id));
            obj.Put("text", new LogicJSONString(CustomDescription));
            obj.Put("custom", new LogicJSONBoolean(UseCustomDescription));
            obj.Put("background", new LogicJSONNumber(Background));
            obj.Put("published", new LogicJSONNumber(PublishedAt));
            obj.Put("expires", new LogicJSONNumber(ExpiresAt));
            return obj;
        }

        internal static AllianceNoticeState Load(LogicJSONObject obj)
        {
            return new AllianceNoticeState
            {
                Id = obj.GetJSONString("id").GetStringValue(),
                CustomDescription = obj.GetJSONString("text").GetStringValue(),
                UseCustomDescription = obj.GetJSONBoolean("custom").IsTrue(),
                Background = obj.GetJSONNumber("background").GetIntValue(),
                PublishedAt = obj.GetJSONNumber("published").GetIntValue(),
                ExpiresAt = obj.GetJSONNumber("expires").GetIntValue()
            };
        }
    }
}
