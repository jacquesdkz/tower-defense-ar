using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPScore : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("UIPScore : GameManager introuvable");
            return;
        }

        scoreText.text = GameManager.Instance.Score.ToString();
    }
}
