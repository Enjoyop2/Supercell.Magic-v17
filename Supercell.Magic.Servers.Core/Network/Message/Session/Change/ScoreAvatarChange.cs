namespace Supercell.Magic.Servers.Core.Network.Message.Session.Change
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class ScoreAvatarChange : AvatarChange
    {
        public int LeagueTier { get; set; }
        public int ScoreGain { get; set; }
        public bool Attacker { get; set; }

        public LogicLeagueData PrevLeagueData { get; set; }
        public LogicLeagueData LeagueData { get; set; }

        public override void Decode(ByteStream stream)
        {
            this.ScoreGain = stream.ReadVInt();
            this.Attacker = stream.ReadBoolean();

            this.PrevLeagueData = (LogicLeagueData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.LEAGUE);
            this.LeagueData = (LogicLeagueData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.LEAGUE);
            if (this.LeagueData == null)
                this.LeagueTier = stream.ReadVInt();
        }

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.ScoreGain);
            stream.WriteBoolean(this.Attacker);

            ByteStreamHelper.WriteDataReference(stream, this.PrevLeagueData);
            ByteStreamHelper.WriteDataReference(stream, this.LeagueData);
            if (this.LeagueData == null)
                stream.WriteVInt(this.LeagueTier);
        }

        public override void ApplyAvatarChange(LogicClientAvatar avatar)
        {
            avatar.SetScore(LogicMath.Max(avatar.GetScore() + this.ScoreGain, 0));
            if (this.LeagueData == null)
            {
                avatar.SetLeagueTier(this.LeagueTier);
                return;
            }
            avatar.SetLeagueType(this.LeagueData.GetInstanceID());

            if (this.PrevLeagueData != null)
            {
                if (this.Attacker)
                {
                    if (this.ScoreGain < 0)
                    {
                        avatar.SetAttackLoseCount(avatar.GetAttackLoseCount() + 1);
                    }
                    else
                    {
                        avatar.SetAttackWinCount(avatar.GetAttackWinCount() + 1);
                    }
                }
                else
                {
                    if (this.ScoreGain < 0)
                    {
                        avatar.SetDefenseLoseCount(avatar.GetDefenseLoseCount() + 1);
                    }
                    else
                    {
                        avatar.SetDefenseWinCount(avatar.GetDefenseWinCount() + 1);
                    }
                }
            }
        }

        public override void ApplyAvatarChange(AllianceMemberEntry memberEntry)
        {
            memberEntry.SetScore(LogicMath.Max(memberEntry.GetScore() + this.ScoreGain, 0));
            if (this.LeagueData == null)
                memberEntry.SetLeagueType(this.LeagueTier);
        }

        public override AvatarChangeType GetAvatarChangeType()
        {
            return AvatarChangeType.SCORE;
        }
    }
}