/**  Json序列化和反序列化工具
 *  
 *  目前支持的类型有：
 *  int
 *  uint
 *  float
 *  long
 *  ulong
 *  string
 *  bool
 *  
 *  以上所有类型的[]、[,]、List<>、Dictionary<,>都支持
 **/

using System;

namespace GameFramework.Utils
{
    public static class JsonHelper
    {
        public static string ToJson(object message)
        {
            return LitJson.JsonMapper.ToJson(message);
        }
        
        public static object FromJson(Type type, string json)
        {
            return LitJson.JsonMapper.ToObject(json, type);
        }
        
        public static T FromJson<T>(string json)
        {
            return LitJson.JsonMapper.ToObject<T>(json);
        }
    }
}