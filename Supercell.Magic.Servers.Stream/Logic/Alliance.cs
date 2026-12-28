namespace Supercell.Magic.Servers.Stream.Logic
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Stream.Session;
    using Supercell.Magic.Servers.Stream.Util;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;

    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class Alliance : AllianceDocument
    {
        public const int MAX_STREAM_ENTRY_COUNT = 100;
        public const int MAX_PINNED_STREAM_ENTRY_COUNT = 10;

        // 2 shows the entry in the chat and in the list of pinned messages, 3 only in that list.
        public const int PIN_STATE_PINNED = 2;
        public const int PIN_STATE_PINNED_ONLY = 3;

        private readonly Dictionary<long, AllianceSession> m_onlineMembers;

        internal List<AllianceWarHeaderData> LeagueHeaders { get; set; } = new();

        private void AddWarHeaders(AllianceWarHeaderList headers)
        {
            if (this.WarHeader != null && (this.WarHeader.GetAllianceWarType() != 2 || this.LeagueHeaders.Count == 0))
                headers.Add(this.WarHeader.Clone());
            foreach (var league in this.LeagueHeaders)
                headers.Add(league.Clone());
        }

        public Alliance()
        {
            this.m_onlineMembers = new Dictionary<long, AllianceSession>();
        }

        public Alliance(LogicLong id) : base(id)
        {
            this.m_onlineMembers = new Dictionary<long, AllianceSession>();
        }

        public void AddMember(AllianceMemberEntry member)
        {
            if (!this.Members.TryAdd(member.GetAvatarId(), member))
                throw new Exception("Alliance.addMember: member already in this alliance!");
            if (this.IsFull())
                throw new Exception("Alliance.addMember: alliance is FULL!");

            this.MemberJoinTimes[member.GetAvatarId()] = DateTime.UtcNow;
            this.Header.SetNumberOfMembers(this.Members.Count);
            this.UpdateScoring();
            this.OnMemberAdded(member);

            this.KickedMembersTimes.Remove(member.GetAvatarId());
            if (this.IsFull() && this.Notice?.IsActive(TimeUtil.GetTimestamp()) == true)
            {
                this.Notice = this.Notice.Unpublish();
                this.SendPiranhaMessage(this.GetAllianceFulEntryUpdateMessage(), 1);
            }
        }

        /// <summary>Ends the membership of a player and tells the clan, the Game service and the session of the player.</summary>
        /// <param name="reason">LEFT or KICKED.</param>
        /// <param name="eventMember">The member who did it.</param>
        public void RemoveMember(AllianceMemberEntry member, AllianceEventStreamEntryType reason, AllianceMemberEntry eventMember)
        {
            if (member.GetRole() == LogicAvatarAllianceRole.LEADER)
                this.PromoteNextLeader(member);

            this.AddEvent(member, reason, eventMember);

            LogicLong avatarId = member.GetAvatarId();
            AllianceSession session = this.GetCurrentOnlineMemberSession(avatarId);

            this.Members.Remove(avatarId);
            this.MemberJoinTimes.Remove(avatarId);
            this.Header.SetNumberOfMembers(this.Members.Count);
            this.OnMemberRemoved(avatarId);
            this.UpdateScoring();

            if (session != null)
                AllianceSessionManager.Remove(session.Id);

            ServerMessageManager.SendMessage(new AllianceLeavedMessage
            {
                AccountId = avatarId,
                AllianceId = this.Id
            }, 9);
        }

        private void PromoteNextLeader(AllianceMemberEntry leader)
        {
            AllianceMemberEntry nextLeader = null;

            foreach (AllianceMemberEntry member in this.Members.Values)
            {
                if (member != leader && (nextLeader == null || !member.HasLowerRoleThan(nextLeader.GetRole())))
                    nextLeader = member;
            }

            if (nextLeader != null)
                this.ChangeMemberRole(nextLeader, LogicAvatarAllianceRole.LEADER, leader);
        }

        public bool IsBanned(LogicLong avatarId)
        {
            if (this.KickedMembersTimes.TryGetValue(avatarId, out DateTime kickTime))
            {
                if (DateTime.UtcNow.Subtract(kickTime).TotalDays < 1d)
                    return true;
                this.KickedMembersTimes.Remove(avatarId);
            }

            return false;
        }

        public void AddOnlineMember(LogicLong avatarId, AllianceSession session)
        {
            if (!this.m_onlineMembers.TryAdd(avatarId, session))
                this.m_onlineMembers[avatarId] = session;
            this.OnOnlineMemberChanged();
        }

        public void RemoveOnlineMember(LogicLong avatarId, AllianceSession session)
        {
            if (this.m_onlineMembers.TryGetValue(avatarId, out AllianceSession currentSession) && currentSession.Id == session.Id &&
                this.m_onlineMembers.Remove(avatarId))
            {
                this.OnOnlineMemberChanged();
            }
        }

        public AllianceSession GetCurrentOnlineMemberSession(LogicLong avatarId)
        {
            if (this.m_onlineMembers.TryGetValue(avatarId, out AllianceSession session))
                return session;
            return null;
        }

        /// <param name="eventMember">The member who did it.</param>
        public void ChangeMemberRole(AllianceMemberEntry allianceMemberEntry, LogicAvatarAllianceRole allianceRole, AllianceMemberEntry eventMember)
        {
            if (allianceMemberEntry.GetRole() != allianceRole)
            {
                bool isPromoted = allianceMemberEntry.HasLowerRoleThan(allianceRole);

                allianceMemberEntry.SetRole(allianceRole);

                LogicChangeAllianceRoleCommand logicChangeAllianceRoleCommand = new LogicChangeAllianceRoleCommand();
                logicChangeAllianceRoleCommand.SetData(this.Id, allianceRole);
                ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
                {
                    AccountId = allianceMemberEntry.GetAvatarId(),
                    ServerCommand = logicChangeAllianceRoleCommand
                }, 9);

                this.AddEvent(allianceMemberEntry, isPromoted ? AllianceEventStreamEntryType.PROMOTED : AllianceEventStreamEntryType.DEMOTED, eventMember);
            }
        }

        /// <summary>Writes an event into the chat of the clan.</summary>
        /// <param name="member">The member it happened to.</param>
        /// <param name="eventMember">The member who did it.</param>
        public void AddEvent(AllianceMemberEntry member, AllianceEventStreamEntryType type, AllianceMemberEntry eventMember)
        {
            AllianceEventStreamEntry allianceEventStreamEntry = new AllianceEventStreamEntry();
            AllianceStreamEntryUtil.SetSenderInfo(allianceEventStreamEntry, member);

            allianceEventStreamEntry.SetEventType(type);
            allianceEventStreamEntry.SetEventAvatarId(eventMember.GetAvatarId());
            allianceEventStreamEntry.SetEventAvatarName(eventMember.GetName());

            StreamManager.Create(this.Id, allianceEventStreamEntry);

            this.AddStreamEntry(allianceEventStreamEntry);
        }

        public void UpdateScoring()
        {
            this.CalculateRanking();
            this.CalculateDuelRanking();
            this.CalculateScore();
        }

        private void CalculateRanking()
        {
            LogicArrayList<AllianceMemberEntry> arrayList = new LogicArrayList<AllianceMemberEntry>(this.Members.Count);

            foreach (AllianceMemberEntry member in this.Members.Values)
            {
                int idx = -1;

                for (int i = 0; i < arrayList.Size(); i++)
                {
                    if (member.GetScore() > arrayList[i].GetScore())
                    {
                        idx = i;
                        break;
                    }
                }

                arrayList.Add(idx == -1 ? arrayList.Size() : idx, member);
            }

            for (int i = 0; i < arrayList.Size(); i++)
            {
                arrayList[i].SetOrder(i + 1);

                if (arrayList[i].GetPreviousOrder() == 0)
                    arrayList[i].SetPreviousOrder(i + 1);
            }
        }

        private void CalculateDuelRanking()
        {
            LogicArrayList<AllianceMemberEntry> arrayList = new LogicArrayList<AllianceMemberEntry>(this.Members.Count);

            foreach (AllianceMemberEntry member in this.Members.Values)
            {
                int idx = -1;

                for (int i = 0; i < arrayList.Size(); i++)
                {
                    if (member.GetDuelScore() > arrayList[i].GetDuelScore())
                    {
                        idx = i;
                        break;
                    }
                }

                arrayList.Add(idx == -1 ? arrayList.Size() : idx, member);
            }

            for (int i = 0; i < arrayList.Size(); i++)
            {
                arrayList[i].SetDuelOrder(i + 1);

                if (arrayList[i].GetPreviousDuelOrder() == 0)
                    arrayList[i].SetPreviousDuelOrder(i + 1);
            }
        }

        private void CalculateScore()
        {
            int sum1 = 0;
            int sum2 = 0;

            foreach (AllianceMemberEntry member in this.Members.Values)
            {
                sum1 += member.GetScore();
                sum2 += member.GetDuelScore();
            }

            this.Header.SetScore(sum1 / 2 + (sum1 % 2 > 0 ? 1 : 0));
            this.Header.SetDuelScore(sum2 / 2 + (sum2 % 2 > 0 ? 1 : 0));
        }

        public void AddStreamEntry(StreamEntry entry)
        {
            if (entry.GetId().IsZero())
                throw new Exception("Alliance.addStreamEntry: id should be set!");

            while (this.StreamEntryList.Size() >= Alliance.MAX_STREAM_ENTRY_COUNT)
            {
                // Keep accepted challenges until their results replace them.
                int oldest = 0;
                while (oldest < this.StreamEntryList.Size() &&
                       ChallengeReservations.IsClosed(StreamManager.GetAllianceStream(this.StreamEntryList[oldest])))
                    oldest++;

                if (oldest == this.StreamEntryList.Size())
                {
                    StreamManager.RemoveAllianceStream(entry.GetId());
                    return;
                }
                this.RemoveStreamEntry(this.StreamEntryList[oldest]);
            }

            this.StreamEntryList.Add(entry.GetId());
            this.OnStreamEntryAdded(entry);
        }
        
        public void UpdateStreamEntry(StreamEntry entry)
        {
            this.OnStreamEntryAdded(entry);
        }

        public bool CanPinStreamEntry()
        {
            int count = 0;

            for (int i = 0; i < this.StreamEntryList.Size(); i++)
            {
                StreamEntry streamEntry = StreamManager.GetAllianceStream(this.StreamEntryList[i]);

                if (streamEntry != null && (streamEntry.GetPinState() == Alliance.PIN_STATE_PINNED || streamEntry.GetPinState() == Alliance.PIN_STATE_PINNED_ONLY))
                    count += 1;
            }

            return count < Alliance.MAX_PINNED_STREAM_ENTRY_COUNT;
        }

        public void RemoveStreamEntry(LogicLong streamId)
        {
            int index = this.StreamEntryList.IndexOf(streamId);

            if (index != -1)
            {
                WarChat.EvictInvitation(this, streamId);
                this.StreamEntryList.Remove(index);
                this.OnStreamEntryRemoved(streamId);

                StreamManager.RemoveAllianceStream(streamId);
            }
            else
            {
                Logging.Warning("Alliance.removeStreamEntry: unknown stream entry id: " + (long) streamId);
            }
        }

        private void OnMemberAdded(AllianceMemberEntry entry)
        {
            AllianceMemberMessage allianceMemberMessage = new AllianceMemberMessage();
            allianceMemberMessage.SetAllianceMemberEntry(entry);
            this.SendPiranhaMessage(allianceMemberMessage, 1);
        }

        private void OnMemberRemoved(LogicLong avatarId)
        {
            AllianceMemberRemovedMessage allianceMemberRemovedMessage = new AllianceMemberRemovedMessage();
            allianceMemberRemovedMessage.SetMemberAvatarId(avatarId);
            this.SendPiranhaMessage(allianceMemberRemovedMessage, 1);
        }

        private void OnOnlineMemberChanged()
        {
            AllianceOnlineStatusUpdatedMessage allianceOnlineStatusUpdatedMessage = new AllianceOnlineStatusUpdatedMessage();
            allianceOnlineStatusUpdatedMessage.SetMembersCount(this.Members.Count);
            allianceOnlineStatusUpdatedMessage.SetMembersOnline(this.m_onlineMembers.Count);
            this.SendPiranhaMessage(allianceOnlineStatusUpdatedMessage, 1);
        }

        private void OnStreamEntryAdded(StreamEntry entry)
        {
            AllianceStreamEntryMessage allianceStreamEntryMessage = new AllianceStreamEntryMessage();
            allianceStreamEntryMessage.SetStreamEntry(entry);
            this.SendPiranhaMessage(allianceStreamEntryMessage, 1);
        }

        private void OnStreamEntryRemoved(LogicLong id)
        {
            AllianceStreamEntryRemovedMessage allianceStreamEntryRemovedMessage = new AllianceStreamEntryRemovedMessage();
            allianceStreamEntryRemovedMessage.SetStreamEntryId(id);
            this.SendPiranhaMessage(allianceStreamEntryRemovedMessage, 1);
        }

        public void SendCapitalUpdate(AllianceSession joining = null)
        {
            if (this.Header.GetExpLevel() < LogicDataTables.GetGlobals().GetAllianceLevelCapitalUnlocks()) return;
            if (joining == null) this.SendPiranhaMessage(this.GetAllianceFulEntryUpdateMessage(), 1);
            var raid = Core.Capital.CapitalStore.Read(this.Id).Raid;
            if (raid == null) return;
            var season = Core.Capital.RaidMessages.Season(raid, this);
            var members = new Supercell.Magic.Logic.Message.Alliance.Capital.CapitalRaidMemberEntryListMessage();
            members.SetMemberEntryList(Core.Capital.RaidMessages.Members(raid));
            var map = raid.Target != null ? Core.Capital.RaidMessages.Visit(raid, this) : null;
            if (joining != null)
            {
                joining.SendPiranhaMessage(season, 1);
                joining.SendPiranhaMessage(members, 1);
                if (map != null) joining.SendPiranhaMessage(map, 1);
            }
            else
            {
                this.SendPiranhaMessage(season, 1);
                this.SendPiranhaMessage(members, 1);
                if (map != null) this.SendPiranhaMessage(map, 1);
            }
        }

        private AllianceCapitalInfo GetCapitalInfo(AllianceWarHeaderList headers)
        {
            if (this.Header.GetExpLevel() < LogicDataTables.GetGlobals().GetAllianceLevelCapitalUnlocks())
                return null;
            var capital = Core.Capital.CapitalStore.Read(this.Id);
            capital.UnlockDistricts();
            this.Header.SetDistrictsEnabled(true);
            this.Header.SetCapitalScore(capital.Score);
            // CapitalRaidState consumes type 4 from 22767 before opening the map.
            if (capital.Raid is { } raid)
            {
                var header = new AllianceWarHeaderData();
                header.SetAllianceWarType(4);
                header.SetAllianceWarStateId(raid.Season);
                header.SetAllianceWarState((int)(raid.Target == null ? Core.War.WarPhase.Searching : Core.War.WarPhase.Battle));
                if (raid.Target != null)
                {
                    header.SetAllianceWarId(raid.Id);
                    header.SetEnemyAllianceId(raid.Target.Id);
                }
                headers.Add(header);
            }
            return capital.Info();
        }

        public AllianceDataMessage GetAllianceDataMessage(LogicLong viewerId)
        {
            AllianceDataMessage allianceDataMessage = new AllianceDataMessage();
            AllianceFullEntry allianceFullEntry = new AllianceFullEntry();
            LogicArrayList<AllianceMemberEntry> memberEntryList = new LogicArrayList<AllianceMemberEntry>(this.Members.Count);

            allianceFullEntry.SetAllianceCapitalInfo(this.GetCapitalInfo(allianceFullEntry.GetAllianceWarHeaderList()));
            allianceFullEntry.SetAllianceHeaderEntry(this.Header);
            allianceFullEntry.SetAllianceDescription(this.Description);
            int now = TimeUtil.GetTimestamp();
            bool member = this.Members.ContainsKey(viewerId);
            if (this.Notice != null && (member || this.Notice.IsActive(now) && !this.IsFull()))
                allianceFullEntry.SetAllianceNotice(this.Notice.ToEntry(this, now, member));
            allianceFullEntry.SetAllianceMembers(memberEntryList);

            foreach (AllianceMemberEntry entry in this.Members.Values)
            {
                entry.SetMemberAgeInSeconds(this.GetMemberAgeInSeconds(entry.GetAvatarId()));
                memberEntryList.Add(entry);
            }

            this.AddWarHeaders(allianceFullEntry.GetAllianceWarHeaderList());

            allianceDataMessage.SetAllianceFullEntry(allianceFullEntry);

            return allianceDataMessage;
        }

        public AllianceFullEntryUpdateMessage GetAllianceFulEntryUpdateMessage()
        {
            AllianceFullEntryUpdateMessage allianceFullEntryUpdateMessage = new AllianceFullEntryUpdateMessage();

            allianceFullEntryUpdateMessage.SetAllianceCapitalInfo(this.GetCapitalInfo(allianceFullEntryUpdateMessage.GetAllianceWarHeaderList()));
            allianceFullEntryUpdateMessage.SetAllianceHeaderEntry(this.Header);
            this.AddWarHeaders(allianceFullEntryUpdateMessage.GetAllianceWarHeaderList());
            allianceFullEntryUpdateMessage.SetDescription(this.Description);
            allianceFullEntryUpdateMessage.SetAllianceNotice(this.Notice?.ToEntry(this, TimeUtil.GetTimestamp(), member: true));
            allianceFullEntryUpdateMessage.SetAllianceEventProgressList(new LogicArrayList<AllianceEventProgress>()); // the client crashes at login without a list

            return allianceFullEntryUpdateMessage;
        }

        public AllianceStreamMessage GetAllianceStreamMessage(LogicLong avatarId)
        {
            AllianceStreamMessage allianceStreamMessage = new AllianceStreamMessage();
            LogicArrayList<StreamEntry> streamEntryList = new LogicArrayList<StreamEntry>(this.StreamEntryList.Size());

            for (int i = 0; i < this.StreamEntryList.Size(); i++)
            {
                StreamEntry streamEntry = StreamManager.GetAllianceStream(this.StreamEntryList[i]);

                if (streamEntry != null)
                    streamEntryList.Add(streamEntry);
            }

            allianceStreamMessage.SetOwnAgeInClanInSeconds(this.GetMemberAgeInSeconds(avatarId));
            allianceStreamMessage.SetStreamEntries(streamEntryList);

            return allianceStreamMessage;
        }

        public void SendPiranhaMessage(PiranhaMessage piranhaMessage, int serverType)
        {
            foreach (AllianceSession session in this.m_onlineMembers.Values)
            {
                session.SendPiranhaMessage(piranhaMessage, serverType);
            }
        }

        public void AllowServerCommand(LogicServerCommand serverCommand)
        {
            foreach (long id in this.Members.Keys)
            {
                ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
                {
                    AccountId = id,
                    ServerCommand = serverCommand
                }, 9);
            }
        }
        
        public void SetAllianceSettings(string description, AllianceType type, int badgeId, int requiredScore, int requiredDuelScore, int requiredTownHallLevel, int warFrequency,
                                        LogicData region, LogicData chatLanguage, bool publishWarLog, bool allowWarChallenges, bool familyFriendly, LogicArrayList<LogicData> tagList)
        {
            int allianceLevel = this.Header.GetExpLevel();

            if (description == null)
                description = string.Empty;
            if (description.Length > 128)
                description = description.Substring(0, 128);

            type = (AllianceType)LogicMath.Clamp((int) type, (int)AllianceType.OPEN, (int)AllianceType.CLOSED);

            AllianceBadgeUtil.ParseAllianceBadgeLayer(badgeId, out LogicAllianceBadgeLayerData middle, out LogicAllianceBadgeLayerData background, out LogicAllianceBadgeLayerData foreground);

            if (middle != null && middle.GetRequiredClanLevel() > allianceLevel)
                middle = AllianceBadgeUtil.GetFirstUnlockedAllianceBadgeLayerByType(LogicAllianceBadgeLayerType.MIDDLE, allianceLevel);
            if (background != null && background.GetRequiredClanLevel() > allianceLevel)
                background = AllianceBadgeUtil.GetFirstUnlockedAllianceBadgeLayerByType(LogicAllianceBadgeLayerType.BACKGROUND, allianceLevel);
            if (foreground != null && foreground.GetRequiredClanLevel() > allianceLevel)
                foreground = AllianceBadgeUtil.GetFirstUnlockedAllianceBadgeLayerByType(LogicAllianceBadgeLayerType.FOREGROUND, allianceLevel);

            badgeId = AllianceBadgeUtil.GetAllianceBadgeId(middle, background, foreground);

            if (region != null && region.GetDataType() != LogicDataType.REGION)
                region = null;
            if (chatLanguage != null && chatLanguage.GetDataType() != LogicDataType.CHAT_LOCALE)
                chatLanguage = null;

            this.Description = description;
            this.Header.SetAllianceType(type);
            this.Header.SetAllianceBadgeInfo(badgeId);
            this.Header.SetRequiredScore(requiredScore);
            this.Header.SetRequiredDuelScore(requiredDuelScore);
            this.Header.SetRequiredTownHallLevel(requiredTownHallLevel);
            this.Header.SetAllianceWarFrequency(warFrequency);
            this.Header.SetRegion(region);
            this.Header.SetChatLanguage(chatLanguage);
            this.Header.SetPublishWarLog(publishWarLog);
            this.Header.SetAllowWarChallenges(allowWarChallenges);
            this.Header.SetFamilyFriendly(familyFriendly);
            this.Header.SetTagList(tagList);
            
            if (this.Members.Count != 0)
            {
                LogicAllianceSettingsChangedCommand allianceSettingsChangedCommand = new LogicAllianceSettingsChangedCommand();

                allianceSettingsChangedCommand.SetAllianceData(this.Id, badgeId);

                this.AllowServerCommand(allianceSettingsChangedCommand);
                this.SendPiranhaMessage(this.GetAllianceFulEntryUpdateMessage(), 1);
            }
        }
    }
}