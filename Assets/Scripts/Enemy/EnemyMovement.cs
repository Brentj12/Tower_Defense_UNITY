using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyMovement : MonoBehaviour
{
    private List<Vector3> pathPoints;
    private int currentTargetIndex = 0;
    private float speed = 2f;
    private bool isMoving = false;
    private float originalSpeed;
    private Coroutine slowRoutine;
    private EnemyClass enemyStats;
    private Coroutine attackRoutine;
    private bool reachedCastle = false; // Track if enemy reached the castle

    public void Initialize(List<Vector3> path, float moveSpeed, EnemyClass enemyData)
    {
        pathPoints = path;
        speed = moveSpeed;
        enemyStats = enemyData;
        EnemyHealth health = gameObject.AddComponent<EnemyHealth>();
        health.Initialize(enemyData);
        if (pathPoints == null || pathPoints.Count == 0)
        {
            Debug.LogWarning("No path points assigned to enemy.");
            return;
        }
        transform.position = pathPoints[0];
        currentTargetIndex = 1;
        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving || pathPoints == null || currentTargetIndex >= pathPoints.Count)
            return;
        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        Vector3 target = pathPoints[currentTargetIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime * 0.01f);
        // Rotate to face direction of movement
        Vector3 direction = (target - transform.position).normalized;
        if (direction != Vector3.zero)
            transform.forward = direction;
        // Check if reached target
        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            currentTargetIndex++;
            // Reached the end (castle)
            if (currentTargetIndex >= pathPoints.Count)
            {
                isMoving = false;
                OnReachCastle();
            }
        }
    }

    private void OnReachCastle()
    {
        reachedCastle = true;
        AttackCastle();
    }

    private void AttackCastle()
    {
        if (GameManager.CastleHealth <= 0)
        {
            return;
        }
        int damage = enemyStats != null ? enemyStats.attack : 1;
        GameManager.TakeDamage(damage);
        GameObject.Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (isMoving && !reachedCastle)
        {
            GameManager.PlayerMoney += enemyStats != null ? enemyStats.reward : 0;
        }
    }

    public void ApplySlow(float amount, float duration)
    {
        if (slowRoutine != null)
            StopCoroutine(slowRoutine);
        Debug.Log($"Applying slow: {amount * 100}% for {duration}s to {gameObject.name}");
        slowRoutine = StartCoroutine(SlowCoroutine(amount, duration));
    }
    
    private IEnumerator SlowCoroutine(float amount, float duration)
    {
        originalSpeed = speed;
        speed *= (1 - amount);      // reduce speed
        Debug.Log($"Enemy {gameObject.name} slowed. New speed: {speed}");
        yield return new WaitForSeconds(duration);
        speed = originalSpeed;      // restore original speed
        Debug.Log($"Enemy {gameObject.name} slow ended. Speed restored to: {speed}");
    }
}