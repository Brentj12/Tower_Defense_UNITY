using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    private Transform target;
    private int damage;
    private float splashRadius;
    public float slowAmount = 0f;   // 0 to 1 (50% = 0.5)
    public float slowDuration = 0f; // in seconds

    public void Initialize(Transform target, int damage, float splash = 0f, float slowAmt = 0f, float slowDur = 0f)
    {
        this.target = target;
        this.damage = damage;
        this.splashRadius = splash;
        this.slowAmount = slowAmt;
        this.slowDuration = slowDur;

        Debug.Log($"Projectile initialized: Damage={damage}, Splash={splash}, Slow={slowAmt}, Duration={slowDur}");
    }

    void OnDrawGizmosSelected()
    {
        if (splashRadius > 0f)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, splashRadius);
        }
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        float distanceThisFrame = speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        transform.Translate(direction * distanceThisFrame, Space.World);
        transform.LookAt(target);
    }

    void HitTarget()
    {
        Collider[] hits;

        if (splashRadius > 0f)
        {
            hits = Physics.OverlapSphere(transform.position, splashRadius);
            Debug.Log($"Projectile exploded! Splash radius: {splashRadius}, Hits found: {hits.Length}");
        }
        else
        {
            Collider col = target.GetComponent<Collider>();
            if (col != null)
                hits = new Collider[] { col };
            else
            {
                hits = new Collider[0];
                Debug.LogWarning("Projectile target has no collider!");
            }
        }

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth == null)
            {
                enemyHealth = hit.gameObject.AddComponent<EnemyHealth>(); 
                Debug.Log("Added EnemyHealth dynamically to enemy!");
            }

            enemyHealth.TakeDamage(damage);
            Debug.Log($"{hit.name} took {damage} damage.");

            if (slowAmount > 0f && slowDuration > 0f)
            {
                EnemyMovement enemyMovement = hit.GetComponent<EnemyMovement>();
                if (enemyMovement == null)
                {
                    enemyMovement = hit.gameObject.AddComponent<EnemyMovement>();
                    Debug.Log("Added EnemyMovement dynamically to enemy!");
                }

                enemyMovement.ApplySlow(slowAmount, slowDuration);
                Debug.Log($"{hit.name} slowed by {slowAmount * 100}% for {slowDuration}s");
            }
        }

        Destroy(gameObject);
    }
}
