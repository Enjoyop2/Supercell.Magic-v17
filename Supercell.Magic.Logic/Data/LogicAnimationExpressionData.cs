namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicAnimationExpressionData : LogicData
    {
        public LogicAnimationExpressionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetInherit() => this.GetValue("Inherit", 0);
        public string GetAnimType() => this.GetValue("AnimType", 0);
        public string GetAnimationBeginExpression() => this.GetValue("AnimationBeginExpression", 0);
        public string GetAnimationExpression() => this.GetValue("AnimationExpression", 0);
        public string GetAnimationEndExpression() => this.GetValue("AnimationEndExpression", 0);
    }
}
