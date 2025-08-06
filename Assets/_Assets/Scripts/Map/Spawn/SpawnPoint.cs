using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject enemySpawn;

    // Default enemy prefab as a fallback
    [SerializeField] private string defaultEnemyPath = "Prefabs/Enemies/BasicEnemy";

    public GameObject CreateObject()
    {
        if (enemySpawn == null)
        {
            Debug.LogWarning($"Enemy spawn prefab is missing on {gameObject.name}! Attempting to load default...");

            // Try to load a default enemy prefab
            enemySpawn = Resources.Load<GameObject>(defaultEnemyPath);

            if (enemySpawn == null)
            {
                Debug.LogError($"Could not spawn enemy! No prefab assigned and default path invalid: {defaultEnemyPath}");
                return null;
            }
        }

        try
        {
            // Instantiate the enemy prefab
            GameObject newEnemy = Instantiate(enemySpawn, transform.position, Quaternion.identity);

            // Ensure the enemy has required components
            EnsureEnemyComponents(newEnemy);

            return newEnemy;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error instantiating enemy from {gameObject.name}: {e.Message}\n{e.StackTrace}");
            return null;
        }
    }

    private void EnsureEnemyComponents(GameObject enemy)
    {
        if (enemy == null) return;

        // Ensure the enemy has a HealthSystem
        HealthSystem health = enemy.GetComponent<HealthSystem>();
        if (health == null)
        {
            health = enemy.AddComponent<HealthSystem>();
            health.maxHp = 100f; // Default health
            health.currentHp = 100f;

            // Initialize events if they're null
            if (health.OnDeath == null)
            {
                health.OnDeath = new UnityEngine.Events.UnityEvent();
            }
            if (health.OnHealthChanged == null)
            {
                health.OnHealthChanged = new UnityEngine.Events.UnityEvent<float>();
            }
            if (health.OnDamaged == null)
            {
                health.OnDamaged = new UnityEngine.Events.UnityEvent<float>();
            }
            if (health.OnHealed == null)
            {
                health.OnHealed = new UnityEngine.Events.UnityEvent<float>();
            }

            Debug.Log($"Added HealthSystem to spawned enemy {enemy.name}");
        }

        // Ensure the enemy has a Rigidbody2D
        if (enemy.GetComponent<Rigidbody2D>() == null)
        {
            enemy.AddComponent<Rigidbody2D>();
            Debug.Log($"Added Rigidbody2D to spawned enemy {enemy.name}");
        }
    }

    private void OnValidate()
    {
        // This will help identify missing references in the editor
        if (enemySpawn == null)
        {
            Debug.LogWarning($"No enemy prefab assigned to SpawnPoint on {gameObject.name}. Please assign in Inspector.");
        }
    }
}