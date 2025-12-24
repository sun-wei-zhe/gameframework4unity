// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 时间消耗分析工具
// @Date: 2024-9-18
// ==================================================

using System.Collections.Generic;
using System.Text;
using System;
using UnityEngine;

namespace GameFramework.Utils
{
    public class TimeCostHelper
    {
        private static readonly List<TimeCostHelper> _allCosts = new();
        private DateTime _startTime;
        private DateTime _endTime;
        private TimeSpan _elapsedTime;
        private bool _isStop = false;
        private string _action;

        public TimeCostHelper(string action)
        {
            _action = action;
            Start();
        }

        public TimeSpan GetTimeSpan()
        {
            if (!_isStop)
                Stop();

            return _endTime - _startTime;
        }

        public void PrintLog()
        {
            _allCosts.Add(this);
            
            if (!_isStop)
                Stop();
            
            Log.Debug($"[■TimeCostHelper■] {_action}: [{this}s]", LogColor.Pink);
        }

        public override string ToString()
        {
            _elapsedTime = _endTime - _startTime;
            float second = Mathf.RoundToInt((float)_elapsedTime.TotalSeconds * Const.Thousand) / (float)Const.Thousand;
            return second.ToString();
        }

        public static (string str, float seconds) PrintTotalTimeCost()
        {
            StringBuilder builder = new StringBuilder();
            long total = 0;
            for (int i = 0; i < _allCosts.Count; i++)
            {
                total += _allCosts[i]._elapsedTime.Ticks;
            }

            float seconds = total / (float)Const.TenMillion;
            seconds = Mathf.RoundToInt(seconds * Const.Hundred) / (float)Const.Hundred;
            builder.AppendLine($"Total: {seconds}s");

            _allCosts.Sort((a, b) => { return -a._elapsedTime.CompareTo(b._elapsedTime); });
            for (int i = 0; i < _allCosts.Count; i++)
            {
                var d = _allCosts[i];
                var stime = Mathf.RoundToInt((float)d._elapsedTime.TotalSeconds * Const.Hundred) / Const.Hundred;
                builder.AppendLine($"{d._action} - {stime}s / {Mathf.RoundToInt(10000f * d._elapsedTime.Ticks / total) / (float)Const.Hundred}%");
            }

            return (builder.ToString(), seconds);
        }

        public static void ResetTotalTime()
        {
            _allCosts.Clear();
        }

        private void Start()
        {
            _startTime = DateTime.UtcNow;
        }

        private void Stop()
        {
            if (_isStop)
                return;

            _endTime = DateTime.UtcNow;
            _isStop = true;
        }
    }
}