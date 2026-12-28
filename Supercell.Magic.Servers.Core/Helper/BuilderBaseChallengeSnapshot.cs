namespace Supercell.Magic.Servers.Core.Helper
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>A posted Builder Base and its owner, both as they were at that moment.</summary>
    public static class BuilderBaseChallengeSnapshot
    {
        public static byte[] Create(LogicJSONObject village, LogicClientAvatar owner)
        {
            var bytes = new ByteStream(4096);
            bytes.WriteString(LogicJSONParser.CreateJSONString(village, 1536));
            owner.Encode(bytes);
            ZLibHelper.CompressInZLibFormat(bytes.GetByteArray().AsSpan(0, bytes.GetLength()).ToArray(), out byte[] snapshot);
            return snapshot;
        }

        public static LogicClientAvatar Read(byte[] snapshot, LogicClientHome home)
        {
            ZLibHelper.DecompressInMySQLFormat(snapshot, out byte[] data);
            var bytes = new ByteStream(data, data.Length);
            home.SetUncompressedHomeJSON(bytes.ReadString(900000));
            CompressibleStringHelper.Compress(home.GetCompressibleHomeJSON());
            var owner = new LogicClientAvatar();
            owner.Decode(bytes);
            return owner;
        }
    }
}
