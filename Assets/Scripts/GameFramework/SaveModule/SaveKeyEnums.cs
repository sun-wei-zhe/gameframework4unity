namespace GameFramework.Save
{
    public enum SaveKey
    {
        // User Settings
        LatestLoginUserName,
        SoundVolume,
        MusicVolume,
        EnableSound,
        EnableBgMusic,
        LanguageCode,

        // InGame
        SelectedChapterID,
        SelectedStageID,
        ChallengeMap,
        PuzzleNormalArchive,
        PuzzleLimitTimeArchive,
        PendingTimeLimitStage,

        //login
        LocalLoginToken, //本地token
        LoginType, //登录方式
        LoginUserID, //登录用户ID
        HasLoggedIn, // 是否已经登录过
        HasAgreePrivacy, //是否同意隐私协议
    }
}