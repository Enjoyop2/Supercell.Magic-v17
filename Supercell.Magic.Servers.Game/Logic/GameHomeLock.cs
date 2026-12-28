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

        // Home can still be finishing the battle after the attacker disconnects.
        // Bound that grace period in case the Home process or its reply was lost.
        private long m_deadline = long.MaxValue;
        public bool Expired => Environment.TickCount64 >= this.m_deadline;
        public void AwaitSettlement() => this.m_deadline = Environment.TickCount64 + 30000;
    }
}
