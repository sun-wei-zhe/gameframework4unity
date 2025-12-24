// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 音频audio source
// @Date: 2022-11-29
// ==================================================

using UnityEngine;

namespace GameFramework.Audio
{
    /// <summary>
    /// 音频audio source
    /// </summary>
    public sealed class AudioModuleSource : MonoBehaviour
    {
        #region SerializeField

        [SerializeField] private AudioSource _bgMusicSource;
        
        [SerializeField] private AudioSource _bgMusicSource2;

        [SerializeField] private AudioSource _soundSource;

        #endregion

        #region Public Attributes

        public AudioSource BgMusicSource => _bgMusicSource;
        
        public AudioSource BgMusicSource2 => _bgMusicSource2;

        public AudioSource SoundSource => _soundSource;

        #endregion
    }
}
