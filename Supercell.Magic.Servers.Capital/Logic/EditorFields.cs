namespace Supercell.Magic.Servers.Capital.Logic
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    // Home commands expose their private fields through the native encoder. Inspect
    // the numeric arguments before letting any command in the batch touch the map.
    internal sealed class EditorFields : ChecksumEncoder
    {
        private readonly List<int> m_values = new();
        public override void WriteVInt(int value) => this.m_values.Add(value);
        public override void WriteInt(int value) => this.m_values.Add(value);
        public override void WriteByte(byte value) => this.m_values.Add(value);

        internal static bool Valid(LogicCommand command, LogicLevel level)
        {
            // Slot 1 belongs to the war base (LogicSwitchDefensiveLayoutCommand).
            static bool DistrictLayout(int id) => id is 0 or 2 or 3;

            bool Position(int id, int x, int y, bool inventory)
            {
                var target = level.GetGameObjectManager().GetGameObjectByID(id);
                if (target == null) return false;
                if (inventory && x == -1 && y == -1) return true;
                return x >= 0 && y >= 0 && x <= LogicLevel.TILEMAP_SIZE_X - target.GetWidthInTiles() &&
                    y <= LogicLevel.TILEMAP_SIZE_Y - target.GetHeightInTiles();
            }

            if (command.IsServerCommand() || !command.IsCapitalDistrictEditModeCommand())
                return false;

            var fields = new EditorFields();
            command.Encode(fields);
            var v = fields.m_values;
            switch (command.GetCommandType())
            {
                case LogicCommandType.TOGGLE_WALL_GATE:
                    return DistrictLayout(v[2]);
                case LogicCommandType.TOGGLE_MULTIPLE_WALL_GATES:
                    return DistrictLayout(v[0]);
                case LogicCommandType.MOVE_BUILDING_EDIT_MODE:
                    return v[1] == 0 && DistrictLayout(v[2]) && Position(v[5], v[3], v[4], true);
                case LogicCommandType.MOVE_MULTIPLE_BUILDINGS_EDIT_MODE:
                    if (!DistrictLayout(v[0])) return false;
                    for (int i = 3; i < v.Count - 1; i += 4)
                        if (!Position(v[i - 1], v[i], v[i + 1], true) || v[i + 2] != 0)
                            return false;
                    break;
                case LogicCommandType.MOVE_MULTIPLE_BUILDING:
                    for (int i = 1; i < v.Count - 1; i += 4)
                        if (!Position(v[i + 2], v[i], v[i + 1], false) || v[i + 3] != 0)
                            return false;
                    break;
            }
            return true;
        }
    }
}
