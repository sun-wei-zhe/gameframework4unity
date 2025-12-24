// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 事件枚举
// @Date: 2024-4-17
// ==================================================

namespace GameFramework.Event
{
    public enum EventEnum
    {
        // GameManger
        OnTimeScaleChanged,
        OnLaunchProgressChanged,

        // Net
        OnConnected,
        OnDisconnected,
        OnReconnect,
        OnReconnectFailed,
        OnTokenExpired,

        // Gesture
        OnTap,
        OnDoubleTap,
        OnSwipe,
        OnPan,
        OnScale,
        OnRotate,
        OnBeginDrag,
        OnDrag,
        OnDragEnd,
        OnBeginLongPress,
        OnLongPress,
        OnLongPressEnd,

        // Gameplay-Puzzle
        OnPuzzleViewDataChanged,
        OnGameTimeRefresh,
        OnPiecePlaced,
        OnPiecePlacedCorrectly,
        OnChallengeFinished,
        OnFailAdFinished,
        OnItemEffectApplied,
        OnPuzzleSupportUsageReset,
        OnPuzzleStart,

        // Role
        OnUserRename,
        OnUserLevelUp,

        // Stage
        OnStageChapterCellClick,
        OnStageNewCellClick,
        OnStageTimeLimitCellClick,
        OnStageFinished,
        OnRandomStageFinished,
        OnLimitStageBoxClaimed,

        // Award
        OnGetAward,
        OnCurrencyChange,

        //Task
        OnTaskClaim,
        OnTaskAwardReceived,
        OnBackpackItemClick,

        // Resource
        OnUseItemSuccess,
        OnUseItemFailed,
        
        // agreement
        OnPrivacyPolicyAgreed,

        // Movie
        OnMoviePlayFinished,

        // Shop
        OnShopInfoUpdate,
        OnShopItemBuy,
        OnShopItemCellClickBuy,
        OnShopItemDebugAdWatched, // for debug
        OnShopItemUpdated,
        
        // Localization
        OnLocaleChanged,
        
        //Advertisement
        OnAdOpened,
    }
}
