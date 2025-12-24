// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: UI框架管理器
// @Date: 2022-11-23
// ==================================================

using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using GameFramework.GameCore;
using UnityEngine;
using UnityEngine.EventSystems;
using GameFramework.Utils;
using GameFramework.Pool;
using System;

namespace GameFramework.UI
{
    public class UIData
    {
        public static T Create<T>() where T : UIData 
            => Game.UI.CreateUIData<T>();
    }

    /// <summary>
    /// UI框架管理器
    /// </summary>
    public partial class UIModule : GameModule
    {
        #region Public Attributes

        public Camera Camera { get; private set; }
        public Canvas RootCanvas { get; private set; }
        public Vector2 Size => _root.sizeDelta;
        public Rect SafeArea { get; private set; }
        public Vector2 ScreenSize { get; private set; }
        public IReadOnlyCollection<UIPanel> OpenedStack => _openedStack;
        public IReadOnlyCollection<UIPanel> SuspendedStack => _suspendedStack;

        #endregion

        #region Private Attributes

        private EventSystem _eventSystem;
        private RectTransform _root;
        private IUIOverlay _overlay;
        private int _blockCount;
        private BoxCollider2D _worldBlocker;
        private int _worldBlockCount;
        private readonly Dictionary<UIElement, UIEnum> _panels = new(32);
        private readonly Stack<UIPanel> _tempStack = new(8);
        private readonly Stack<UIPanel> _openedStack = new(8);
        private readonly Stack<UIPanel> _suspendedStack = new(8);
        private readonly Queue<UIElement> _closedElements = new(16);
        private readonly List<UIElement> _destroyPending = new(16);
        private float _lastCheckCleanTime;

        private const float AUTO_CLEAN_INTERVAL = 5; // seconds
        private const int DEFAULT_CAPACITY = 50;
        private const string UI_ROOT_PATH = "Prefabs/UI/";

        #endregion

        #region Public Methods

        public void Init(Camera camera, GameObject eventGo, RectTransform root, IUIOverlay overlay)
        {
            Camera = camera;
            Game.Camera.UICamera = camera;
            _eventSystem = eventGo.GetComponent<EventSystem>();
            _root = root;
            RootCanvas = _root.GetComponent<Canvas>();
            _overlay = overlay;
            _overlay.SetParent(_root);
            _overlay.SetActive(false);
            InitScreenSize();
            InitSafeArea();
        }

        public override void OnUpdate()
        {
            ProcessDestroyPending();
            CleanUnusedUI();
            UpdateOpenedUIElements();
        }

        private void UpdateOpenedUIElements()
        {
            foreach (var ui in _openedStack)
            {
                if (ui.IsIdle())
                {
                    ui.DoUpdate();
                }
            }
        }

        /// <summary>
        /// 为 World 相机对象添加一个 BoxCollider2D 组件以能够屏蔽对 World 对象的操作。
        /// </summary>
        public void SetWorldBlocker(Camera worldCamera)
        {
            _worldBlocker = worldCamera.GetComponent<BoxCollider2D>();
            if (_worldBlocker == null)
            {
                _worldBlocker = worldCamera.gameObject.AddComponent<BoxCollider2D>();
                _worldBlocker.size = new Vector2(100, 100);
            }

            _worldBlocker.enabled = _worldBlockCount > 0;
        }

        /// <summary>
        /// 全屏范围内屏蔽操作 World 对象。
        /// 注意：可嵌套调用，但必须和 UnblockWorld 调用成对。
        /// </summary>
        public void BlockWorld()
        {
            _worldBlockCount++;
            if (_worldBlockCount == 1)
            {
                if (_worldBlocker != null)
                {
                    _worldBlocker.enabled = true;
                }
            }
        }

