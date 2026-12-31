namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Titan.Util;

    public static class SharedLayouts
    {
        public static LayoutShareCodeMessage Publish(LogicLevel level, int village, int layout, bool draft)
        {
            var positions = new LogicArrayList<LogicObjectPosition>();
            var manager = level.GetGameObjectManagerAt(village);
            foreach (var type in new[] { LogicGameObjectType.BUILDING, LogicGameObjectType.TRAP,
                                        LogicGameObjectType.HERO_FLAG, LogicGameObjectType.DECO })
            {
                var objects = manager.GetGameObjects(type);
                for (int i = 0; i < objects.Size(); i++)
                {
                    var item = objects[i];
                    if (item.GetLayoutComponent() == null)
                        continue;
                    var position = item.GetPositionLayout(layout, draft);
                    if (position.m_x < 0 || position.m_y < 0)
                        continue;
                    var entry = new LogicObjectPosition();
                    entry.SetData(item.GetData());
                    entry.SetX(position.m_x);
                    entry.SetY(position.m_y);
                    entry.SetStage(item.GetStageLayout(layout, draft));
                    positions.Add(entry);
                }
            }
            // Shared layouts must survive later edits.
            var snapshot = new SharedLayoutMessage();
            snapshot.SetVillageType(village);
            snapshot.SetPositions(positions);
            snapshot.Encode();
            string code = Guid.NewGuid().ToString("N");
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "INSERT INTO kv_store(db_name,kv_key,value) VALUES('shared-layout',@code,@data)";
            cmd.Bind("@code", code);
            cmd.Bind("@data", Convert.ToBase64String(snapshot.GetMessageBytes(), 0, snapshot.GetEncodingLength()));
            cmd.ExecuteNonQuery();
            var result = new LayoutShareCodeMessage();
            result.SetLayoutShareCode(code);
            return result;
        }

        public static SharedLayoutMessage Read(string code)
        {
            var result = new SharedLayoutMessage();
            if (!Guid.TryParseExact(code, "N", out _))
                return result;
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "SELECT value FROM kv_store WHERE db_name='shared-layout' AND kv_key=@code";
            cmd.Bind("@code", code);
            if (cmd.ExecuteScalar() is string data)
            {
                var bytes = Convert.FromBase64String(data);
                result.GetByteStream().SetByteArray(bytes, bytes.Length);
                result.Decode();
                result.GetByteStream().ResetOffset();
            }
            return result;
        }
    }
}
