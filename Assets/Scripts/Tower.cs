using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Stats")]
    public float range = 3f;
    public int damage = 20;
    public float fireRate = 1f;
    public int cost = 50;

    [Header("Bullet")]
    public GameObject bulletPrefab;

    private float fireCooldown = 0f;
    private Transform target;

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        FindTarget();

        if (target != null)
        {
            fireCooldown -= Time.deltaTime;
            if (fireCooldown <= 0f)
            {
                Shoot();
                fireCooldown = 1f / fireRate;
            }
        }
    }

    void FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        float closestDist = Mathf.Infinity;
        target = null;

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    target = hit.transform;
                }
            }
        }
    }

    void Shoot()
    {
        if (target == null) return;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Initialize(target, damage);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}