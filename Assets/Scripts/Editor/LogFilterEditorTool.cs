// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 日志过滤器工具
// @Date: 2025-1-26
// ==================================================

using GameFramework.Utils;
using UnityEditor;

namespace GameEditor
{
    /// <summary>
    /// 日志过滤器工具
    /// </summary>
    public class LogFilterEditorTool : EditorWindow
    {
        [MenuItem("GameTools/Log/关闭UI日志", true)]
        static bool ValidateCloseUILog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            Menu.SetChecked("GameTools/Log/关闭UI日志", logFilter.HasFlag(LogTag.UI));
            return true;
        }
        [MenuItem("GameTools/Log/关闭UI日志", false, 40)]
        static void CloseUILog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            if (logFilter.HasFlag(LogTag.UI))
            {
                logFilter &= ~LogTag.UI;
            }
            else
            {
                logFilter |= LogTag.UI;
            }
            EditorPrefs.SetInt("LogFilter", (int)logFilter);
            Log.RefreshFilter();
        }

        [MenuItem("GameTools/Log/关闭战斗日志", true)]
        static bool ValidateCloseBattleLog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            Menu.SetChecked("GameTools/Log/关闭战斗日志", logFilter.HasFlag(LogTag.Skill));
            return true;
        }
        [MenuItem("GameTools/Log/关闭战斗日志", false, 50)]
        static void CloseBattleLog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            if (logFilter.HasFlag(LogTag.Skill))
            {
                logFilter &= ~LogTag.Skill;
            }
            else
            {
                logFilter |= LogTag.Skill;
            }
            EditorPrefs.SetInt("LogFilter", (int)logFilter);
            Log.RefreshFilter();
        }

        [MenuItem("GameTools/Log/关闭网络日志", true)]
        static bool ValidateCloseNetworkLog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            Menu.SetChecked("GameTools/Log/关闭网络日志", logFilter.HasFlag(LogTag.Net));
            return true;
        }
        [MenuItem("GameTools/Log/关闭网络日志", false, 60)]
        static void CloseNetworkLog()
        {
            var logFilter = (LogTag)EditorPrefs.GetInt("LogFilter", 0);
            if (logFilter.HasFlag(LogTag.Net))
            {
                logFilter &= ~LogTag.Net;
            }
            else
            {
                logFilter |= LogTag.Net;
            }
            EditorPrefs.SetInt("LogFilter", (int)logFilter);
            Log.RefreshFilter();
        }
    }
}