namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using Supercell.Magic.Titan.Math;

    public class GameHomeLock
    {
        public LogicLong AttackerId { get; set; }
        public LogicLong RevengeReplayId { get; set; }
        internal RevengeDefenderSnapshot Defender { get; set; }
        public int HomeServerId { get; set; }

        private long m_deadline = long.MaxValue;
        public bool Expired => Environment.TickCount64 >= this.m_deadline;
        public void AwaitSettlement() => this.m_deadline = Environment.TickCount64 + 30000;
    }
}
