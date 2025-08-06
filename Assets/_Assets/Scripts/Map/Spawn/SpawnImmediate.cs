using JetBrains.Annotations;
using UnityEngine;

public class SpawnImmediate : Spawner
{
    [HideInInspector] public SpawnPoint[] spawnPoints;

    private void Start()
    {
        Initialize();
        Spawn();
    }

    public override void Initialize()
    {
        spawnPoints = GetComponentsInChildren<SpawnPoint>();
        totalEnemy = spawnPoints.Length;
    }

    public override void Spawn()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            spawnPoints[i].CreateObject();
        }
    }
}
