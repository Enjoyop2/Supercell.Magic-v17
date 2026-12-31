namespace Supercell.Magic.Logic.Battle
{
    public interface LogicBattleActionListener
    {
        void OnBattleActionStarted(int type, int id);
        void OnBattleActionResponse(int type, int id, int data, int source);
    }
}
