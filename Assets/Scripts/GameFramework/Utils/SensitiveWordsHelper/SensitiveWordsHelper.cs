using ContentSafe.SensitiveWord;
using System.Collections.Generic;
using UnityEngine;

public class SensitiveWordsHelper
{
    private static WordsLibrary _wordsLibrary = null;
    private static ContentCheck _sensitiveWordsCheck = null;

    public static string SensitiveWordsAssetRoot = "SensitiveWords/";
    
    public static void Init()
    {
        // 将敏感词库根目录下所有的txt文件里的内容添加到一个list中
        var assets = Resources.LoadAll<TextAsset>(SensitiveWordsAssetRoot);
        if (assets.IsNullOrEmpty())
        {
            Debug.LogError($"未找到敏感词库，请确保路径正确且包含txt文件，路径：Resources/{SensitiveWordsAssetRoot}");
            return;
        }
        var allWords = new List<string>();
        foreach (var asset in assets)
        {
            var words = asset.text.Split(new char[] { ',', '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (words.IsNullOrEmpty())
            {
                Debug.LogWarning($"敏感词库文件内容为空，文件名：{asset.name}");
                continue;
            }
            allWords.AddRange(words);
        }
        _wordsLibrary = new WordsLibrary(allWords);
        _sensitiveWordsCheck = new ContentCheck(_wordsLibrary);
    }

    /// <summary>
    /// 替换输入文本中的敏感词
    /// </summary>
    /// <param name="source">输入文本</param>
    /// <param name="sensitiveWords">所涉及的所有敏感词</param>
    /// <param name="replaceChar">将涉及的敏感词替换为</param>
    /// <returns></returns>
    public static string ReplaceSensitiveWords(string source, out string sensitiveWords, char replaceChar = '*')
    {
        if (_sensitiveWordsCheck == null)
        {
            Debug.LogError("敏感词检查模块未初始化，请先调用SensitiveWordsHelper.Init()");
            sensitiveWords = string.Empty;
            return source;
        }
        
        if (string.IsNullOrEmpty(source))
        {
            sensitiveWords = string.Empty;
            return source;
        }

        return _sensitiveWordsCheck.SensitiveWordsReplace(source, out sensitiveWords, replaceChar);
    }

    public static bool ContainsSensitiveWords(string source)
    {
        if (_sensitiveWordsCheck == null)
        {
            Debug.LogError("敏感词检查模块未初始化，请先调用SensitiveWordsHelper.Init()");
            return false;
        }
        if (string.IsNullOrEmpty(source))
        {
            return false;
        }
        var result = _sensitiveWordsCheck.FindSensitiveWords(source);
        return !result.IsNullOrEmpty();
    }
}