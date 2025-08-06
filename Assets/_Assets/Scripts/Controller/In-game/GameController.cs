using UnityEngine;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    public Map map;
    public BaseUnit player;
    public LayerMask terrainLayerMask;
    [HideInInspector] public bool isStageFinished;

    [Header("Test")] public bool enebleTest;

    public int mapID;
    public int mapLevel;
    private RaycastHit2D[] tempHit = new RaycastHit2D[1];
    private List<BaseUnit> tempListEnemies = new List<BaseUnit>();

    private int[] mapGoldBonusArr = new int[]
    {
        50, 65, 80, 95, 0, 110, 125, 140, 155, 170, 185, 200, 215, 230, 0, 245, 260, 275, 290, 305, 320, 335, 350, 365,
        0, 380, 395, 410, 425, 440, 455, 470, 485, 500, 0, 515, 530, 545, 560, 575, 590, 605, 620, 635, 0, 650, 665,
        680, 695, 710, 725, 740, 755, 770, 0, 785, 800, 815, 830, 845, 860,
        875, 890, 905, 0, 920, 935, 950, 965, 980, 995, 1010, 1025, 1040, 0, 1055, 1070, 1085, 1100, 1115, 1130, 1145,
        1160, 1175, 0, 1190, 1205, 1220, 1235, 1250
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            DestroyImmediate(gameObject);
        }

        if (enebleTest)
        {
            GameDataManager.map.mapID = mapID;
            GameDataManager.map.mapLevel = mapLevel;
        }

        CreateMap(GameDataManager.map.mapID, GameDataManager.map.mapLevel);
        CreatePlayer(GameDataManager.hero.heroID, GameDataManager.hero.heroLevel);
        CreatePlayerWeapon(GameDataManager.gun.gunID, GameDataManager.gun.gunLevel);
        player.CalculateStats(true);

        foreach (KeyValuePair<int, int> skill in GameDataManager.heroSkill)
        {
            SkillName skillName = (SkillName)skill.Key;
            int skillStack = skill.Value;
            player.SetSkill(skillName, skillStack);
        }
        
        player.ApplySkill();
        Resources.UnloadUnusedAssets();
        BaseUnit.globalFreeze = true;
    }

    private void Start()
    {
        EventDispatcher.Instance.PostEvent(EventID.CountStartGame);
        EventDispatcher.Instance.RegisterListener(EventID.StageFinish, OnStageFinish);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            GameDataManager.Save();
        }
    }

    public void CreateMap(int id, int level)
    {
        var mapPrefab = Resources.Load<Map>(string.Format(StaticValue.formatPathMap, id, id, level));
        map = Instantiate(mapPrefab);
        map.InitializeWorld();
    }

    public void CreatePlayer(int id, int level)
    {
        var heroPrefab = Resources.Load<BaseUnit>(string.Format(StaticValue.formatPathHero, id));
        player = Instantiate(heroPrefab, map.playerSpawnPoint.position, Quaternion.identity, null);
        player.id = id;
        player.level = level;
        player.gameObject.SetActive(true);
        CameraFollow.Instance.SetTarget(player.transform);
    }

    public void CreatePlayerWeapon(int id, int level)
    {
        var gunPrefab = Resources.Load<BaseGun>(string.Format(StaticValue.formatPathGun, id));
        player.gun = Instantiate(gunPrefab, player.gunSlot);
        player.gun.id = id;
        player.gun.level = level;
        player.gun.owner = player;
        player.gun.gameObject.SetActive(true);
    }

    public BaseUnit GetNearestEnemy(Vector2 fromPosition, bool ignoreTerrain = true)
    {
        BaseUnit nearest = null;
        float nearestDistance = 100000f;
        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] == null || map.enemies[i].isDead || !map.enemies[i].isVisible) continue;
            if (ignoreTerrain)
            {
                bool hasHit = Physics2D.Linecast(fromPosition, map.enemies[i].centerPoint.position, terrainLayerMask);
                if (hasHit)
                {
                    continue;
                }
            }
            float distance = Vector2.Distance(fromPosition, map.enemies[i].centerPoint.position);
            if (distance <= player.stats.attackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = map.enemies[i];
            }
        }
        return nearest;
    }

    public List<BaseUnit> GetEnemiesInRange(Vector2 fromPosition, float range, bool ignoreTerrain = true)
    {
        tempListEnemies.Clear();
        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] == null || map.enemies[i].isDead || !map.enemies[i].isVisible) continue;
            if (ignoreTerrain)
            {
                bool hasHit = Physics2D.Linecast(fromPosition, map.enemies[i].centerPoint.position, terrainLayerMask);
                if (hasHit)
                {
                    continue;
                }
            }
            float distance = Vector2.Distance(fromPosition, map.enemies[i].centerPoint.position);
            if (distance <= range)
            {
                tempListEnemies.Add(map.enemies[i]);
            }
        }
        return tempListEnemies;
    }

    public BaseUnit GetEnemyByInstanceId(int instanceID)
    {
        BaseUnit enemy = null;
        for (int i = 0; i < map.enemies.Count; i++)
        {
            if (map.enemies[i] != null && map.enemies[i].instanceID == instanceID)
            {
                enemy = map.enemies[i];
                break;
            }
        }

        return enemy;
    }

    public void CleanEnemyList()
    {
        for (int i = map.enemies.Count - 1; i >= 0; i--)
        {
            if (map.enemies[i] == null)
            {
                map.enemies.RemoveAt(i);
            }
        }
    }

    public void OpenGateToNextMap()
    {
        map.finishGate.SetActive(true);
    }
    
    private void OnStageFinish(Component sender, object param)
    {
        isStageFinished = true;

        //GOLD
        int gold = mapGoldBonusArr[GameDataManager.map.mapID + 1 * GameDataManager.map.mapLevel];
        GameDataManager.resources.gold += gold;

        if (player.skillGroup.ExtraGold != null)
        {
            GameDataManager.resources.gold += Mathf.RoundToInt(gold * 0.2f);
        }

        // HERO EXP
        GameDataManager.hero.heroExp += map.exp;

        if (player.skillGroup.ExperienceUp != null)
        {
            GameDataManager.hero.heroExp += (map.exp * 0.2f);
        }

        // HERO LEVEL
        int newHeroLevel = Mathf.FloorToInt(GameDataManager.hero.heroExp / 100f);

        if (newHeroLevel > GameDataManager.hero.heroLevel)
        {
            //Level up
            player.RecoverHP(player.stats.maxHp * player.stats.hpRecoverLevelUp);
            GameDataManager.hero.heroLevel = newHeroLevel;
            UIController.Instance.ShowPanelSkill();
        }
        else
        {
            OpenGateToNextMap();
        }

        // HERO HP
        if (player.skillGroup.StageFinishRecoveryUp != null)
        {
            player.skillGroup.StageFinishRecoveryUp.Trigger();
        }
        else
        {
            float lossHp = player.stats.maxHp - player.stats.hp;
            player.RecoverHP(lossHp * 0.05f + 5f);
        }

        GameDataManager.hero.currentHp = player.stats.hp;

        // MAP
        GameDataManager.map.mapLevel++;

        if (GameDataManager.map.mapLevel > StaticValue.mapLevelMax)
        {
            GameDataManager.map.mapLevel = 0;
            GameDataManager.map.mapID++;

            if (GameDataManager.map.mapID > StaticValue.mapIdMax)
                GameDataManager.map.mapID = StaticValue.mapIdMax;
        }

        GameDataManager.Save();
    }
}