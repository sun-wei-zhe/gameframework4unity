// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 创建模板代码工具类
// @Date: 2022-12-02
// ==================================================

using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using GameFramework.Utils;

namespace GameFramework
{
    public sealed class CreateScriptFromTemplate : EditorWindow
    {
        #region Const Keys

        /// <summary>
        /// 模板统一存放路径
        /// </summary>
        private const string TEMPLATE_PATH = "Scripts/GameFramework/Utils/Editor/AutoGenerateTemplate/ScriptTemplates/";

        #endregion

        #region Private Attributes

        private string _projectBrowserPath;
        private int _selected;
        private string[] _menuItems;
        private Dictionary<string, TemplateEntry> _templateDict;

        #endregion

        #region Menu Item

        [MenuItem("Tools/生成代码/模板生成", false, 99)]
        public static void OpenFromTools()
        {
            CreateScriptEditor();
        }

        [MenuItem("Assets/Create/C# Script From Template", false, 50)]
        public static void CreateScriptEditor()
        {
            var window = GetWindow<CreateScriptFromTemplate>();
            window.wantsMouseMove = true;
            window.titleContent = new GUIContent("C# Script");
            window.minSize = new Vector2(1200f, 150f);
            window.Show();
            window.Focus();
            window.OnCreate();
        }

        #endregion

        #region Private Methods

        private void OnCreate()
        {
            _projectBrowserPath = GetProjectBrowserPath();

            LoadTemplateFiles();
        }

        private void OnGUI()
        {
            if (_templateDict == null || _menuItems == null)
            {
                LoadTemplateFiles();
            }

            var entry = _templateDict[_menuItems[_selected]];

            EditorGUILayout.BeginVertical();

            _selected = EditorGUILayout.Popup("Template", _selected, _menuItems, GUILayout.Width(350));

            var keys = new List<string>(entry.replacementDict.Keys);

            foreach (var key in keys)
            {
                if (key == "Year" ||
                    key == "Month" ||
                    key == "Day")
                {
                    continue;
                }

                entry.replacementDict[key] = EditorGUILayout.TextField(key, entry.replacementDict[key], GUILayout.Width(1200));
            }

            GUILayout.Label("Creating file " + _projectBrowserPath + "/" + entry.replacementDict["ClassName"] + entry.specialKeyDict["EXTENSION"]);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Cancel"))
            {
                Close();
            }

            EditorGUI.BeginDisabledGroup(string.IsNullOrEmpty(entry.replacementDict["ClassName"]));

            if (GUILayout.Button("Create"))
            {
                CreateScriptFile(entry);
                Close();

                _templateDict = null;
                _menuItems = null;
            }

            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        private string GetProjectBrowserPath()
        {
            foreach (var obj in Selection.GetFiltered<Object>(SelectionMode.Assets))
            {
                var dirPath = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(dirPath))
                {
                    continue;
                }

                if (System.IO.Directory.Exists(dirPath))
                {
                    return dirPath;
                }
            }

            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (string.IsNullOrEmpty(path))
            {
                path = "Assets/Scripts";
            }
            else if (!string.IsNullOrEmpty(Path.GetExtension(path)))
            {
                path = path.Replace(Path.GetFileName(AssetDatabase.GetAssetPath(Selection.activeObject)), "");
            }

            return path;
        }

        private void LoadTemplateFiles()
        {
            var paths = new List<string>();
            paths.AddRange(Directory.GetFiles(Path.Combine(Application.dataPath, TEMPLATE_PATH), "*.txt"));

            _templateDict = new Dictionary<string, TemplateEntry>();

            foreach (var template in paths)
            {
                var entry = ParseTemplate(template);

                if (entry == null)
                {
                    continue;
                }

                _templateDict.Add(entry.menuName, entry);
            }

            _menuItems = _templateDict.Keys.ToArray();
            _menuItems = _menuItems.OrderBy(menuName => _templateDict[menuName].priority).ToArray();
        }

        private TemplateEntry ParseTemplate(string path)
        {
            var template = File.ReadAllText(path);

            if (string.IsNullOrEmpty(template))
            {
                return null;
            }

            var entry = new TemplateEntry();

            string pattern = @"&&(\w+) *= *(.?[\w/# ]+)&&\n?";

            var regex = new Regex(pattern, RegexOptions.Multiline);
            var match = regex.Match(template);

            entry.specialKeyDict = new Dictionary<string, string>();

            while (match.Success)
            {
                string key = match.Groups[1].Value.ToUpper();
                string value = match.Groups[2].Value;

                if (!entry.specialKeyDict.ContainsKey(key))
                {
                    entry.specialKeyDict.Add(key, value);
                }

                template = template.Replace(match.Groups[0].Value, "");
                match = match.NextMatch();
            }

            if (!entry.specialKeyDict.ContainsKey("EXTENSION"))
            {
                entry.specialKeyDict.Add("EXTENSION", ".cs");
            }

            pattern = @"##(\w+)##";

            regex = new Regex(pattern, RegexOptions.Multiline);
            match = regex.Match(template);

            entry.replacementDict = new Dictionary<string, string>();
            entry.replacementDict.Add("ClassName", "");

            while (match.Success)
            {
                string key = match.Groups[1].Value;

                if (!entry.replacementDict.ContainsKey(key))
                {
                    entry.replacementDict.Add(key, "");

                    switch (key)
                    {
                        case "Year":
                        {
                            entry.replacementDict[key] = System.DateTime.Now.Year.ToString();
                        }
                            break;
                        case "Month":
                        {
                            entry.replacementDict[key] = System.DateTime.Now.Month.ToString();
                        }
                            break;
                        case "Day":
                        {
                            entry.replacementDict[key] = System.DateTime.Now.Day.ToString();
                        }
                            break;
                        default:
                            break;
                    }
                }

                match = match.NextMatch();
            }

            if (!entry.specialKeyDict.TryGetValue("MENUNAME", out entry.menuName))
            {
                entry.menuName = Path.GetFileNameWithoutExtension(path);
            }

            entry.priority = 0;

            string priorityString;

            if (entry.specialKeyDict.TryGetValue("PRIORITY", out priorityString))
            {
                int priority;

                if (int.TryParse(priorityString, out priority))
                {
                    entry.priority = priority;
                }
            }

#if UNITY_EDITOR_WIN
            entry.wholeTemplate = template.Remove(0, 4);
#else
            entry.wholeTemplate = template;
#endif
            return entry;
        }

        private void CreateScriptFile(TemplateEntry entry)
        {
            string className = Path.GetFileNameWithoutExtension(entry.replacementDict["ClassName"]);
            string template = entry.wholeTemplate;
            string extension = entry.specialKeyDict["EXTENSION"];

            foreach (var pairs in entry.replacementDict)
            {
                template = template.Replace("##" + pairs.Key + "##", pairs.Value);
            }

            string finalPath = Path.Combine(_projectBrowserPath, className + extension.ToLower());

            if (File.Exists(finalPath))
            {
                Log.Error("File already exists: " + finalPath);
            }
            else
            {
                File.WriteAllText(finalPath, template, System.Text.Encoding.UTF8);

                AssetDatabase.Refresh();
            }
        }

        #endregion

        #region Template Entry

        private sealed class TemplateEntry
        {
            public string menuName;
            public int priority;
            public string wholeTemplate;
            public Dictionary<string, string> replacementDict;
            public Dictionary<string, string> specialKeyDict;
        }

        #endregion
    }
}