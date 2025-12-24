using Sirenix.OdinInspector.Editor;
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System;
using Sirenix.Utilities.Editor;
using System.Linq;
using IngameDebugConsole;
using System.Reflection;

public class GMCommand
{
    public string Name { get; }
    public string Description { get; }
    public string Category { get; }
    public int Order { get; }
    public Action<string> Execute { get; }

    public GMCommand(string name, string description, string category, int order, Action<string> execute)
    {
        Name = name;
        Description = description;
        Category = category;
        Order = order;
        Execute = execute;
    }
}

public class GMWindow : OdinEditorWindow
{
    private string _searchText = string.Empty;
    private string _commandArgs = string.Empty;
    private bool _caseSensitive = false;
    private bool _matchWholeWord = false;
    private readonly List<GMCommand> _commands = new();
    private readonly Dictionary<string, bool> _categoryFoldouts = new();

    // 分类排序优先级，数值越小越靠前
    private readonly Dictionary<string, int> _categoryOrder = new()
    {
        { "道具", 1 },
        { "关卡", 2 },
        { "玩家", 5 },
        { "UI", 4 },
        { "拼图测试", 3 },
        { "网络", 6 },
        { "调试", 7 },
        { "其他", 99 }
    };

    [MenuItem("GameTools/打开GM工具")]
    private static void OpenWindow()
    {
        GetWindow<GMWindow>("GM工具").Show();
    }

    [MenuItem("GameTools/Active Debug Console %#h")] // Ctrl/Cmd + Shift + H
    private static void ActiveDebugConsole()
    {
        var allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        var objConsole = allObjects.FirstOrDefault(go => go.name == "IngameDebugConsole");
        objConsole?.SetActive(!objConsole.activeSelf);
    }

