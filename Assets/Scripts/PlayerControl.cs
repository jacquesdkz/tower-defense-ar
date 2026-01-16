using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public static PlayerControl Instance { get; private set; }

    public float sensitivity = 0.5f; // ajustable
    public float maxRotateSpeed = 90f;

    private Vector2 previousDelta = Vector2.zero;

    [SerializeField] private EControlState controlState = EControlState.Menu;
    private PlaceOnPlane placementControl;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        controlState = EControlState.Menu;

        if (placementControl == null)
            placementControl = gameObject.GetComponent<PlaceOnPlane>();
            if (placementControl == null)
                Debug.Log($"{GetType().Name}: placementControl is not assigned");


    }



    public void DebugLog(InputAction.CallbackContext ctx)
    {
        //Debug.Log("Rotate detected: " + ctx.phase);
    }

    public void OnRotate(InputAction.CallbackContext ctx)
    {
        Debug.Log("Rotate detected: " + ctx.phase);
        if (!ctx.performed) return;

        Vector2 delta = ctx.ReadValue<Vector2>();
        if (delta == Vector2.zero) return;

        // Calcul de la direction de rotation : signe selon le delta
        float sign = Mathf.Sign(Vector2.Dot(delta, previousDelta) + 0.0001f); // évite 0

        float intensity = delta.magnitude * sensitivity;
        float rotateAmount = Mathf.Clamp(intensity * sign * maxRotateSpeed, -maxRotateSpeed, maxRotateSpeed);

        previousDelta = delta;

        EventManager.TriggerEvent("RotateAxis",
            new EventParamFloat { Value = rotateAmount });
    }


    public void OnRotateCancel(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            Debug.Log("Rotate canceled");
            EventManager.TriggerEvent(
                "RotateAxis",
                new EventParamFloat { Value = 0f }
            );
        }
    }

    public void RotateLeft()
    {
        //EventManager.Instance.OnRotateLeft.Invoke();
    }

    public void RotateRight()
    {
        //EventManager.Instance.OnRotateRight.Invoke();
    }

    public void Shoot()
    {
        //EventManager.Instance.OnShoot.Invoke();
    }

    public void SetControl(EControlState state)
    {
        controlState = state;
        switch(controlState)
        {
            case EControlState.Menu:
                placementControl.activate = false;
                break;

            case EControlState.Placement:
                placementControl.activate = true; 
                break;

            case EControlState.Play:
                placementControl.activate = false;
                break;
        }
    }
}

public enum EControlState
{
    Menu,
    Placement,
    Play
}


public class EventParamFloat : EventParam
{
    public float Value;
}