        /// <summary>
        /// 解除全屏范围内屏蔽操作 World 对象。
        /// 注意：可嵌套调用，但必须和 BlockWorld 调用成对。
        /// </summary>
        public void UnblockWorld()
        {
            if (_worldBlockCount > 0)
            {
                _worldBlockCount--;
                if (_worldBlockCount == 0)
                {
                    if (_worldBlocker != null)
                    {
                        _worldBlocker.enabled = false;
                    }
                }
            }
        }

        /// <summary>
        /// 设置此 UI 模块的配套事件对象是否激活，主要用于和另外的 UI 事件对象共存时会发生冲突的情况。
        /// </summary>
        /// <param name="value">是否激活。</param>
        public void SetEventActive(bool value)
        {
            _eventSystem.gameObject.SetActive(value);
        }

        /// <summary>
        /// 全屏范围内屏蔽操作 UI 和 World 对象。
        /// 注意：可嵌套调用，但必须和 Unblock 调用成对。
        /// </summary>
        public void Block()
        {
            _blockCount++;
            if (_blockCount == 1)
            {
                _eventSystem.enabled = false;
            }

            BlockWorld();
        }

        /// <summary>
        /// 解除全屏范围内屏蔽操作 UI 和 World 对象。
        /// 注意：可嵌套调用，但必须和 Block 调用成对。
        /// </summary>
        public void Unblock()
        {
            if (_blockCount > 0)
            {
                _blockCount--;
                if (_blockCount == 0)
                {
                    _eventSystem.enabled = true;
                }
            }

            UnblockWorld();
        }

        public bool TryGet<T>(UIEnum uiEnum, out T t) where T : UIPanel
        {
            t = default;
            foreach (var kv in _panels)
            {
                if (kv.Value == uiEnum)
                {
                    t = kv.Key as T;
                    return true;
                }
            }
            return false;
        }

        public bool TryGet(UIEnum uiEnum, out UIPanel ui)
        {
            ui = default;
            foreach (var kv in _panels)
            {
                if (kv.Value == uiEnum)
                {
                    ui = kv.Key as UIPanel;
                    return true;
                }
            }
            return false;
        }

        public UIPanel GetCurrentOpenUI()
        {
            _openedStack.TryPeek(out var element);
            return element;
        }

        public T CreateUIData<T>() where T : UIData
        {
            var pool = PoolManager.Instance.GetPool<T>();
            if (pool == null)
            {
                pool = PoolManager.Instance.CreatePool(
                    createFunc: () => Activator.CreateInstance<T>()
                );
            }
            return pool.Get();
        }

        public void ReleaseUIData<T>(T data) where T : UIData
        {
            var pool = PoolManager.Instance.GetPool<T>();
            pool?.Release(data);
        }

        /*
         * TODO:
         * LoadingLayer和Overlay的显示和隐藏逻辑需要特殊处理，
         * 当打开低于这两层的UI时，不需要关闭它们，因为这两层是起到遮挡作用的
         * Open和Close都需要做处理
         */

        #region OPEN UI

        /// <summary>
        /// 创建并显示一个 UI 元素
        /// </summary>
        /// <param name="uiEnum">UI枚举</param>
        /// <param name="data">元素数据</param>
        /// <typeparam name="T">面板所需的数据类型</typeparam>
        public void Open<T>(UIEnum uiEnum, T data) where T : UIData
        {
            OpenSync<T>(uiEnum, data);
        }

        public void Open(UIEnum uiEnum)
        {
            OpenSync(uiEnum);
        }

        private UIPanel OpenSync(UIEnum uiEnum)
        {
            return OpenCore(
                uiEnum,
                createFunc: () => CreateSync(uiEnum),
                reopenFunc: panel =>
                {
                    if (panel.Data != null)
                    {
                        ReleaseUIData(panel.Data);
                    }
                });
        }

        private UIPanel OpenSync<T>(UIEnum uiEnum, T data) where T : UIData
        {
            return OpenCore(
                uiEnum,
                createFunc: () => CreateSync<T>(uiEnum, data),
                reopenFunc: panel =>
                {
                    if (panel.Data != null)
                    {
                        ReleaseUIData(panel.Data);
                    }
                    panel.Data = data;
                });
        }

