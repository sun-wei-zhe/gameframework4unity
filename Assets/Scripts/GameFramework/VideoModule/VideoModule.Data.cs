// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 视频播放模块数据部分，使用Unity的VideoPlayer
// @Date: 2022-11-30
// ==================================================

namespace GameFramework.Video
{
    /// <summary>
    /// 这里定义了视频的基础数据，包括视频Id等信息，可以用在其他需要视频数据的模块
    /// </summary>
    public partial class VideoModule
    {

        #region Video Base Data

        /// <summary>
        /// 视频基础数据
        /// </summary>
        public class VideoBaseData
        {
            /// <summary>
            /// 视频Id
            /// </summary>
            public string VideoId { get; private set; }

            public bool IsVideoPlaying { get; private set; }
            public bool IsVideoDownloading { get; private set; }
            public bool IsVideoDownloaded { get; private set; }

            public VideoBaseData(string videoIdValue)
            {
                VideoId = videoIdValue;
                IsVideoPlaying = IsVideoDownloading = IsVideoDownloaded = false;
            }

            public void SetVideoPlayingState(bool isPlayingValue)
            {
                IsVideoPlaying = isPlayingValue;
            }

            public void SetVideoDownloadingState(bool isDownloadingValue)
            {
                IsVideoDownloading = isDownloadingValue;
            }

            public void SetVideoDownloadedState(bool isDownloadedValue)
            {
                //TODO 如果下载完成有需要执行的回调，可以继续扩展
                IsVideoDownloaded = isDownloadedValue;
            }
        }

        #endregion
    }
}