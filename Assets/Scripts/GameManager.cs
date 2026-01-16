using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Score")]
    public int Score { get; private set; } = 0;

    [Header("Game State")]
    [SerializeField] private GameState currentState;
    public GameState CurrentState => currentState;

    public PlayerControl playerControl;

    private bool boardPlaced { get; set; } = false;

    void OnEnable()
    {
        EventManager.StartListening("OnGameBoardPlaced", OnGameBoardPlaced);
        EventManager.StartListening(UIEventNames.StartClicked, OnStartClicked);
        EventManager.StartListening(UIEventNames.RestartClicked, OnRestartClicked);
        EventManager.StartListening("EnemyDied", OnEnemyDied);
    }

    void OnDisable()
    {
        EventManager.StopListening("OnGameBoardPlaced", OnGameBoardPlaced);
        EventManager.StopListening(UIEventNames.StartClicked, OnStartClicked);
        EventManager.StopListening(UIEventNames.RestartClicked, OnRestartClicked);
        EventManager.StopListening("EnemyDied", OnEnemyDied);
    }


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (playerControl == null)
            Debug.Log($"{GetType().Name} PlayerControl is not assigned !");
    }

    void Start()
    {
        SetState(GameState.Start);
    }

    private void StateStart()
    {
        ResetScore();
        playerControl.SetControl(EControlState.Menu);
    }

    private void StatePlaying()
    {
        if (!boardPlaced) { playerControl.SetControl(EControlState.Placement); return;  }
        playerControl.SetControl(EControlState.Play);
    }

    private void OnGameBoardPlaced(EventParam param)
    {
        boardPlaced = true;
        playerControl.SetControl(EControlState.Play);
    }


    private void OnStartClicked(EventParam param)
    {
        SetState(GameState.Playing);
    }

    private void OnRestartClicked(EventParam param)
    {
        SetState(GameState.Start);
    }

    private void OnEnemyDied(EventParam param)
    {
        AddScore(1);
    }


    public void SetState(GameState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        // broadcast via EventManager
        EventManager.TriggerEvent(GameEvents.GAME_STATE_CHANGED, new GameStateParam(currentState));

        SetUI(newState);

        switch (newState)
        {
            case GameState.Start:
                StateStart();
                break;

            case GameState.Playing:
                StatePlaying();
                break;
        }
        
    }


    public void AddScore(int amount)
    {
        Score += amount;
        EventManager.TriggerEvent("ScoreChanged", null);
    }

    public void ResetScore()
    {
        Score = 0;
        EventManager.TriggerEvent("ScoreChanged", null);
    }


    public void SetUI(GameState state)
    {
        switch (state)
        {
            case GameState.Start:
                UIManager.Instance.ShowPanel(UIPanel.Start);
                break;
            case GameState.Playing:
                UIManager.Instance.ShowPanel(UIPanel.Playing);
                break;
            case GameState.Paused:
                UIManager.Instance.ShowPanel(UIPanel.Pause);
                break;
            case GameState.Score:
                UIManager.Instance.ShowPanel(UIPanel.Score);
                break;
        }

    }


    public void PlayerDeath()
    {
        SetState(GameState.Score);
    }

}


public enum GameState
{
    Start,        // lancement / init AR
    Playing,    // jeu actif (tir, ennemis)
    Paused,
    Score
}



public class GameStateParam : EventParam
{
    public GameState state;

    public GameStateParam(GameState state)
    {
        this.state = state;
    }
}


