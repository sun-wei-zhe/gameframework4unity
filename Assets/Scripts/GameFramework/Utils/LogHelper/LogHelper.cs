using System;
using UnityEditor;

namespace GameFramework.Utils
{
    // 颜色参考网站：https://www.sioe.cn/yingyong/yanse-rgb-16/
    public enum LogColor
    {
        None,
        Red,
        Green,
        Blue,
        Yellow,
        Orange,
        Pink,
    }

    [Flags]
    public enum LogTag
    {
        /// <summary>
        /// 不做过滤
        /// </summary>
        None,

        Asset,
        Net,
        UI,
        Loading,
        Data,
        Event,
        GameCore,
        Utils,
        Skill,
    }

    public static class Log
    {
        private static bool _enableLog = true;

        public static bool Enable
        {
            get => _enableLog;
            set
            {
                _enableLog = value;
                if (_enableLog)
                {
                    UnityEngine.Debug.unityLogger.logEnabled = true;
                }
                else
                {
                    UnityEngine.Debug.unityLogger.logEnabled = false;
                }
            }
        }

        public static LogTag FilterType { get; private set; } = LogTag.None;

        static Log()
        {
            #if UNITY_EDITOR
            FilterType = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            #endif
        }

        public static void RefreshFilter()
        {
            #if UNITY_EDITOR
            FilterType = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            #endif
        }

        public static void Debug(string log, LogTag tag)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;

            switch (tag)
            {
                case LogTag.Net:
                    Debug(log, LogColor.Green, tag);
                    break;

                case LogTag.Skill:
                    Debug(log, LogColor.Pink, tag);
                    break;

                case LogTag.Asset:
                    Debug(log, LogColor.Yellow, tag);
                    break;
                
                default:
                    Debug(log, LogColor.None, tag);
                    break;
            }
        }

        public static void Debug(string log, LogColor color = LogColor.None, LogTag tag = LogTag.None)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;

            log = WrapLogWithTag(log, tag);

            if (color == LogColor.None)
            {
                UnityEngine.Debug.Log(log);
                return;
            }

            string colorVal = "";
            switch (color)
            {
                case LogColor.Red:
                    colorVal = "red";
                    break;
                case LogColor.Green:
                    colorVal = "#32CD32";
                    break;
                case LogColor.Blue:
                    colorVal = "#1E90FF";
                    break;
                case LogColor.Yellow:
                    colorVal = "yellow";
                    break;
                case LogColor.Orange:
                    colorVal = "orange";
                    break;
                case LogColor.Pink:
                    colorVal = "#FF69B4";
                    break;
            }
            UnityEngine.Debug.Log($"<color={colorVal}>{log}</color>");
        }

        public static void Warning(string log, LogTag tag = LogTag.None)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;
            log = WrapLogWithTag(log, tag);
            UnityEngine.Debug.LogWarning(log);
        }

        public static void Error(string log, LogTag tag = LogTag.None)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;
            log = WrapLogWithTag(log, tag);
            UnityEngine.Debug.LogError(log);
        }

        public static void Error(Exception e, LogTag tag = LogTag.None)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;
            UnityEngine.Debug.LogException(e);
        }

        public static void Assert(bool condition, string message, LogTag tag = LogTag.None)
        {
            if (!_enableLog) return;
            if (CheckFilter(tag)) return;
            message = WrapLogWithTag(message, tag);
            UnityEngine.Debug.Assert(condition, message);
        }

        /// <summary>
        /// 检查该日志是否需要被过滤
        /// </summary>
        /// <param name="tag"></param>
        private static bool CheckFilter(LogTag tag)
        {
            if (tag == LogTag.None)
            {
                return false;
            }
            return FilterType.HasFlag(tag);
        }

        private static string WrapLogWithTag(string log, LogTag tag)
        {
            if (tag == LogTag.None)
            {
                return log;
            }
            if (log.StartsWith('['))
            {
                return $"[{tag}]{log}";
            }
            return $"[{tag}] {log}";
        }
    }
}