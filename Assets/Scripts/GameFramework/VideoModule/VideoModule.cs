// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 视频播放模块，使用Unity的VideoPlayer
// @Date: 2022-11-30
// ==================================================

using System;
using Cysharp.Threading.Tasks;
using GameFramework.GameCore;
using GameFramework.Utils;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GameFramework.Video
{

    /// <summary>
    /// 视频播放模块，目前只包含播放，不再支持下载逻辑，可自行UniTask起UnityWebRequest DownloadHandlerFile;
    /// </summary>
    public partial class VideoModule : GameModule
    {
        #region Public Methods

        /// <summary>
        /// 初始化
        /// </summary>
        public void Init()
        {
            // Do sth
        }

        /// <summary>
        /// 设置默认的videoPlayer数据
        /// 注意这里不负责设置播放完成的loopPointReached 调用功能内部自行管理
        /// videoPlayer可以rawImg直接add videoPlayer Component
        /// </summary>
        /// <param name="playerValue">videoPlayer对象</param>
        /// <param name="urlValue">播放地址</param>
        /// <param name="rt">RawImg的texture e.g rawImage.texture as RenderTexture</param>
        public VideoPlayer SetDefaultVideoPlayer(VideoPlayer playerValue, string urlValue, RenderTexture rt)
        {
            if (playerValue == null)
            {
                return null;
            }

            playerValue.playOnAwake = false;
            playerValue.frame = 0;
            playerValue.isLooping = false;
            playerValue.playbackSpeed = 1.0f;
            playerValue.url = urlValue;
            playerValue.renderMode = VideoRenderMode.RenderTexture;
            playerValue.targetTexture = rt;

            return playerValue;
        }

        /// <summary>
        /// 设置默认的videoPlayer数据
        /// </summary>
        /// <param name="playerValue">videoPlayer对象</param>
        /// <param name="Id">VideoTable中的ID</param>
        /// <param name="rt">RawImg的texture e.g rawImage.texture as RenderTexture</param>
        /// <param name="rawImage">用于应用缩放的RawImage</param>
        public VideoPlayer SetDefaultVideoPlayer(VideoPlayer playerValue, RenderTexture rt, int Id, RawImage rawImage = null)
        {
            if (playerValue == null)
            {
                return null;
            }

            var config = Game.Config.Get<VideoConfig>(Id);
            if (config == null)
            {
                Log.Error($"Can not find video config with id: {Id}");
                return null;
            }

            if (rawImage != null)
            {
                if (config.Scale > 0)
                {
                    float scale = config.Scale / 1000f;
                    rawImage.transform.localScale = new Vector3(scale, scale, 1f);
                }
                else
                {
                    rawImage.transform.localScale = Vector3.one;
                }

                if (rawImage.TryGetComponent<RectTransform>(out var rectTransform))
                {
                    rectTransform.anchoredPosition = new Vector2(config.PositionX, config.PositionY);
                }
            }

            string resourcePath = $"Video/{config.VideoPath}/{config.VideoName}";
            var clip = Game.Asset.Load<VideoClip>(resourcePath);

            if (clip == null)
            {
                Log.Error($"Can not load video clip from path: {resourcePath}");
                return null;
            }

            playerValue.playOnAwake = false;
            playerValue.frame = 0;
            playerValue.isLooping = config.Loop == 1;
            playerValue.playbackSpeed = 1.0f;
            playerValue.source = VideoSource.VideoClip;
            playerValue.clip = clip;
            playerValue.renderMode = VideoRenderMode.RenderTexture;
            playerValue.targetTexture = rt;

            return playerValue;
        }

        /// <summary>
        /// 尝试去播放某一个VideoPlayer
        /// </summary>
        /// <param name="videoPlayerValue">要播放的videoPlayer</param>
        /// <param name="onPrepareFinished">准备完成的事件</param>
        public async UniTask TryPlay(VideoPlayer videoPlayerValue, Action onPrepareFinished)
        {
            videoPlayerValue.Prepare();
            await UniTask.WaitUntil(() => videoPlayerValue.isPrepared);
            onPrepareFinished?.Invoke();
            videoPlayerValue.Play();
        }

        #endregion
    }
}