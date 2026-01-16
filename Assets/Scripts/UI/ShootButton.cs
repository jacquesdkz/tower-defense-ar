using UnityEngine;

public class ShootButton : MonoBehaviour
{
    public void OnClick()
    {
        //EventManager.Instance.OnShoot.Invoke();
        EventManager.TriggerEvent("OnShoot", null);
    }
}