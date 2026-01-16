using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Tower tower;

    private void OnEnable()
    {
        EventManager.StartListening(GameEvents.GAME_STATE_CHANGED, OnGameStateChanged);
    }

    private void OnDisable()
    {
        EventManager.StopListening(GameEvents.GAME_STATE_CHANGED, OnGameStateChanged);
    }

    private void Awake()
    {
        if (enemySpawner == null)
            Debug.Log($"{GetType().Name}: EnemySpawner not assigned.");

        if (tower == null)
            Debug.Log($"{GetType().Name}: Tower not assigned.");

    }

    private void OnGameStateChanged(EventParam param)
    {
        if (param is GameStateParam gameStateParam)
        {
            switch (gameStateParam.state)
            {
                case GameState.Score:
                case GameState.Paused:
                    enemySpawner.Stop();
                    break;

                case GameState.Start:
                    enemySpawner.Reset();
                    break;

                case GameState.Playing:
                    tower.SetActive(true);
                    enemySpawner.Start();
                    break;
            }
        }
    }

}


public class EParamEnemy : EventParam
{
    public EnemyBehaviour enemy;

    public EParamEnemy(EnemyBehaviour _enemy)
    {
        this.enemy = _enemy;
    }
}
