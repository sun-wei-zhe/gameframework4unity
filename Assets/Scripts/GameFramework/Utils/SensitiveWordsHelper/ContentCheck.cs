using System.Collections.Generic;
using System.Linq;
using System;

namespace ContentSafe.SensitiveWord
{
    /// <summary>
    /// 敏感词检测
    /// </summary>
    public class ContentCheck
    {
        /// <summary>
        /// 检测文本
        /// </summary>
        public string Text { private get; set; }

        /// <summary>
        /// 敏感词库 词树
        /// </summary>
        public WordsLibrary.ItemTree Library { private get; set; }

        /// <summary>
        /// 敏感词检测
        /// </summary>
        public ContentCheck() { }

        /// <summary>
        /// 敏感词检测
        /// </summary>
        /// <param name="library">敏感词库</param>
        public ContentCheck(WordsLibrary library)
        {
            if (library.Library == null)
                throw new Exception("敏感词库未初始化");

            Library = library.Library;
        }

        /// <summary>
        /// 敏感词检测
        /// </summary>
        /// <param name="library">敏感词库</param>
        /// <param name="text">检测文本</param>
        public ContentCheck(WordsLibrary library, string text) : this(library)
        {
            if (text == null)
                throw new Exception("检测文本不能为null");

            Text = text;
        }

        /// <summary>
        /// 检测敏感词
        /// </summary>
        /// <param name="text">检测文本</param>
        /// <returns></returns>
        private Dictionary<int, char> WordsCheck(string text)
        {
            if (Library == null)
                throw new Exception("未设置敏感词库 词树");

            var dic = new Dictionary<int, char>();
            WordsLibrary.ItemTree p = Library;
            int begin = 0, position = 0;
            while (begin < text.Length && position < text.Length)
            {
                char cha = text[position];

                p = p.GetChild(cha);
                if (p == null)
                {
                    // 进入下一个位置
                    position = ++begin;
                    // 重新指向根节点
                    p = Library;
                }
                else if (p.IsEnd || p.Child == null)
                {
                    // 发现敏感词，将begin-position字符串替换点
                    for (int k = begin; k <= position; ++k)
                    {
                        dic.Add(k, text[k]);
                    }
                    // 进入下一个位置
                    begin = ++position;
                    // 重新指向根节点
                    p = Library;
                }
                else
                {
                    // 检查下一个字符
                    position++;
                }
            }
            return dic;
        }

        /// <summary>
        /// 替换敏感词
        /// </summary>
        /// <param name="library">敏感词库</param>
        /// <param name="text">检测文本</param>
        /// <param name="newChar">替换字符</param>
        /// <returns></returns>
        public static string SensitiveWordsReplace(WordsLibrary library, string text, char newChar = '*')
        {
            Dictionary<int, char> dic = new ContentCheck(library).WordsCheck(text);
            if (dic != null && dic.Keys.Count > 0)
            {
                char[] chars = text.ToCharArray();
                foreach (var item in dic)
                    chars[item.Key] = newChar;

                text = new string(chars);
            }

            return text;
        }

        /// <summary>
        /// 替换敏感词
        /// </summary>
        /// <param name="text">检测文本</param>
        /// <param name="sensitiveWords">所涉及的所有敏感词</param>
        /// <param name="newChar">替换字符</param>
        /// <returns></returns>
        public string SensitiveWordsReplace(string text, out string sensitiveWords, char newChar = '*')
        {
            Dictionary<int, char> dic = WordsCheck(text);
            sensitiveWords = string.Empty;
            if (dic != null && dic.Keys.Count > 0)
            {
                char[] chars = text.ToCharArray();
                bool split = false;
                for (int i = 0; i < chars.Length; i++)
                {
                    if (dic.ContainsKey(i))
                    {
                        sensitiveWords += chars[i];
                        split = true;
                    }
                    else
                    {
                        if (split) sensitiveWords += ',';
                        split = false;
                    }
                }
                foreach (var item in dic)
                    chars[item.Key] = newChar;

                text = new string(chars);
            }

            return text;
        }

        /// <summary>
        /// 替换敏感词
        /// </summary>
        /// <param name="sensitiveWords">所涉及的所有敏感词</param>
        /// <param name="newChar">替换字符</param>
        /// <returns></returns>
        public string SensitiveWordsReplace(out string sensitiveWords, char newChar = '*')
        {
            if (Text == null)
                throw new Exception("未设置检测文本");

            return SensitiveWordsReplace(Text, out sensitiveWords, newChar);
        }

        /// <summary>
        /// 查找敏感词
        /// </summary>
        /// <param name="library">敏感词库</param>
        /// <param name="text">检测文本</param>
        /// <returns></returns>
        public static List<string> FindSensitiveWords(WordsLibrary library, string text)
        {
            var check = new ContentCheck(library, text);
            return check.FindSensitiveWords();
        }

        /// <summary>
        /// 查找敏感词
        /// </summary>
        /// <param name="text">检测文本</param>
        /// <returns></returns>
        public List<string> FindSensitiveWords(string text)
        {
            Dictionary<int, char> dic = WordsCheck(text);
            if (dic != null && dic.Keys.Count > 0)
            {
                int i = -1;
                string str = "";
                var list = new List<string>();
                foreach (var item in dic)
                {
                    if (i == -1 || i + 1 == item.Key)
                        str += item.Value;
                    else
                    {
                        list.Add(str);
                        str = "" + item.Value;
                    }

                    i = item.Key;
                }
                list.Add(str);

                return list.Distinct().ToList();
            }
            else
                return null;
        }

        /// <summary>
        /// 查找敏感词
        /// </summary>
        /// <returns></returns>
        public List<string> FindSensitiveWords()
        {
            if (Text == null)
                throw new Exception("未设置检测文本");

            return FindSensitiveWords(Text);
        }
    }
}