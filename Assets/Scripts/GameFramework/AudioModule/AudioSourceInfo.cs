// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: Cline
// @Maintainer: SunWeiZhe
// @Description: 音频源信息辅助组件
// @Date: 2025-08-06
// ==================================================

using UnityEngine;

namespace GameFramework.Audio
{
    /// <summary>
    /// 用于存储附加到AudioSource上的额外信息，如此AudioSource的音频类型
    /// </summary>
    public class AudioSourceInfo : MonoBehaviour
    {
        public AudioModule.AudioChannel Channel;
    }
}
