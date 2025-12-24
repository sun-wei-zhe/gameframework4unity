// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 跳转至Battle的Loading
// @Date: 2024-05-13
// ==================================================

using System;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Utils;
using Gameplay.Modules.Puzzle;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameFramework.Loading
{
    public class LoadingToBattleScene : LoadingBase
    {
        [SerializeField] Image _imgPuzzlePreview;

        public override GameScene TargetScene => GameScene.Puzzle;

        protected override void OnShowStart()
        {
            var sceneData = Game.Scene.GetSceneData<PuzzleSceneData>();
            var stageId = sceneData.PuzzleData.stageID;
            var stageCfg = Game.Config.Get<StageConfig>(stageId);
            var artworkCfg = Game.Config.Get<ArtworksConfig>(stageCfg.ArtWork);
            _imgPuzzlePreview.sprite = Game.Asset.Load<Sprite>(artworkCfg.Painting);
            
            // Vector2 originalSize = new Vector2(_imgPuzzlePreview.sprite.rect.width, _imgPuzzlePreview.sprite.rect.height);
            // Vector2 containerSize = new Vector2(500, 500);
            // float scaleRatio = Mathf.Min(
            //     containerSize.x / originalSize.x,
            //     containerSize.y / originalSize.y
            // );
            // _imgPuzzlePreview.rectTransform.sizeDelta = originalSize * scaleRatio;
        }

        protected override async UniTaskVoid DoLoading()
        {
            Log.Debug($"[LoadingToBattleScene] Start {Time.realtimeSinceStartup}", LogTag.Loading);
            
            Game.UI.CloseOthers();
            
            await SceneManager.LoadSceneAsync(LOADING_SCENE_PATH).ToUniTask();
            await UniTask.Delay(TimeSpan.FromSeconds(0.5));
            await LoadTargetSceneAsync();

            Game.UI.CloseLoadingView();

            Log.Debug($"[LoadingToBattleScene] Done {Time.realtimeSinceStartup}", LogTag.Net);
        }
    }
}