namespace Supercell.Magic.Servers.Capital.Logic
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Message;

    internal sealed class DistrictSession
    {
        private static readonly Dictionary<long, DistrictSession> s_editors = new();
        private readonly long m_clan;
        private readonly long m_player;
        private readonly LogicCapitalDistrictData m_district;
        private int m_expires;
        private int m_tick;

        private DistrictSession(long clan, long player, LogicCapitalDistrictData district)
        {
            this.m_clan = clan;
            this.m_player = player;
            this.m_district = district;
            this.m_expires = TimeUtil.GetTimestamp() + 120;
        }

        internal static PiranhaMessage Visit(CapitalClan state, AllianceDocument clan, LogicClientAvatar player, LogicCapitalDistrictData district)
        {
            if (district == null || !state.Maps.TryGetValue(district.GetGlobalID(), out var map))
                return new VisitAllianceDistrictFailedMessage();
            var reply = new VisitedAllianceDistrictDataMessage();
            reply.SetVisitorAvatar(player);
            reply.SetOwnerAvatar(CapitalClan.Owner(clan));
            reply.SetCapitalContext(state.Context(district, clan));
            reply.SetLogicClientHome(CapitalClan.Home(state.Id, map));
            return reply;
        }

        internal static PiranhaMessage Open(long session, CapitalClan state, AllianceDocument clan, LogicClientAvatar player, GoOwnAllianceDistrictMessage request)
        {
            var district = request.GetDistrict();
            bool edit = request.IsEditMode();
            if (district == null || !state.Maps.TryGetValue(district.GetGlobalID(), out var map) || edit && !player.CanEditCapitalLayouts())
                return new GoOwnAllianceDistrictFailedMessage();

            if (district.GetInstanceID() == 0)
            {
                var mode = Load(state, clan, player, district, 7);
                mode.GetLevel().RefreshCapitalPlayerHouseGameObjects();
                Save(state, mode);
                map = state.Maps[district.GetGlobalID()];
            }
            int now = TimeUtil.GetTimestamp();
            s_editors.Remove(session);
            var reply = new OwnAllianceDistrictDataMessage();
            foreach (var (id, other) in s_editors)
            {
                if (other.m_expires <= now)
                    s_editors.Remove(id);
                else if (other.m_clan == state.Id && other.m_district == district)
                    reply.SetLockedForEditingByAvatarId(other.m_player);
            }
            if (edit && reply.GetLockedForEditingByAvatarId() == null)
            {
                s_editors[session] = new DistrictSession(state.Id, player.GetId(), district);
                reply.SetLockedForEditingByAvatarId(player.GetId());
            }
            reply.SetEditMode(edit);
            reply.SetCurrentTime(now);
            reply.SetPlayerAvatar(player);
            reply.SetOwnerAvatar(CapitalClan.Owner(clan));
            reply.SetCapitalContext(state.Context(district, clan));
            reply.SetLogicClientHome(CapitalClan.Home(state.Id, map));
            return reply;
        }

        internal static LogicGameMode Load(CapitalClan state, AllianceDocument clan, LogicClientAvatar player, LogicCapitalDistrictData district, int visitType)
        {
            var mode = new LogicGameMode();
            mode.LoadVisitState(CapitalClan.Home(state.Id, state.Maps[district.GetGlobalID()], false), CapitalClan.Owner(clan),
                player, 0, visitType, TimeUtil.GetTimestamp(), null, state.Context(district, clan));
            return mode;
        }

        internal static Dictionary<int, string> Defenses(CapitalClan state, AllianceDocument clan)
        {
            var maps = new Dictionary<int, string>();
            foreach (var id in state.Maps.Keys)
            {
                var district = (LogicCapitalDistrictData)LogicDataTables.GetDataById(id);
                var level = Load(state, clan, LogicClientAvatar.GetDefaultAvatar(), district, 7).GetLevel();
                var snapshot = new LogicJSONObject();
                level.SaveClanCapitalToJSON(snapshot, level.GetDefensiveLayout());
                maps.Add(id, LogicJSONParser.CreateJSONString(snapshot));
            }
            return maps;
        }

        internal static void Save(CapitalClan state, LogicGameMode mode)
        {
            var json = new LogicJSONObject();
            mode.GetLevel().CalculateCompletedCapitalUpgradeCountAndLoot();
            mode.SaveToJSON(json);
            state.Maps[mode.GetLevel().GetCapitalDistrict().GetGlobalID()] = LogicJSONParser.CreateJSONString(json);
        }

        internal static PiranhaMessage Turn(long session, CapitalClan state, AllianceDocument clan, LogicClientAvatar player, EditModeEndClientTurnMessage turn)
        {
            int now = TimeUtil.GetTimestamp();
            if (!s_editors.TryGetValue(session, out var editor) || editor.m_clan != state.Id || editor.m_player != (long)player.GetId()
                || editor.m_expires <= now || !player.CanEditCapitalLayouts())
                return new ExitOwnAllianceDistrictMessage();

            int end = turn.GetSubTick();
            if (end <= editor.m_tick) return null;
            if (end - editor.m_tick > 2400) return new ExitOwnAllianceDistrictMessage();
            var commands = turn.GetCommands();
            var mode = commands.Size() > 0 ? Load(state, clan, player, editor.m_district, 9) : null;
            for (int i = 0; i < commands.Size(); i++)
            {
                var command = commands[i];
                if (command.GetExecuteSubTick() < editor.m_tick || command.GetExecuteSubTick() >= end || !EditorFields.Valid(command, mode.GetLevel()))
                {
                    s_editors.Remove(session);
                    return new ExitOwnAllianceDistrictMessage();
                }
            }
            if (commands.Size() > 0)
            {
                for (int i = 0; i < commands.Size(); i++)
                {
                    commands[i].SetExecuteSubTick(commands[i].GetExecuteSubTick() - editor.m_tick);
                    mode.GetCommandManager().AddCommand(commands[i]);
                }
                for (int tick = editor.m_tick; tick < end; tick++)
                    mode.UpdateOneSubTick();
                Save(state, mode);
            }
            editor.m_tick = end;
            editor.m_expires = now + 120;
            return null;
        }
    }
}
