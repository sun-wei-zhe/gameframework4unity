using Cysharp.Threading.Tasks;
using GameFramework.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.UI
{
    public partial class UIModule
    {
        private readonly Dictionary<UIElement, UIWidgetEnum> _widgets = new Dictionary<UIElement, UIWidgetEnum>(8);

        public void OpenWidget(UIWidgetEnum widgetEnum, UIData data = null, UILayer layer = UILayer.Popup)
        {
            if (TryGet(widgetEnum, out var openTarget))
            {
                if (openTarget.Data != null)
                {
                    ReleaseUIData(openTarget.Data);
                }
                openTarget.Data = data;
                var targetLayer = GetOrCreateLayer(layer);
                if (openTarget.transform.parent != targetLayer)
                {
                    openTarget.transform.SetParent(targetLayer ?? _root, false);
                }
            }
            else
            {
                openTarget = CreateSync<UIElement>(widgetEnum, data, layer);
            }
            openTarget.Show().Forget();
        }

        public void CloseWidget(UIWidgetEnum widgetEnum)
        {
            if (TryGet(widgetEnum, out var closeTarget))
            {
                closeTarget.Close().Forget();
            }
        }

        public bool TryGet(UIWidgetEnum widgetEnum, out UIElement t)
        {
            t = default;
            foreach (var kv in _widgets)
            {
                if (kv.Value == widgetEnum)
                {
                    t = kv.Key;
                    return true;
                }
            }
            return false;
        }

        private T CreateSync<T>(UIWidgetEnum widgetEnum, UIData data = null, UILayer layer = default)
            where T : UIElement
        {
            var uiName = widgetEnum.ToString();
            var path = UI_ROOT_PATH + uiName;
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab == null)
            {
                Log.Error($"CreateSync<T> prefab is null, path:{path}", LogTag.UI);
                return null;
            }
            var layerRoot = GetOrCreateLayer(layer);
            GameObject instance = UnityEngine.Object.Instantiate(prefab, layerRoot ?? _root, false);
            instance.name = uiName;
            if (!instance.TryGetComponent<T>(out T element))
            {
                Log.Error($"CreateSync<T> cant find component({typeof(T).Name}), uiName:{uiName}", LogTag.UI);
                return null;
            }

            element.Data = data;
            element.Prepare().Forget();
            element.Init();
            _widgets.Add(element, widgetEnum);
            return element;
        }
    }
}