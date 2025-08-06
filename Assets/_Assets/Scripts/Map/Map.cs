using UnityEngine;
using System.Collections.Generic;

public class Map : MonoBehaviour
{
    public bool isWishingMap;
    public int exp;

    [Header("Objects")]
    public Transform playerSpawnPoint;
    public GameObject finishGate;
    
    [Header("Map Enemy")]
    public int totalEnemyCount;
    public List<BaseUnit> enemies;
    public GameObject appear;

    private Transform[] appearPoints;

    public void InitializeWorld()
    {
        if (appear != null && appear.transform.childCount > 0)
        {
            int childCount = appear.transform.childCount;
            appearPoints = new Transform[childCount];
            for (int i = 0; i < childCount; i++)
            {
                appearPoints[i] = appear.transform.GetChild(i);
            }
        }

        var spawner = GetComponentsInChildren<Spawner>();
        for (int i = 0; i < spawner.Length; i++)
        {
            spawner[i].Initialize();
            spawner[i].Spawn();
            totalEnemyCount += spawner[i].GetTotalEnemy();
        }
        EventDispatcher.Instance.RegisterListener(EventID.EnemyDied, OnEnemyDied);
    }

    public Transform GetAppearPoint()
    {
        if (appearPoints.Length <= 0) return null;
        return appearPoints[Random.Range(0, appearPoints.Length)];
    }

    private void OnEnemyDied(Component sender, object param)
    {
        totalEnemyCount--;
        if (totalEnemyCount <= 0)
        {
            EventDispatcher.Instance.PostEvent(EventID.StageFinish);
        }
    }
}