        private UIPanel OpenCore(
            UIEnum uiEnum,
            Func<UIPanel> createFunc,
            Action<UIPanel> reopenFunc = null)
        {
            // 禁止重复打开同一UI（栈顶即目标）
            if (GetCurrentOpenUI() is UIPanel currentOpenUI && currentOpenUI.UIEnum == uiEnum)
            {
                reopenFunc?.Invoke(currentOpenUI);
                if (currentOpenUI.Data != null && reopenFunc == null)
                {
                    ReleaseUIData(currentOpenUI.Data);
                }
                currentOpenUI.Show().Forget();
                return currentOpenUI;
            }

            Block();

            UIPanel openTarget;
            if (TryGet(uiEnum, out var found))
            {
                openTarget = found;
                reopenFunc?.Invoke(openTarget);
            }
            else
            {
                openTarget = createFunc();
            }

            while (_openedStack.Count > 0)
            {
                var top = _openedStack.Peek();
                if (top.Layer >= openTarget.Layer)
                {
                    if (top.Layer >= UILayer.Loading) break;
                    _openedStack.Pop();
                    _suspendedStack.Push(top);
                    top.Hide().Forget();
                }
                else break;
            }

            _openedStack.Push(openTarget);

            SetUIAtTopOfLayer(openTarget);
            openTarget.Show().Forget();
            Unblock();
            return openTarget;
        }

        #endregion

        #region CLOSE UI

        public void Close(UIEnum uiEnum)
        {
            CloseAsync(uiEnum).Forget();
        }

        public void CloseCurrentUI()
        {
            if (_openedStack.Count > 0)
            {
                UIElement closeTarget = _openedStack.Pop();
                CloseAsync(closeTarget).Forget();
            }
        }

