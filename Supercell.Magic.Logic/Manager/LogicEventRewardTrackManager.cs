namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicEventRewardTrackManager: the reward tracks of the home, by event and track id.</summary>
    public class LogicEventRewardTrackManager
    {
        private readonly Dictionary<int, Dictionary<int, LogicEventRewardTrack>> m_trackMaps = new Dictionary<int, Dictionary<int, LogicEventRewardTrack>>();

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray eventIdArray = jsonObject.GetJSONArray("eventIds");
            LogicJSONArray trackMapArray = jsonObject.GetJSONArray("trackMaps");

            if (eventIdArray == null || trackMapArray == null)
            {
                return;
            }

            for (int i = 0; i < LogicMath.Min(eventIdArray.Size(), trackMapArray.Size()); i++)
            {
                Dictionary<int, LogicEventRewardTrack> tracks = LogicEventRewardTrackManager.LoadTracks(trackMapArray.GetJSONObject(i));

                if (tracks.Count > 0)
                {
                    this.m_trackMaps[eventIdArray.GetJSONNumber(i).GetIntValue()] = tracks;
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
                LogicEventRewardTrack track = new LogicEventRewardTrack();
                track.Load(trackArray.GetJSONObject(i));
                tracks[trackIdArray.GetJSONNumber(i).GetIntValue()] = track;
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

                foreach (KeyValuePair<int, Dictionary<int, LogicEventRewardTrack>> trackMap in this.m_trackMaps)
                {
                    LogicJSONArray trackIdArray = new LogicJSONArray(trackMap.Value.Count);
                    LogicJSONArray trackArray = new LogicJSONArray(trackMap.Value.Count);

                    foreach (KeyValuePair<int, LogicEventRewardTrack> track in trackMap.Value)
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

        /// <summary>Forgets the tracks that ended while the player was away.</summary>
        public void LoadingFinished(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return;
            }

            int currentTimestamp = level.GetGameMode().GetCurrentTime();

            foreach (int eventId in this.m_trackMaps.Keys.ToArray())
            {
                foreach (int trackId in this.m_trackMaps[eventId].Where(track => track.Value.GetEndTime() < currentTimestamp).Select(track => track.Key).ToArray())
                {
                    this.RemoveTrack(eventId, trackId);
                }
            }
        }

        public LogicEventRewardTrack GetTrack(int eventId, int trackId)
        {
            return this.m_trackMaps.TryGetValue(eventId, out Dictionary<int, LogicEventRewardTrack> tracks) && tracks.TryGetValue(trackId, out LogicEventRewardTrack track)
                ? track
                : null;
        }

        /// <summary>A track that is there already stays.</summary>
        public bool AddTrack(int eventId, int trackId, LogicEventRewardTrack track)
        {
            if (!this.m_trackMaps.TryGetValue(eventId, out Dictionary<int, LogicEventRewardTrack> tracks))
            {
                this.m_trackMaps[eventId] = tracks = new Dictionary<int, LogicEventRewardTrack>();
            }

            return tracks.TryAdd(trackId, track);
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
    }
}
