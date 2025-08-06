using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class GameDataManager
{
    public static SettingProfile setting = new SettingProfile();
    public static HeroProfile hero = new HeroProfile();
    public static MapProfile map = new MapProfile();
    public static GunProfile gun = new GunProfile();
    public static ResProfile resources = new ResProfile();
    public static Dictionary<int, int> heroSkill = new Dictionary<int, int>();
    public static int[] talent = {0, 0, 0, 0, 0, 0, 0, 0};

    public static List<float[]> talentValue = new List<float[]>()
    {
        new float[] {20f, 40f, 60f, 80f, 100f, 120f, 140f, 160f, 180f, 200f, 220f, 240f, 260f, 280f, 300f, 320f, 340f, 360f, 380f, 400f}, //HP
        new float[] {0.5f, 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 7.5f, 8f, 8.5f, 9f, 9.5f, 10f}, //Attack
        new float[] {2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 7.5f, 8f, 8.5f, 9f, 9.5f, 10f, 10.5f, 11f, 11.5f}, //Recover
        new float[] {1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 7.5f, 8f, 8.5f, 9f, 9.5f, 10f, 10.5f}, //Block
        new float[] {0.5f, 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 7.5f, 8f, 8.5f, 9f, 9.5f, 10f}, //AttackSpeed
        new float[] {1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 11f, 12f, 13f, 14f, 15f, 16f, 17f, 18f, 19f, 20f}, //HpRecoverLvUp
        new float[] {1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 11f, 12f, 13f, 14f, 15f, 16f, 17f, 18f, 19f, 20f}, //MoveSpeed
        new float[] {1.5f, 3f, 4.5f, 6f, 7.5f, 9f, 10.5f, 12f, 13.5f, 15f, 16.5f, 18f, 19.5f, 21f, 22.5f, 24f, 25.5f, 27f, 28.5f, 30f}, //JumpRange
    };

    public static void Load()
    {
        // SETTING
        try
        {
            setting = JsonConvert.DeserializeObject<SettingProfile>(PlayerPrefs.GetString("_setting_profile", "concac"));
            DebugCustom.Log("Loaded: Setting");
        }
        catch
        {
            // ignored
        }

        // HERO PROFILE
        try
        {
            hero = JsonConvert.DeserializeObject<HeroProfile>(PlayerPrefs.GetString("_hero_profile", "concac"));
            DebugCustom.Log("Loaded: Hero");
        }
        catch
        {
            // ignored
        }

        // MAP PROFILE
        try
        {
            map = JsonConvert.DeserializeObject<MapProfile>(PlayerPrefs.GetString("_map_profile", "concac"));
            DebugCustom.Log("Loaded: Map");
        }
        catch
        {
            // ignored
        }

        // GUN PROFILE
        try
        {
            gun = JsonConvert.DeserializeObject<GunProfile>(PlayerPrefs.GetString("_gun_profile", "concac"));
            DebugCustom.Log("Loaded: Gun");
        }
        catch
        {
            // ignored
        }

        // SKILL
        try
        {
            heroSkill = JsonConvert.DeserializeObject<Dictionary<int, int>>(PlayerPrefs.GetString("_hero_skill", "concac"));
            DebugCustom.Log("Loaded: Skill");
        }
        catch
        {
            // ignored
        }

        // RESOURCES PROFILE
        try
        {
            resources = JsonConvert.DeserializeObject<ResProfile>(PlayerPrefs.GetString("_res_profile", "concac"));
            DebugCustom.Log("Loaded: Resources");
        }
        catch
        {
            // ignored
        }

        // TALENT PROFILE
        try
        {
            talent = JsonConvert.DeserializeObject<int[]>(PlayerPrefs.GetString("_talent_profile", "concac"));
            DebugCustom.Log("Loaded: Talent");
        }
        catch
        {
            // ignored
        }
    }

    public static void Save()
    {
        // HERO PROFILE
        PlayerPrefs.SetString("_setting_profile", JsonConvert.SerializeObject(setting));
        DebugCustom.Log("Saved: Setting");

        // HERO PROFILE
        PlayerPrefs.SetString("_hero_profile", JsonConvert.SerializeObject(hero));
        DebugCustom.Log("Saved: Hero");

        // MAP PROFILE
        PlayerPrefs.SetString("_map_profile", JsonConvert.SerializeObject(map));
        DebugCustom.Log("Saved: Map");

        // GUN PROFILE
        PlayerPrefs.SetString("_gun_profile", JsonConvert.SerializeObject(gun));
        DebugCustom.Log("Saved: Gun");

        // SKILL
        PlayerPrefs.SetString("_hero_skill", JsonConvert.SerializeObject(heroSkill));
        DebugCustom.Log("Saved: Skill");

        // RESOURCES PROFILE
        PlayerPrefs.SetString("_res_profile", JsonConvert.SerializeObject(resources));
        DebugCustom.Log("Saved: Resources");

        // TALENT PROFILE
        PlayerPrefs.SetString("_talent_profile", JsonConvert.SerializeObject(talent));
        DebugCustom.Log("Saved: Talent");

        PlayerPrefs.Save();
    }
}