// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 资源导入构建管线
// @Date: 2022-11-29
// ==================================================

using UnityEngine;
using UnityEditor;
using GameFramework.Utils;

namespace GameFramework
{
    /// <summary>
    /// 资源导入构建管线
    /// </summary>
    public sealed class PostProcessorSetting : AssetPostprocessor
    {

        #region Audio Post Processor

        //音效导入时处理
        public void OnPreprocessAudio()
        {
            AudioImporter audioImporter = assetImporter as AudioImporter;

            if (audioImporter == null)
            {
                return;
            }

            var settings = audioImporter.defaultSampleSettings;

            string lowerAssetPath = assetPath.ToLower();
            if (lowerAssetPath.EndsWith(".wav") || lowerAssetPath.EndsWith(".mp3"))
            {
                //audioImporter.preloadAudioData = true;
                audioImporter.forceToMono = false;
                audioImporter.loadInBackground = false;

                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                settings.quality = 0.58f;
                settings.sampleRateOverride = 22050;
                //音效的处理
                if (assetPath.Contains("/Sound/") || assetPath.Contains("/sound/"))
                {
                    // Debug.Log("本次导入的为音效文件");
                    //如果UI事件音效（文件小，播放时间短）
                    settings.loadType = AudioClipLoadType.DecompressOnLoad;
                }
                //音乐的处理
                else if (assetPath.Contains("/Music/") || assetPath.Contains("/music/"))
                {
                    // Debug.Log("本次导入的为音乐文件");
                    //如果是背景音效（文件大，播放时间长）
                    settings.loadType = AudioClipLoadType.Streaming;
                }

                audioImporter.defaultSampleSettings = settings;
            }
            else
            {
                Log.Error("导入的音频文件：" + assetPath + " 不符合我们现在的音频格式，请确保音频格式为wav文件");
            }
        }

        #endregion
    }
}
