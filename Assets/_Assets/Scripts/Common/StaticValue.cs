using UnityEngine;

public static class StaticValue
{
    public const int mapIdMax = 1;
    public const int mapLevelMax = 25;
    
    public const string keyboardHorizontal = "Horizontal";
    public const string keyboardVertical = "Vertical";
    public const float verticalValueChange = 0.5f;
    public const float horizontalValueChange = 0.4f;
    
    public const string playerTag = "Player";
    public const string enemyTag = "Enemy";
    public const string onewayTag = "OneWay";
    public const string finishTag = "Finish";
    public const string wishingStone = "WishingStone";
    
    public static int heroLayer = LayerMask.NameToLayer("Hero");
    public static int onewayLayer = LayerMask.NameToLayer("OneWay");

    public const string formatPathHero = "Prefab/Hero/Hero{0}";
    public const string formatPathMap = "Prefab/Maps/map{0}/Map_{0}_lvl{1}";
    public const string formatPathGun = "Prefab/Guns/Gun{0}";

    public const string sceneLoading = "Loading";
    public const string sceneGamePlay = "Game";
    public const string sceneMenu = "MainMenu";
}
