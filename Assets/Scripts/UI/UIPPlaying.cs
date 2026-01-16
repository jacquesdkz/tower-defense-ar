using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIPPlaying : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;


    private void OnEnable()
    {
        EventManager.StartListening("ScoreChanged", OnScoreChanged);
    }

    private void OnDisabled()
    {
        EventManager.StopListening("ScoreChanged", OnScoreChanged);
    }

    private void Awake()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("UIPScore : GameManager introuvable");
            return;
        }

        scoreText.text = "";
    }

    private void OnScoreChanged(EventParam param)
    {
        if (GameManager.Instance.Score == 0) { scoreText.text = " "; return; }

        scoreText.text = GameManager.Instance.Score.ToString();
    }


}
