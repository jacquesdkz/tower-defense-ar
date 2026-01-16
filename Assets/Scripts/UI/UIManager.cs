using System;
using UnityEngine;

public enum UIPanel
{
    Start,
    Playing,
    Pause,
    Score
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    // ===== UI EVENTS (dans le domaine UI) =====
    public static event Action<UIPanel> ShowPanelEvent;

    [Header("Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject playingPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject scorePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        ShowPanelEvent += ShowPanel;
    }

    private void OnDisable()
    {
        ShowPanelEvent -= ShowPanel;
    }

    private void Start()
    {
        ShowPanel(UIPanel.Start);
    }

    public void ShowPanel(UIPanel panel)
    {
        // Désactive tout
        startPanel.SetActive(false);
        playingPanel.SetActive(false);
        pausePanel.SetActive(false);
        scorePanel.SetActive(false);

        // Active le bon panel
        switch (panel)
        {
            case UIPanel.Start:
                startPanel.SetActive(true);
                break;

            case UIPanel.Playing:
                playingPanel.SetActive(true);
                break;

            case UIPanel.Pause:
                pausePanel.SetActive(true);
                break;

            case UIPanel.Score:
                scorePanel.SetActive(true);
                break;
        }
    }

    // ===== API SIMPLE POUR LE RESTE DU JEU =====
    public static void Show(UIPanel panel)
    {
        ShowPanelEvent?.Invoke(panel);
    }

}

public static class UIEventNames
{
    public const string StartClicked = "UI_StartClicked";
    public const string PauseClicked = "UI_PauseClicked";
    public const string ResumeClicked = "UI_ResumeClicked";
    public const string RestartClicked = "UI_RestartClicked";
    public const string QuitClicked = "UI_QuitClicked";
}
