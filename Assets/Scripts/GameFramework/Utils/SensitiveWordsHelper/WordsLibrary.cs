using System.Collections.Generic;
using System.Linq;

namespace ContentSafe.SensitiveWord
{
    /// <summary>
    /// 敏感词库
    /// </summary>
    public class WordsLibrary
    {
        /// <summary>
        /// 词库树结构类
        /// </summary>
        public class ItemTree
        {
            public char Item { get; set; }
            public bool IsEnd { get; set; }
            public List<ItemTree> Child { get; set; }

            public ItemTree GetChild(char c)
            {
                if (Child == null) return null;
                return Child.Find(e => e.Item == c);
            }
        }

        /// <summary>
        /// 词库树
        /// </summary>
        public ItemTree Library { get; private set; }

        /// <summary>
        /// 敏感词库
        /// </summary>
        /// <param name="words">敏感词组</param>
        public WordsLibrary(IEnumerable<string> words)
        {
            Init(words);
        }

        public WordsLibrary(ItemTree itemTree)
        {
            Library = itemTree;
        }

        /// <summary>
        /// 词库初始化
        /// </summary>
        private void Init(IEnumerable<string> words)
        {
            words ??= new[] { "" };

            Library = new ItemTree() { Item = 'R', IsEnd = false, Child = CreateTree(words) };
        }

        /// <summary>
        /// 创建词库树
        /// </summary>
        /// <param name="words">敏感词组</param>
        /// <returns></returns>
        private List<ItemTree> CreateTree(IEnumerable<string> words)
        {
            List<ItemTree> tree = null;

            if (words != null && words.Count() > 0)
            {
                tree = new List<ItemTree>();

                foreach (var item in words)
                    if (!string.IsNullOrEmpty(item))
                    {
                        char cha = item[0];

                        ItemTree node = FindChar(tree, cha); // tree.Find(e => e.Item == cha);
                        if (node != null)
                            AddChildTree(node, item);
                        else
                            tree.Add(CreateSingleTree(item));
                    }
            }

            return tree;
        }

        /// <summary>
        /// 创建单个完整树
        /// </summary>
        /// <param name="word">单个敏感词</param>
        /// <returns></returns>
        private ItemTree CreateSingleTree(string word)
        {
            // 根节点，此节点 值为空
            var root = new ItemTree();
            // 移动 游标
            ItemTree p = root;

            for (int i = 0; i < word.Length; i++)
            {
                var child = new ItemTree() { Item = word[i], IsEnd = false, Child = null };
                p.Child = new List<ItemTree>() { child };
                p = child;
            }
            p.IsEnd = true;

            return root.Child.First();
        }

        /// <summary>
        /// 附加分支子树
        /// </summary>
        /// <param name="childTree">子树</param>
        /// <param name="word">单个敏感词</param>
        private void AddChildTree(ItemTree childTree, string word)
        {
            // 移动 游标
            ItemTree p = childTree;

            for (int i = 1; i < word.Length; i++)
            {
                char cha = word[i];
                List<ItemTree> child = p.Child;

                if (child == null)
                {
                    var node = new ItemTree() { Item = cha, IsEnd = false, Child = null };
                    p.Child = new List<ItemTree>() { node };
                    p = node;
                }
                else
                {
                    ItemTree node = FindChar(child, cha); //  child.Find(e => e.Item == cha);
                    if (node == null)
                    {
                        node = new ItemTree() { Item = cha, IsEnd = false, Child = null };
                        child.Add(node);
                        p = node;
                    }
                    else
                        p = node;
                }
            }
            p.IsEnd = true;
        }

        private ItemTree FindChar(List<ItemTree> list, char cha)
        {
            for (int i = 0; i < list.Count; ++i)
            {
                if (list[i].Item == cha) return list[i];
            }
            return null;
        }
    }
}