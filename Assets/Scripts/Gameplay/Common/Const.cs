public static class Const
{
    public const int Hundred = 100;               // 百
    public const int Thousand = 1000;             // 千
    public const int TenThousand = 10000;         // 万
    public const int HundredThousand = 100000;    // 十万
    public const int Million = 1000000;           // 百万
    public const int TenMillion = 10000000;       // 千万
    public const int HundredMillion = 100000000;  // 亿
    public const int Billion = 1000000000;        // 十亿

    public const int SecondsInMinute = 60;

    public const string TimeOfRegainStamina = "TimeOfRegainStamina";
    public const string MaxStaminaLimit = "StaminaLimit";
    public const string TimeOfAdReborn = "TimeOfAdReborn";

    public const float PuzzlePieceSnapThreshold = 60;
    public const float PuzzlePieceSnapDuration = 0.3f;

    public const string BuildInfoFileName = "BundleBuildInfo.json";            // 构建信息文件名
    public const string BundleResourcesPath = "Assets/BundleResources/";       // 动态加载资源根目录
    public const string AssetBundleOutputPath = "Assets/BundleResourcesOutput/"; // AssetBundle资源根目录
    public const string BundleCDNBaseUrl = "http://110.42.221.19";
    public const string BundleCDNUploadUrl = BundleCDNBaseUrl + ":8080/upload";
    public const string BundleCDNDownloadUrl = BundleCDNBaseUrl + ":80/";
    public const string BundleCDNAuth = "admin:Boogie123.";

    //关卡相机缩放设置
    public const float MAX_ZOOM_FACTOR = 1.5f; // 最大放大倍率
    public const float MIN_ZOOM_FACTOR = 0.7f; // 最小缩小倍率

    public const string LoginServerDomain = "http://118.25.105.180:8022";  //develop分支http://118.25.105.180:8022 ,测试服 https://test.boogie.games:8443
    public const string UserAgreementUrl = "https://www.boogie.games/assets/agreement/index.html";//"http://118.25.105.180:8062/index.html";
}

public static class AssetConst
{
    public const string AssetLoadModePrefsKey = "GameTools.AssetLoadMode";
    public const string EditorModeValue = "Editor";
    public const string ResourcesModeValue = "Resources";
    public const string LocalBundleModeValue = "LocalBundle";
    public const string RemoteBundleModeValue = "RemoteBundle";
}