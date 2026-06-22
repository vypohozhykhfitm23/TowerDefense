using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 2f;
    public int maxHealth = 100;
    public int reward = 10;

    private int currentHealth;
    private Transform[] waypoints;
    private int waypointIndex = 0;

    public void Initialize(Transform[] path)
    {
        waypoints = path;
        currentHealth = maxHealth;
        transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (waypoints == null || waypointIndex >= waypoints.Length) return;

        Transform target = waypoints[waypointIndex];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            waypointIndex++;

            if (waypointIndex >= waypoints.Length)
            {
                ReachEnd();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        GameManager.Instance.AddMoney(reward);
        WaveManager.Instance.OnEnemyDied();
        Destroy(gameObject);
    }

    void ReachEnd()
    {
        GameManager.Instance.TakeDamage(1);
        WaveManager.Instance.OnEnemyDied();
        Destroy(gameObject);
    }
}