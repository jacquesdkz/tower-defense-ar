using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform target;


    void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;                 
        direction = direction.normalized;

        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    public void Die()
    {
        // Incrémenter le score via GameManager
        EventManager.TriggerEvent("EnemyDied", new EParamEnemy(this));
        Destroy(gameObject);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f; // évite de pencher si différence de hauteur

        transform.rotation = Quaternion.LookRotation(direction);
    }


}
