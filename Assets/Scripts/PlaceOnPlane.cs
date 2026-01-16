using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

[RequireComponent(typeof(ARRaycastManager))]
public class PlaceOnPlane : MonoBehaviour
{
    public bool activate = false;

    void OnEnable()
    {
        EventManager.StartListening(GameEvents.GAME_STATE_CHANGED, OnActive);
    }

    void OnDisable()
    {
        EventManager.StopListening(GameEvents.GAME_STATE_CHANGED, OnActive);
    }

    public GameObject placedPrefab;

    ARRaycastManager raycastManager;
    static List<ARRaycastHit> hits = new();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (!activate) { return; }

        if (!TryGetInputPosition(out Vector2 screenPos))
            return;

        if (raycastManager.Raycast(screenPos, hits, TrackableType.Planes))
        {
            Pose pose = hits[0].pose;
            Instantiate(placedPrefab, pose.position, pose.rotation);
            EventManager.TriggerEvent("OnGameBoardPlaced", null);
        }
    }

    bool TryGetInputPosition(out Vector2 pos)
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            pos = Input.mousePosition;
            return true;
        }
#else
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            pos = Input.GetTouch(0).position;
            return true;
        }
#endif
        pos = default;
        return false;
    }

    void OnActive(EventParam param)
    {
        //Debug.Log("PlaceOnPlace: GM current state : " + GameManager.Instance.CurrentState);

        if (GameManager.Instance.CurrentState == GameState.Start)
        {
            activate = false;
        }
        if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            activate = true;
        }
    }

}
