using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class UIButton : MonoBehaviour
{
    [SerializeField] private UIButtonType buttonType;

    private void Awake()
    {
        GetComponent<UnityEngine.UI.Button>()
            .onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        switch (buttonType)
        {
            case UIButtonType.Start:
                EventManager.TriggerEvent(UIEventNames.StartClicked);
                break;

            case UIButtonType.Pause:
                EventManager.TriggerEvent(UIEventNames.PauseClicked);
                break;

            case UIButtonType.Resume:
                EventManager.TriggerEvent(UIEventNames.ResumeClicked);
                break;

            case UIButtonType.Restart:
                EventManager.TriggerEvent(UIEventNames.RestartClicked);
                break;

            case UIButtonType.Quit:
                EventManager.TriggerEvent(UIEventNames.QuitClicked);
                break;
        }
    }
}