        private async UniTask CloseAsync(UIEnum uiEnum)
        {
            if (!TryGet(uiEnum, out UIPanel closeTarget))
            {
                Log.Error($"close async error, try get ui failed, uiEnum:{uiEnum}", LogTag.UI);
                return;
            }
            if (closeTarget.IsHidden() || closeTarget.IsClosing())
            {
                Log.Warning($"close async warning, close target is already closed, uiEnum:{uiEnum}", LogTag.UI);
                return;
            }

            bool isFoundInStackSuccess = false;
            if (_openedStack.Count > 0)
            {
                _tempStack.Clear();
                while(_openedStack.Count > 0)
                {
                    if (_openedStack.Peek() == closeTarget)
                    {
                        _openedStack.Pop();
                        isFoundInStackSuccess = true;
                        break;
                    }
                    _tempStack.Push(_openedStack.Pop());
                }
                if (_tempStack.Count > 0)
                {
                    while (_tempStack.Count > 0)
                    {
                        _openedStack.Push(_tempStack.Pop());
                    }
                }
            }
            if (!isFoundInStackSuccess)
            {
                Log.Error($"close async error, close target not found in openedStack, uiEnum:{uiEnum}", LogTag.UI);
            }
            await closeTarget.Close();
            _closedElements.Enqueue(closeTarget);
            // Resotre suspended分两步
            // 第一步：恢复栈顶元素，需要比close target的Layer高或相等才行，否则抛异常(从opened出栈顺序是从高->低)
            // 第二步: 恢复比第一个恢复元素的Layer高且在栈中连续的元素
            if (_suspendedStack.TryPeek(out UIPanel firstSusp))
            {
                if (firstSusp.Layer < closeTarget.Layer)
                {
                    return;
                }
                _suspendedStack.Pop();
                SetUIAtTopOfLayer(firstSusp);
                firstSusp.Show().Forget();
                _openedStack.Push(firstSusp);
                var preSusp = firstSusp;
                while (_suspendedStack.TryPeek(out UIPanel susp))
                {
                    if (susp.Layer > preSusp.Layer)
                    {
                        _suspendedStack.Pop();
                        SetUIAtTopOfLayer(susp);
                        susp.Show().Forget();
                        _openedStack.Push(susp);
                        preSusp = susp;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        private async UniTask CloseAsync(UIElement closeTarget)
        {
            if (_panels.TryGetValue(closeTarget, out var closeTargetEnum))
            {
                await CloseAsync(closeTargetEnum);
            }
        }

        public void CloseAll()
        {
            foreach (var kv in _panels)
            {
                UIElement element = kv.Key;
                element.Close().Forget();
                _closedElements.Enqueue(element);
            }
            
            _openedStack.Clear();
            _suspendedStack.Clear();
        }

        public void CloseOthers()
        {
            var curOpenUI = GetCurrentOpenUI();
            foreach (var kv in _panels)
            {
                UIElement element = kv.Key;
                if (curOpenUI == element)
                {
                    continue;
                }
                element.Close().Forget();
                _closedElements.Enqueue(element);
            }

            _tempStack.Clear();
            while (_openedStack.Count > 0)
            {
                var popedUI = _openedStack.Pop();
                if (popedUI == curOpenUI)
                {
                    _tempStack.Push(popedUI);
                }
            }
            if (_tempStack.Count > 0)
            {
                _openedStack.Push(_tempStack.Pop());
            }
            _suspendedStack.Clear();
        }

        #endregion

        #endregion

        #region Private Methods

        private void InitSafeArea()
        {
            float scale = 1 / RootCanvas.scaleFactor;
            Rect safeArea = Screen.safeArea;
            float bottomNotch = safeArea.y;
            float topNotch = ScreenSize.y - safeArea.y - safeArea.height;
            float notch = Mathf.Max(bottomNotch, topNotch);
            safeArea.x *= scale;
            safeArea.y = notch * scale;
            safeArea.width *= scale;
            safeArea.height = (ScreenSize.y - notch * 2) * scale;
            SafeArea = safeArea;
        }

        private void InitScreenSize()
        {
#if UNITY_EDITOR
            System.Type typeGameView = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            System.Reflection.MethodInfo methodGetSizeOfMainGameView = typeGameView.GetMethod("GetSizeOfMainGameView", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            ScreenSize = (Vector2) methodGetSizeOfMainGameView.Invoke(null, null);
#else
            ScreenSize = new Vector2(Screen.width, Screen.height);
#endif
        }

        private UIPanel CreateSync(UIEnum uiEnum)
        {
            var uiName = uiEnum.ToString();
            var path = UI_ROOT_PATH + uiName;
            var prefab = Game.Asset.Load<GameObject>(path);
            if (prefab == null)
            {
                Log.Error($"CreateSync prefab is null, path:{path}", LogTag.UI);
                return null;
            }
            GameObject instance = UnityEngine.Object.Instantiate(prefab, _root, false);
            instance.name = uiName;
            if (!instance.TryGetComponent<UIPanel>(out var uiComponent))
            {
                Log.Error($"CreateSync cant find component(UIPanel), uiName:{uiName}", LogTag.UI);
                return null;
            }
            if (!uiComponent.name.Contains(uiName))
            {
                Log.Error($"CreateSync ui and uicomponet not match, uiName:{uiName}, componentName:{uiComponent.name}", LogTag.UI);
                return null;
            }

            var uiLayer = uiComponent.Layer;
            var layerRoot = GetOrCreateLayer(uiLayer);
            uiComponent.transform.SetParent(layerRoot);
            SortLayerElements(layerRoot);

            uiComponent.Prepare().Forget();
            uiComponent.Init();
            _panels.Add(uiComponent, uiEnum);
            return uiComponent;
        }

        private UIPanel CreateSync<T>(UIEnum uiEnum, T data) where T : UIData
        {
            var uiComponent = CreateSync(uiEnum);
            if (uiComponent is UIPanel<T>)
            {
                uiComponent.Data = data;
                return uiComponent;
            }
            Log.Error($"CreateSync<T> cant find component(UIPanel<{typeof(T).Name}>), uiName:{uiEnum}", LogTag.UI);
            return null;
        }

        private Transform GetOrCreateLayer(UILayer uiLayer)
        {
            var layerName = uiLayer.ToString();
            var layer = _root.Find(layerName);
            if (layer == null)
            {
                layer = new GameObject(layerName, typeof(RectTransform)).transform;
                layer.SetParent(_root);
                // 设置Anchor和Pivot
                var rectTransform = layer.GetComponent<RectTransform>();
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.anchorMin = new Vector2(0, 0);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = Vector2.zero;
                // 设置transform
                layer.localPosition = Vector3.zero;
                layer.rotation = Quaternion.identity;
                layer.localScale = Vector3.one;

                SortAllLayers();
            }
            return layer;
        }

        private void SortAllLayers()
        {
            if (_root == null)
            {
                Log.Error("sort all layers, root is null", LogTag.UI);
                return;
            }
            var layers = new List<(Transform Transform, UILayer Layer)>();
            for (int i = 0; i < _root.childCount; i++)
            {
                var child = _root.GetChild(i);
                // 如果转换失败也是正常的, 因为UI生成时会先临时存放在UIRoot下, 等Layer创建时再移动到对应Layer下
                if (System.Enum.TryParse<UILayer>(child.name, out var layerEnum))
                {
                    layers.Add((child, layerEnum));
                }
            }
            layers.Sort((a, b) => a.Layer.CompareTo(b.Layer));
            for (var i = 0; i < layers.Count; i++)
            {
                layers[i].Transform.SetSiblingIndex(i);
            }
        }

        private void SortLayerElements(Transform layer)
        {
            if (layer == null)
            {
                Log.Error("sort layer elements, layer is null", LogTag.UI);
                return;
            }
            var layerElems = new List<(Transform Transform, UIEnum UIEnum)>();
            for (int i = 0; i < layer.childCount; i++)
            {
                var child = layer.GetChild(i);
                if (System.Enum.TryParse<UIEnum>(child.name, out var uiEnum))
                {
                    layerElems.Add((child, uiEnum));
                }
            }
            layerElems.Sort((a, b) => a.UIEnum.CompareTo(b.UIEnum));
            for (var i = 0; i < layerElems.Count; i++)
            {
                layerElems[i].Transform.SetSiblingIndex(i);
            }
        }

        private void SetUIAtTopOfLayer(UIElement uiElement)
        {
            uiElement.transform.SetAsLastSibling();
        }

        private void ProcessDestroyPending()
        {
            if (_destroyPending.IsNullOrEmpty())
            {
                return;
            }

            for (int i = _destroyPending.Count - 1; i >= 0; i--)
            {
                UIElement element = _destroyPending[i];
                if (!element.IsDestroyed())
                {
                    element.Destroy();
                }
                _destroyPending.RemoveAt(i);
                _panels.Remove(element);
            }

            if (_destroyPending.Count <= 0)
            {
                Resources.UnloadUnusedAssets();
            }
        }

        private void CleanUnusedUI()
        {
            if (Time.time - _lastCheckCleanTime <= AUTO_CLEAN_INTERVAL)
            {
                return;
            }
            if (_panels.Count <= DEFAULT_CAPACITY)
            {
                return;
            }
            _lastCheckCleanTime = Time.time;
            int removeCount = _panels.Count - DEFAULT_CAPACITY;
            for (int i = 0; i < removeCount; i++)
            {
                if (_closedElements.TryDequeue(out var closedUI))
                {
                    _destroyPending.Add(closedUI);
                }
                else
                {
                    Log.Error($"CleanUnusedUI error, closedElements dequeue failed", LogTag.UI);
                }
            }
        }

        #endregion
    }
}