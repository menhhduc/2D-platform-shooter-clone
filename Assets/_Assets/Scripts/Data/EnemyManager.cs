using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class EnemyManager : MonoBehaviour
{
    private static EnemyManager _instance;
    public static EnemyManager Instance { get { return _instance; } }

    // List of all active enemies
    private List<Transform> enemies = new List<Transform>();

    private void Awake()
    {
        // Singleton pattern implementation
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void RegisterEnemy(Transform enemy)
    {
        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }

    public void UnregisterEnemy(Transform enemy)
    {
        if (enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
        }
    }

    public Transform GetNearestEnemy(Vector2 position, float maxRange)
    {
        // Return null if no enemies exist
        if (enemies.Count == 0)
            return null;

        Transform nearestEnemy = null;
        float closestDistance = maxRange;

        // Find the closest enemy within range
        foreach (Transform enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(position, enemy.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    public List<Transform> GetEnemiesInRange(Vector2 position, float range)
    {
        List<Transform> result = new List<Transform>();

        foreach (Transform enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(position, enemy.position);
            if (distance <= range)
            {
                result.Add(enemy);
            }
        }

        return result;
    }
}