    private GMWindow()
    {
        _commands.Clear();
        var methods = typeof(DebugCommand).GetMethods(BindingFlags.Public | BindingFlags.Static);
        foreach (var method in methods)
        {
            var consoleMethodAttr = method.GetCustomAttribute<ConsoleMethodAttribute>();
            var gmItemAttr = method.GetCustomAttribute<GMItemAttribute>();
            if (consoleMethodAttr != null && gmItemAttr != null)
            {
                var needArgs = method.GetParameters().Length > 0;
                _commands.Add(new GMCommand(
                    gmItemAttr.Name,
                    $"{consoleMethodAttr.Command}: {consoleMethodAttr.Description}",
                    gmItemAttr.Category,
                    gmItemAttr.Order,
                    (args) =>
                    {
                        if (needArgs)
                        {
                            if (string.IsNullOrEmpty(args))
                            {
                                Debug.LogError($"命令[{consoleMethodAttr.Command}]需要参数，但未提供参数");
                                return;
                            }
                            method.Invoke(null, new object[] { args });
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(args))
                            {
                                Debug.LogWarning($"命令[{consoleMethodAttr.Command}]不需要参数，但提供了参数，参数将被忽略");
                            }
                            method.Invoke(null, null);
                        }
                    }
                ));
            }
        }
    }

    /// <summary>
    /// 绘制单行GM命令，保证执行按钮固定在右侧
    /// </summary>
    /// <param name="command">GM命令数据</param>
    private void DrawCommandRow(GMCommand command)
    {
        const float buttonWidth = 60f;
        const float padding = 6f;
        const float textSpacing = 2f;

        var nameContent = new GUIContent(command.Name);
        var descContent = new GUIContent(command.Description);
        float textWidthForHeight = Mathf.Max(1f, EditorGUIUtility.currentViewWidth - buttonWidth - padding * 4f);
        float nameHeight = EditorStyles.boldLabel.CalcHeight(nameContent, textWidthForHeight);
        float descHeight = EditorStyles.miniLabel.CalcHeight(descContent, textWidthForHeight);
        float totalHeight = nameHeight + descHeight + padding * 2f + textSpacing;
        float minHeight = EditorGUIUtility.singleLineHeight + padding * 2f;
        totalHeight = Mathf.Max(totalHeight, minHeight);

        Rect rowRect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.helpBox, GUILayout.Height(totalHeight), GUILayout.ExpandWidth(true));
        GUI.Box(rowRect, GUIContent.none, EditorStyles.helpBox);

        float textWidth = Mathf.Max(1f, rowRect.width - padding * 2f);
        Rect textRect = new Rect(rowRect.x + padding, rowRect.y + padding, textWidth, nameHeight);
        GUI.Label(textRect, nameContent, EditorStyles.boldLabel);

        textRect.y += nameHeight + textSpacing;
        textRect.height = descHeight;
        GUI.Label(textRect, descContent, EditorStyles.miniLabel);

        float desiredButtonX = rowRect.xMax - buttonWidth - padding;
        Rect buttonRect = new Rect(Mathf.Max(desiredButtonX, rowRect.x + padding), rowRect.y + padding, buttonWidth, totalHeight - padding * 2f);

        if (GUI.Button(buttonRect, "执行"))
        {
            command.Execute(_commandArgs);
        }
    }

    protected override void OnBeginDrawEditors()
    {
        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        _searchText = SirenixEditorGUI.ToolbarSearchField(_searchText);
        GUILayout.Space(5);
        _caseSensitive = GUILayout.Toggle(_caseSensitive, "Aa", EditorStyles.miniButtonLeft, GUILayout.Width(30));
        GUILayout.Space(5);
        _matchWholeWord = GUILayout.Toggle(_matchWholeWord, "W", EditorStyles.miniButtonRight, GUILayout.Width(30));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
        _commandArgs = EditorGUILayout.TextField("命令参数（可选）", _commandArgs);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        DrawCommandList();

        SirenixEditorGUI.HorizontalLineSeparator();
    }

    private void DrawCommandList()
    {
        var filteredCommands = string.IsNullOrEmpty(_searchText)
            ? _commands
            : _commands.Where(cmd =>
                IsSearchMatch(cmd.Name, _searchText) ||
                IsSearchMatch(cmd.Description, _searchText));

        // 按分类分组
        var groupedCommands = filteredCommands
            .GroupBy(cmd => cmd.Category)
            .OrderBy(g =>
            {
                // 使用分类排序字典，如果分类不存在则使用 99 作为默认值
                return _categoryOrder.TryGetValue(g.Key, out var order) ? order : 99;
            });

        foreach (var group in groupedCommands)
        {
            string category = group.Key;

            // 确保每个分类都有折叠状态
            if (!_categoryFoldouts.ContainsKey(category))
            {
                _categoryFoldouts[category] = true; // 默认展开
            }

            // 绘制分类折叠组
            _categoryFoldouts[category] = SirenixEditorGUI.Foldout(
                _categoryFoldouts[category],
                $"{category} ({group.Count()})",
                EditorStyles.foldoutHeader
            );

            if (_categoryFoldouts[category])
            {
                EditorGUI.indentLevel++;

                // 组内按 Order 排序
                var sortedCommands = group.OrderBy(cmd => cmd.Order).ThenBy(cmd => cmd.Name);

                foreach (var command in sortedCommands)
                {
                    DrawCommandRow(command);
                }
                EditorGUI.indentLevel--;
                EditorGUILayout.Space(5);
            }
        }
    }

    /// <summary>
    /// 检查搜索内容是否匹配当前指令名或指令描述
    /// </summary>
    /// <param name="cmdOrDescText">指令名或指令描述</param>
    /// <param name="searchText">搜索内容</param>
    /// <returns></returns>
    private bool IsSearchMatch(string cmdOrDescText, string searchText)
    {
        if (string.IsNullOrEmpty(searchText))
            return true;

        if (_matchWholeWord)
        {
            // 全字匹配
            return _caseSensitive ?
                cmdOrDescText == searchText :
                cmdOrDescText.Equals(searchText, StringComparison.OrdinalIgnoreCase);
        }
        else
        {
            // 部分匹配
            return _caseSensitive ?
                cmdOrDescText.Contains(searchText) :
                cmdOrDescText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
