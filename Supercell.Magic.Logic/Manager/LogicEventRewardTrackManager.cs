namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicEventRewardTrackManager
    {
        private readonly Dictionary<int, Dictionary<int, LogicEventRewardTrack>> m_trackMaps = new Dictionary<int, Dictionary<int, LogicEventRewardTrack>>();

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_trackMaps.Clear();

            LogicJSONArray eventIdArray = jsonObject.GetJSONArray("eventIds");
            LogicJSONArray trackMapArray = jsonObject.GetJSONArray("trackMaps");

            if (eventIdArray == null || trackMapArray == null)
            {
                return;
            }

            for (int i = 0; i < LogicMath.Min(eventIdArray.Size(), trackMapArray.Size()); i++)
            {
                LogicJSONNumber eventId = eventIdArray.GetJSONNumber(i);
                LogicJSONObject trackMapObject = trackMapArray.GetJSONObject(i);

                if (eventId == null || trackMapObject == null)
                {
                    continue;
                }

                Dictionary<int, LogicEventRewardTrack> tracks = LogicEventRewardTrackManager.LoadTracks(trackMapObject);

                if (tracks.Count > 0)
                {
                    this.m_trackMaps[eventId.GetIntValue()] = tracks;
                }
            }
        }

        private static Dictionary<int, LogicEventRewardTrack> LoadTracks(LogicJSONObject jsonObject)
        {
            Dictionary<int, LogicEventRewardTrack> tracks = new Dictionary<int, LogicEventRewardTrack>();
            LogicJSONArray trackIdArray = jsonObject.GetJSONArray("trackIds");
            LogicJSONArray trackArray = jsonObject.GetJSONArray("tracks");

            for (int i = 0; trackIdArray != null && trackArray != null && i < LogicMath.Min(trackIdArray.Size(), trackArray.Size()); i++)
            {
                LogicJSONNumber trackId = trackIdArray.GetJSONNumber(i);
                LogicJSONObject trackObject = trackArray.GetJSONObject(i);

                if (trackId == null || trackObject == null)
                {
                    continue;
                }

                LogicEventRewardTrack track = new LogicEventRewardTrack();
                track.Load(trackObject);
                tracks[trackId.GetIntValue()] = track;
            }

            return tracks;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_trackMaps.Count > 0)
            {
                LogicJSONArray eventIdArray = new LogicJSONArray(this.m_trackMaps.Count);
                LogicJSONArray trackMapArray = new LogicJSONArray(this.m_trackMaps.Count);

                foreach (KeyValuePair<int, Dictionary<int, LogicEventRewardTrack>> trackMap in this.m_trackMaps.OrderBy(map => map.Key))
                {
                    LogicJSONArray trackIdArray = new LogicJSONArray(trackMap.Value.Count);
                    LogicJSONArray trackArray = new LogicJSONArray(trackMap.Value.Count);

                    foreach (KeyValuePair<int, LogicEventRewardTrack> track in trackMap.Value.OrderBy(track => track.Key))
                    {
                        trackIdArray.Add(new LogicJSONNumber(track.Key));
                        trackArray.Add(track.Value.Save());
                    }

                    LogicJSONObject trackMapObject = new LogicJSONObject();

                    trackMapObject.Put("trackIds", trackIdArray);
                    trackMapObject.Put("tracks", trackArray);
                    eventIdArray.Add(new LogicJSONNumber(trackMap.Key));
                    trackMapArray.Add(trackMapObject);
                }

                jsonObject.Put("eventIds", eventIdArray);
                jsonObject.Put("trackMaps", trackMapArray);
            }

            return jsonObject;
        }

        public void LoadingFinished(LogicLevel level) => this.Tick(level);

        internal void Tick(LogicLevel level)
        {
            if (level.GetState() != 1 || level.GetCapitalDistrict() != null)
            {
                return;
            }

            int currentTimestamp = level.GetGameMode().GetCurrentTime();

            foreach (int eventId in this.m_trackMaps.Keys.OrderBy(id => id).ToArray())
            {
                if (LogicEventRewardTrackManager.IsSeasonPassEvent(level, eventId))
                    continue;

                foreach (int trackId in this.m_trackMaps[eventId].Where(track => !track.Value.SkipsManagerEndOfLife() && track.Value.GetEndTime() < currentTimestamp).Select(track => track.Key).OrderBy(id => id).ToArray())
                {
                    this.EndTrack(level, eventId, trackId);
                }
            }
        }

        // The season pass manager ends its own tracks.
        private static bool IsSeasonPassEvent(LogicLevel level, int eventId)
        {
            LogicCalendarEvent calendarEvent = level.GetCalendar().GetCalendarEventById(eventId);

            return calendarEvent != null
                ? calendarEvent.GetCalendarEventType() == LogicCalendarEventSeasonPass.EVENT_TYPE
                : level.GetSeasonPassManager().GetActiveEventId() == eventId;
        }

        public LogicEventRewardTrack GetTrack(int eventId, int trackId)
        {
            return this.m_trackMaps.TryGetValue(eventId, out Dictionary<int, LogicEventRewardTrack> tracks) && tracks.TryGetValue(trackId, out LogicEventRewardTrack track)
                ? track
                : null;
        }

        public bool AddTrack(int eventId, int trackId, LogicEventRewardTrack track)
        {
            if (!this.m_trackMaps.TryGetValue(eventId, out Dictionary<int, LogicEventRewardTrack> tracks))
            {
                this.m_trackMaps[eventId] = tracks = new Dictionary<int, LogicEventRewardTrack>();
            }

            return tracks.TryAdd(trackId, track);
        }

        public void GetTrackIds(int eventId, LogicArrayList<int> trackIds)
        {
            trackIds.Clear();

            if (this.m_trackMaps.TryGetValue(eventId, out Dictionary<int, LogicEventRewardTrack> tracks))
            {
                foreach (int trackId in tracks.Keys.OrderBy(id => id))
                {
                    trackIds.Add(trackId);
                }
            }
        }

        public bool RemoveTrack(int eventId, int trackId)
        {
            if (this.GetTrack(eventId, trackId) == null)
            {
                return false;
            }

            this.m_trackMaps[eventId].Remove(trackId);

            if (this.m_trackMaps[eventId].Count == 0)
            {
                this.m_trackMaps.Remove(eventId);
            }

            return true;
        }

        internal int PurchaseTier(LogicLevel level, int eventId, int trackId)
        {
            if (!this.m_trackMaps.TryGetValue(eventId, out var tracks))
                return 10;
            if (trackId >= 0)
            {
                if (!tracks.TryGetValue(trackId, out var selected))
                    return 11;
                if (selected.IsTierUnlockLinked())
                    return 2;
            }

            var advances = new List<(LogicEventRewardTrack Track, long Amount)>();
            long progress = 0;
            int cost = 0;
            foreach (var pair in tracks)
            {
                if (trackId < 0 ? !pair.Value.IsTierUnlockLinked() : pair.Key != trackId)
                    continue;
                long amount = pair.Value.GetProgressToNextTier(out int price);
                if (amount < 1)
                    continue;
                if (price < 1)
                    return 2;
                advances.Add((pair.Value, amount));
                progress = System.Math.Max(progress, amount);
                cost = System.Math.Max(cost, price);
            }
            if (progress == 0)
                return 0;
            var player = level.GetPlayerAvatar();
            if (!player.HasEnoughDiamonds(cost, true, level))
                return 11;
            player.UseDiamonds(cost);
            player.GetChangeListener().DiamondPurchaseMade(35, eventId, (int) progress, cost, level.GetVillageType());
            foreach (var advance in advances)
                advance.Track.SetProgress(advance.Track.GetProgress() + advance.Amount);
            return 0;
        }

        internal bool HasTracks(int eventId) => this.m_trackMaps.ContainsKey(eventId);

        internal void RemoveEventTracks(int eventId) => this.m_trackMaps.Remove(eventId);

        internal void EndEvent(LogicLevel level, int eventId)
        {
            if (this.m_trackMaps.TryGetValue(eventId, out var tracks))
                foreach (int trackId in tracks.Keys.OrderBy(id => id).ToArray())
                    this.EndTrack(level, eventId, trackId);
        }

        private void EndTrack(LogicLevel level, int eventId, int trackId)
        {
            var track = this.GetTrack(eventId, trackId);
            if (track == null)
                return;
            var granted = new Titan.Util.LogicArrayList<int>();
            if (track.AutoClaimAtEnd() && (track.GetDiamondSource() != LogicCalendarEventClanProgress.DIAMOND_SOURCE ||
                                           LogicClanProgressEventUtil.CanClaimEventRewards(level.GetPlayerAvatar(), eventId)))
            {
                long progress = track.GetProgress();
                for (int tier = 0; tier < track.GetTiers().Size(); tier++)
                {
                    var reward = track.GetRewardIfClaimable(tier, progress);
                    if (reward != null && reward.GetData() is not Data.LogicVariableData &&
                        LogicEventRewardTrackUtil.ClaimReward(tier, progress, track, level, false, 0))
                        granted.Add(tier);
                }
            }
            level.GetGameListener()?.EventTrackRewardsGranted(track, granted);
            this.RemoveTrack(eventId, trackId);
        }
    }
}
