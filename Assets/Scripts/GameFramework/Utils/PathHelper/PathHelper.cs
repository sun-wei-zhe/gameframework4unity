// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 快速访问工程相关的路径信息
// @Date: 2024-4-10
// ==================================================

using System.IO;
using UnityEngine;

namespace GameFramework.Utils
{
    /// <summary>
    /// 快速访问工程相关的路径信息
    /// </summary>
    public class PathHelper
    {
        public static string ConfigProjRootPath
        {
            get
            {
                if (Paths.ConfigProjectRootPath != "")
                    return Paths.ConfigProjectRootPath;
                return Path.Combine(Application.dataPath, "../../puzzle_config");
            }
        }

        public static string ProtoProjRootPath
        {
            get
            {
                if (!string.IsNullOrEmpty(Paths.ProtoProjectRootPath))
                    return Paths.ProtoProjectRootPath;
                return Path.Combine(Application.dataPath, "../../puzzle_proto");
            }
        }
    }
}