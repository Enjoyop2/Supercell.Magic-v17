namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Titan.Util;

    public class LogicCompoundArea : LogicArrayList<LogicRect>
    {
        public void AddArea(int x, int y, int width, int height)
        {
            this.Add(new LogicRect(x, y, x + width, y + height));
        }

        public LogicCompoundArea Clone()
        {
            LogicCompoundArea clone = new LogicCompoundArea();

            for (int i = 0; i < this.Size(); i++)
            {
                clone.Add(new LogicRect(this[i].GetStartX(), this[i].GetStartY(), this[i].GetEndX(), this[i].GetEndY()));
            }

            return clone;
        }
    }
}
