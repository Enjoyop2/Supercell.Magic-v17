namespace Supercell.Magic.Servers.War.Logic
{
	public sealed class WarAttack
	{
		public long AttackerId
		{
			get; set;
		}
		public long DefenderId
		{
			get; set;
		}
		public long LiveReplayId
		{
			get; set;
		}
		public long ReplayId
		{
			get; set;
		}
		public int StartTime
		{
			get; set;
		}
		public int RevealTime
		{
			get; set;
		}
		public int FinishTime
		{
			get; set;
		}
		public int NewStars
		{
			get; set;
		}
		public int Stars
		{
			get; set;
		}
		public int Destruction
		{
			get; set;
		}
		public int Duration
		{
			get; set;
		}
		public bool Finished
		{
			get; set;
		}
	}
}