using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint; // où spawn le bullet

    void OnEnable()
    {
        EventManager.StartListening("OnShoot", Shoot);
    }

    void OnDisable()
    {
        EventManager.StopListening("OnShoot", Shoot);
    }

    void Shoot(EventParam param)
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
