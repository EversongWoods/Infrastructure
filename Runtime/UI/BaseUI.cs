using System;
using System.Collections.Generic;

using R3;

using UnityEngine;
using UnityEngine.EventSystems;

namespace Origine
{
    public abstract partial class BaseUI : GameEntity
    {
        public GameObject Parent { get; protected set; }
        public IReadOnlyList<BaseUI> Childs => _childWindows;
        public IReadOnlyCollection<BaseUI> Groups => _groupWindows.Keys;

        protected BaseUI _parentWindow;
        protected GameObject _prefab;
        protected readonly List<BaseUI> _childWindows = new();
        protected readonly Dictionary<BaseUI, bool> _groupWindows = new();
        protected readonly HashSet<BaseUI> _exclusionWindows = new();
        protected readonly CompositeDisposable _showHideDisposables = new();

        [Inject]
        protected IUIManager _manager;


        public bool Enabled => Self && Self.activeSelf;
        public bool IsDestroyed { get; protected set; }

        public virtual bool IsStacking { get; protected set; }
        public virtual int Order { get; protected set; }
        public int OriginalOrder { get; protected set; }

        public virtual string AssetCategroyPrefix { get; set; } = "UI";
        public virtual string AssetName { get; protected set; }

        protected BaseUI()
        {
            AssetName = $"{AssetCategroyPrefix}/{GetType().Name}.prefab";
        }

        /// <summary>
        /// 在资源加载之前的首次初始化
        /// </summary>
        public virtual void Preinitialize()
        {

        }

        protected virtual void InitializeChildWindow()
        {
        }

        protected virtual void AfterInit()
        {
        }

        protected virtual void ConfigureGroup()
        {

        }

        protected void AddToGroup<T>(bool overlay = false) where T : BaseUI
        {
            var ui = _manager.GetOrCreate<T>();
            _groupWindows[ui] = overlay;
        }

        protected void AddToExclusionGroup<T>() where T : BaseUI
        {
            _exclusionWindows.Add(_manager.GetOrCreate<T>());
        }

        public virtual bool CanShow()
        {
            return true;
        }

        public bool IsInGroup(BaseUI window) => _groupWindows.ContainsKey(window);

        protected virtual void AfterShow()
        {
            AfterShowComponent();
        }

        protected virtual void BeforeClose()
        {
            _showHideDisposables.Clear();
            BeforeCloseComponent();
        }

        protected virtual void BeforeDestory() => BeforeDestoryComponent();

        public void SetVisible(bool visible)
        {
            if (visible) Show();
            else Close();
        }

        public void Initialize(GameObject parent, GameObject prefab)
        {
            Parent = parent;
            _prefab = prefab;
            if (prefab.TryGetComponent(out Canvas canvas))
                Order = canvas.sortingOrder;
            Create();

        }

        private void Create()
        {
            Self = GameObject.Instantiate(_prefab);
            Self.name = GetType().Name;
            Self.transform.SetParent(Parent.transform, false);
            Self.SetActive(false);

            ConfigureOrderSorting();
            CollectAutoReferences();
            ConfigureGroup();
            AfterInit();
            InitializeChildWindow();
        }

        public virtual void Show()
        {
            if (_prefab && !Self)
                Create();

            if (!Enabled)
                Self.SetActive(true);
            else
                BeforeClose();

            AfterShow();

            foreach (var ui in _groupWindows)
                _manager.Show(ui.Key.GetType());

            foreach (var ui in _exclusionWindows)
                _manager.Close(ui.GetType());

            AfterShowGroup();
        }

        /// <summary>
        /// 当其他UI以面板模式显示
        /// </summary>
        public virtual void OnPanelShow(PanelUI panel)
        {

        }

        public virtual void OnPanelHide(PanelUI panel)
        {

        }

        public virtual void ConfigureOrderSorting()
        {
            var parentCanvas = Self.GetComponent<Canvas>();
            OriginalOrder = parentCanvas.sortingOrder;

            var canvases = Self.GetComponentsInChildren<Canvas>(true);
            foreach (var canvas in canvases)
            {
                if (!canvas.overrideSorting || canvas.gameObject == Self) continue;
                canvas.sortingOrder += parentCanvas.sortingOrder;
            }
        }

        protected virtual void AfterShowGroup()
        {
        }

        public virtual void Close()
        {
            if (!Enabled)
                return;

            foreach (var window in _childWindows)
                window.Close();

            foreach (var window in _groupWindows)
                window.Key.Close();

            BeforeClose();

            if (Self)
                Self.SetActive(false);
        }

