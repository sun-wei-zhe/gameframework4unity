// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI动画控制对象 每个UI面板的构成下都会有一个UIAnimator对象挂载该脚本，统一实现UI面板动画
// @Date: 2022-11-23
// ==================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace GameFramework.UI
{
    /// <summary>
    /// UI动画控制对象。
    /// </summary>
    public class UIAnimator : MonoBehaviour
    {
        #region Private Attributes

        /// <summary>
        /// 当前节点全部的timeline动画 这里目前没用DictPool
        /// </summary>
        private Dictionary<string, PlayableDirector> _directors;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            _directors = new Dictionary<string, PlayableDirector>(8);
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                PlayableDirector director = transform.GetChild(i).GetComponent<PlayableDirector>();
                if (director != null)
                {
                    _directors.Add(director.name, director);
                }
            }
        }

        private void OnDestroy()
        {
            _directors.Clear();
            _directors = null;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// timeline检测是否存在
        /// </summary>
        /// <param name="animName"> timeline name</param>
        public bool Has(string animName)
        {
            return _directors.ContainsKey(animName);
        }

        public double GetLength(string animName)
        {
            if (_directors.TryGetValue(animName, out PlayableDirector director))
            {
                return director.playableAsset.duration;
            }

            return 0;
        }

        public void Sample(string animName, double time)
        {
            if (_directors.TryGetValue(animName, out PlayableDirector director))
            {
                director.time = time;
                director.Evaluate();
            }
        }

        public void SampleStart(string animName)
        {
            Sample(animName, 0);
        }

        public void SampleEnd(string animName)
        {
            Sample(animName, GetLength(animName));
        }

        public bool IsPlaying(string animName)
        {
            if (_directors.TryGetValue(animName, out PlayableDirector director))
            {
                return director.state == PlayState.Playing;
            }

            return false;
        }

        public double Play(string animName)
        {
            if (_directors.TryGetValue(animName, out PlayableDirector director))
            {
                director.time = 0;
                director.Evaluate();
                director.Play();
                return director.duration;
            }

            return 0;
        }

        public void Stop(string animName)
        {
            if (_directors.TryGetValue(animName, out PlayableDirector director))
            {
                director.Stop();
            }
        }

        #endregion
    }
}