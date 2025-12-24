using Cg;
using GameFramework.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace GameFramework.Config
{
    public class DefaultConfigJsonVO<T>
	{
		public T[] data;
	}

	public abstract class Category : ISupportInitialize
	{
		public abstract Type ConfigType { get; }

		public string ConfigText { get; set; }

		public virtual void BeginInit() { }

        public virtual void EndInit() { }
    }

	/// <summary>
	/// 管理该Config所有的配置项
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public abstract class Category<T> : Category where T : class, IConfig
	{
		private readonly Dictionary<int, T> _dict = new Dictionary<int, T>();

		public override void BeginInit()
		{
			var typeName = typeof(T).Name;
			Log.Debug("开始解析配置表, typeName:" + typeName);
			
			string configStr = ConfigText;

			try
			{
				var deserializedData = JsonHelper.FromJson<DefaultConfigJsonVO<T>>(configStr);
				T[] items = deserializedData.data;
				_dict.Clear();
				foreach (var item in items)
				{
					_dict.Add(item.ID, item);
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
				throw new Exception($"parser json fail: {configStr}", e);
			}
		}

		public override Type ConfigType => typeof(T);

		public override void EndInit() { }

		public T Get(int id)
		{
			if (!this._dict.TryGetValue(id, out T t))
			{
				//throw new Exception($"not found config: {typeof(T)} id: {id}");
				return null;
			}
			return t;
		}

		public Dictionary<int, T> GetAll()
		{
			return this._dict;
		}

		public List<T> GetList()
		{
			return this._dict.Values.OrderBy(v => v.ID).ToList();
		}
	}

    public class KVCategory<T> : Category where T : class, IKVConfig
    {
		public override Type ConfigType => typeof(T);

        private readonly Dictionary<string, object> _dict = new Dictionary<string, object>();

        public override void BeginInit()
        {
            var typeName = typeof(T).Name;
            Log.Debug("开始解析配置表, typeName:" + typeName);

            string configStr = ConfigText;

            try
            {
                var deserializedData = JsonHelper.FromJson<DefaultConfigJsonVO<T>>(configStr);
                T[] items = deserializedData.data;
                _dict.Clear();
                foreach (var item in items)
                {
					var valType = item.DataType;
					object val = null;
					if (valType == "int")
					{
						if (int.TryParse(item.Value, out int v))
						{
                            val = v;
						}
						else
						{
							Log.Error($"parser int fail: {item.Value}");
							val = default(int);
						}
					}
					else if (valType == "string")
					{
						val = item.Value;
					}
					else if (valType == "matrix")
					{
						if (!item.Value.IsNullOrEmpty())
						{
                            var kvStrArray = item.Value.Split(';');
                            var kvsList = new List<KV>();
                            foreach (var kvStr in kvStrArray)
                            {
                                var kv = kvStr.Split('=');
                                if (kv.Length != 2) continue;
                                if (int.TryParse(kv[0], out int k) && int.TryParse(kv[1], out int v))
                                {
                                    kvsList.Add(new KV { K = k, V = v });
                                }
                            }
                            val = kvsList.ToArray();
                        }
					}
					else if (valType == "resource")
					{
						if (!item.Value.IsNullOrEmpty())
						{
                            var resStrArray = item.Value.Split(';');
                            var resList = new List<Resource>();
                            foreach (var resStr in resStrArray)
                            {
                                var res = resStr.Split('=');
                                if (res.Length != 2) continue;
                                if (int.TryParse(res[0], out int k) && int.TryParse(res[1], out int v))
                                {
                                    resList.Add(new Resource { ConfigID = k, Num = v });
                                }
                            }
                            val = resList.ToArray();
                        }
                    }
					else if (valType == "array")
					{
						if (!item.Value.IsNullOrEmpty())
						{
                            var intStrArray = item.Value.Split(';');
                            var intList = new List<int>();
                            foreach (var intStr in intStrArray)
                            {
                                if (int.TryParse(intStr, out int v))
                                {
                                    intList.Add(v);
                                }
                            }
                            val = intList.ToArray();
                        }
                    }
                    _dict.Add(item.Name, val);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw new Exception($"parser json fail: {configStr}", e);
            }
        }

		public V Get<V>(string key)
		{
			if (!_dict.ContainsKey(key))
			{
                Log.Error($"not found config: {typeof(T)} key: {key}");
				return default(V);
			}
			return (V)_dict[key];
		}
    }
}