        public override void Dispose()
        {
            BeforeDestory();
            base.Dispose();
            IsDestroyed = true;

            if (Self)
            {
                GameObject.Destroy(Self);
                Self = null;
            }
        }

        public T GetChildWindow<T>() where T : BaseUI
        {
            for (int i = 0, max = _childWindows.Count; i < max; ++i)
            {
                BaseUI tmpChildWindow = _childWindows[i];

                if (null != tmpChildWindow && tmpChildWindow.GetType() == typeof(T))
                    return tmpChildWindow as T;
            }

            return null;
        }

        public BaseUI GetChildWindow(Type type)
        {
            for (int i = 0, max = _childWindows.Count; i < max; ++i)
            {
                BaseUI tmpChildWindow = _childWindows[i];

                if (null != tmpChildWindow && tmpChildWindow.GetType() == type)
                    return tmpChildWindow;
            }

            return null;
        }

        public BaseUI GetChildWindowByName(string name)
        {
            for (int i = 0, max = _childWindows.Count; i < max; ++i)
            {
                var child = _childWindows[i];
                if (child != null && child.AssetName.Equals(name))
                    return child;
            }

            return null;
        }

        public bool HasChild(BaseUI child) => _childWindows.Contains(child);

        public virtual void AddChildWindow<TChild>(TChild child, 
            GameObject prefab, 
            GameObject parentGo = null) where TChild : BaseUI
        {
            child._parentWindow = this;
            child.Initialize(parentGo ? parentGo : Self, prefab);
            _childWindows.Add(child);
        }

        public T Find<T>(string name) where T : Component => Utility.Find<T>(Self, name);

        public T FindByTitleCase<T>(string name) where T : Component => Utility.Find<T>(Self, name.TitleCase());

        protected static T Find<T>(GameObject go, string name) where T : Component => Utility.Find<T>(go, name);

        protected static T Find<T>(Component comp, string name) where T : Component => Utility.Find<T>(comp.gameObject, name);

        protected static T FindByTitleCase<T>(GameObject go, string name) where T : Component => Utility.Find<T>(go, name.TitleCase());

        protected static T FindByTitleCase<T>(Component comp, string name) where T : Component => Utility.Find<T>(comp.gameObject, name.TitleCase());

        public GameObject Find(string name) => Utility.Find(Self, name);

        public GameObject FindByTitleCase(string name) => Utility.Find(Self, name.TitleCase());

        protected static GameObject Find(GameObject go, string name) => Utility.Find(go, name);

        protected static GameObject Find(Component comp, string name) => Utility.Find(comp.gameObject, name);

        protected static GameObject FindByTitleCase(GameObject go, string name) => Utility.Find(go, name.TitleCase());

        protected static GameObject FindByTitleCase(Component comp, string name) => Utility.Find(comp.gameObject, name.TitleCase());

        public static void SetActive(GameObject go, bool active) => Utility.SetActive(go, active);

        public static void SetActive<T>(T instance, bool active) where T : Component => Utility.SetActive(instance, active);

        protected static void RegisterEventClick(GameObject go, Action<PointerEventData> handle)
        {
            if (null == go || null == handle)
                return;

            PointerEventListener.GetOrAdd(go).onClick = handle;
        }

        protected static void RegisterEventClick(Component comp, Action<PointerEventData> handle)
        {
            if (null == comp || null == handle)
                return;

            PointerEventListener.GetOrAdd(comp.gameObject).onClick = handle;
        }

        protected static void RegisterEventClickDown(Component comp, Action<PointerEventData> handle) => RegisterEventClickDown(comp.gameObject, handle);

        protected static void RegisterEventClickDown(GameObject go, Action<PointerEventData> handle)
        {
            if (null == go || null == handle)
                return;

            PointerEventListener.GetOrAdd(go).onDown = handle;
        }

        protected static void RegisterEventClickUp(Component comp, Action<PointerEventData> handle) => RegisterEventClickUp(comp.gameObject, handle);
        protected static void RegisterEventClickUp(GameObject go, Action<PointerEventData> handle)
        {
            if (null == go || null == handle)
                return;

            PointerEventListener.GetOrAdd(go).onUp = handle;
        }

        protected static void RegisterEventClickEnter(GameObject go, Action<PointerEventData> handle)
        {
            if (null == go || null == handle)
                return;

            PointerEventListener.GetOrAdd(go).onEnter = handle;
        }

        protected static void RegisterEventClickExit(GameObject go, Action<PointerEventData> handle)
        {
            if (null == go || null == handle)
                return;

            PointerEventListener.GetOrAdd(go).onExit = handle;
        }
    }
}