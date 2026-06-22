using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;

    private Transform target;
    private int damage;

    public void Initialize(Transform enemyTarget, int dmg)
    {
        target = enemyTarget;
        damage = dmg;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 0.15f)
        {
            target.GetComponent<Enemy>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}