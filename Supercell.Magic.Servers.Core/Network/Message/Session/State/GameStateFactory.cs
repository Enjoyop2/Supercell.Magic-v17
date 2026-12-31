namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Titan.Debug;

    public static class GameStateFactory
    {
        public static GameState CreateByType(GameStateType type)
        {
            switch (type)
            {
                case GameStateType.REENGAGEMENT_ATTACK: return new GameReengagementAttackState();
                case GameStateType.HOME: return new GameHomeState();
                case GameStateType.NPC_ATTACK: return new GameNpcAttackState();
                case GameStateType.NPC_DUEL: return new GameNpcDuelState();
                case GameStateType.MATCHED_ATTACK: return new GameMatchedAttackState();
                case GameStateType.CHALLENGE_ATTACK: return new GameChallengeAttackState();
                case GameStateType.FAKE_ATTACK: return new GameFakeAttackState();
                case GameStateType.VISIT: return new GameVisitState();
                case GameStateType.BUILDER_BASE_ATTACK: return new GameBuilderBaseAttackState();
                case GameStateType.ALLIANCE_WAR: return new GameWarState();

                default:
                    Debugger.Error("GameStateFactory: unknown game state type: " + type);
                    return null;
            }
        }
    }
}