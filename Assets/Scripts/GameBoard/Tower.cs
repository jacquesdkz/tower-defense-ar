using UnityEngine;
using UnityEngine.UIElements;

public class Tower : MonoBehaviour
{
    public float rotationSpeed = 90f;
    private float rotateAxis;

    private int rotate = 0;

    private bool active = false;

    void OnEnable()
    {
        //EventManager.Instance.OnRotateLeft.AddListener(RotateLeft);
        //EventManager.Instance.OnRotateRight.AddListener(RotateRight);
        //EventManager.Instance.OnShoot.AddListener(Shoot);
        EventManager.StartListening("OnRotate", Rotate);
        EventManager.StartListening("RotateAxis", OnRotate);
    }

    void OnDisable()
    {
        //EventManager.Instance.OnRotateLeft.RemoveListener(RotateLeft);
        //EventManager.Instance.OnRotateRight.RemoveListener(RotateRight);
        //EventManager.Instance.OnShoot.RemoveListener(Shoot);
        EventManager.StopListening("OnRotate", Rotate);
        EventManager.StopListening("RotateAxis", OnRotate);
    }

    void Awake()
    {
        //EventManager.TriggerEvent("OnGameBoardPlaced", null);
        active = true;
    }

    void Update()
    {
        if (!active) { return; }
        transform.Rotate(Vector3.up, rotate * rotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, rotateAxis * rotationSpeed * Time.deltaTime);
    }

    void OnRotate(EventParam param)
    {
        if (param is EventParamFloat p)
            rotateAxis = p.Value;
    }


    void Rotate(EventParam param)
    {
        var intParam = param as EventParamInt;
        if (intParam == null) return;

        rotate = intParam.Value;

    }

    void Shoot(EventParam param)
    {
        Debug.Log("SHOOT");
    }

    void OnTriggerEnter()
    {
        if (!active) { return; }
        GameManager.Instance.PlayerDeath();
    }

    public void SetActive(bool active)
    { this.active = active; }
}

public class EventParamInt : EventParam
{
    public int value;

    public int Value { get => value; set => this.value = value; }
}