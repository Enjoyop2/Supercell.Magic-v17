namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>The frozen defender is sent to Home. Only an attack has a live replay and reserves an attempt.</summary>
    public sealed class GameWarState : GameVisitState
    {
        public LogicLong WarId { get; set; }
        public LogicLong LiveReplayId { get; set; }
        public int WarType { get; set; }
        public LogicBattleModifierData BattleModifier { get; set; }
        public int PreviousStars { get; set; }

        public override GameStateType GetGameStateType() => GameStateType.ALLIANCE_WAR;

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            stream.WriteLong(this.WarId);
            stream.WriteVInt(this.WarType);
            ByteStreamHelper.WriteDataReference(stream, this.BattleModifier);
            stream.WriteBoolean(this.LiveReplayId != null);
            if (this.LiveReplayId != null)
            {
                stream.WriteLong(this.LiveReplayId);
                stream.WriteVInt(this.PreviousStars);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.WarId = stream.ReadLong();
            this.WarType = stream.ReadVInt();
            this.BattleModifier = (LogicBattleModifierData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
            if (stream.ReadBoolean())
            {
                this.LiveReplayId = stream.ReadLong();
                this.PreviousStars = stream.ReadVInt();
            }
        }
    }
}
