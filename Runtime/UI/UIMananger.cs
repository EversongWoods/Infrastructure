using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using R3;
using Cysharp.Threading.Tasks;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;

using Origine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Origine
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class UIInterfaceAttribute : Attribute
    {
        public string Label { get; set; }
        public Type Type { get; set; }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class UILabelAttribute : Attribute
    {
        public string Name { get; set; }
    }

    public sealed class UIManager : GameModule, IUIManager
    {
        public IReadOnlyDictionary<Type, GameObject> Prefabs => prefabs;
        public IReadOnlyList<BaseUI> Windows => uiWindows;

        public GameObject Root { get; private set; }

        public ReactiveCommand<(BaseUI, bool)> UIChangeCommand { get; private set; } = new ReactiveCommand<(BaseUI, bool)>();

        private readonly List<BaseUI> uiWindows = new List<BaseUI>();
        private readonly List<IUpdatable> updatables = new List<IUpdatable>();
        private readonly Dictionary<string, IResourceLocation> labelResources = new Dictionary<string, IResourceLocation>();
        private readonly Dictionary<Type, GameObject> prefabs = new Dictionary<Type, GameObject>();

        private readonly HashSet<string> labelNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<Type, BaseUI> variants = new Dictionary<Type, BaseUI>();
        private readonly HashSet<BaseUI> ignores = new HashSet<BaseUI>();
        private Camera overlayCamera;

        public override int Priority => 0;

        [Inject]
        private readonly IObjectResolver _objectResolver;
        [Inject]
        private readonly IResourceSystem _resourceSystem;

        public async UniTask InitializeAsync(string rootPath, IList<string> labels = null)
        {
            Root = GameObject.Find("UIManager");
            if (Root == null)
            {
                var handle = await Addressables.LoadAssetAsync<GameObject>(rootPath).Task;
                Root = GameObject.Instantiate(handle);
            }
            overlayCamera = Root.GetComponentInChildren<Camera>();
            GameObject.DontDestroyOnLoad(Root);
            if (labels?.Count > 0)
            {
                var locations = await Addressables.LoadResourceLocationsAsync(labels, Addressables.MergeMode.Intersection).Task;
                foreach (var location in locations)
                {
                    var assetName = location.PrimaryKey.Split('/').LastOrDefault();
                    if (string.IsNullOrWhiteSpace(assetName)) continue;
                    var uiName = assetName.Substring(0, assetName.Length - ".prefab".Length);
                    labelResources[uiName] = location;
                }
                labelNames.UnionWith(labels);
            }

            var uis = _objectResolver.Resolve<IReadOnlyList<BaseUI>>();
            foreach (var ui in uis)
            {
                var type = ui.GetType();
                if (!type.TryGetAttribute<UIInterfaceAttribute>(out _))
                    continue;

                var interfaceUI = uis
                    .Where(u => labelNames.Any(l => u.GetType().Name.StartsWith(l) && u.GetType().Name.EndsWith(type.Name)))
                    .FirstOrDefault();

                variants[type] = interfaceUI ?? ui;
            }

            foreach (var ui in uis)
            {
                await LoadPrefabAsync(ui);
            }

            //await UniTask.WhenAll(uis.Select(ui => LoadPrefabAsync(ui)));
        }

        private async UniTask LoadPrefabAsync(BaseUI ui)
        {
            var type = ui.GetType();

            if (variants.ContainsKey(type.BaseType)
                && type.BaseType.TryGetAttribute(out UIInterfaceAttribute _))
                return;

            var real = variants.ContainsKey(type)
                ? variants[type]
                : ui;
            real.Preinitialize();

            if (!variants.ContainsKey(type))
                if (type.TryGetAttribute<UILabelAttribute>(out var label))
                    if (labelNames.Count <= 0 || !labelNames.Contains(label.Name))
                        ignores.Add(ui);

            var path = labelResources.ContainsKey(type.Name)
                ? labelResources[type.Name].PrimaryKey
                : ui.AssetName;

            try
            {
                var handle = await _resourceSystem.LoadAssetAsync<GameObject>(path);
                handle.Data.SetActive(false);

                prefabs[type] = handle.Data;
                uiWindows.Add(ui);
                if (ui is IUpdatable updatable)
                    updatables.Add(updatable);
                Debug.Log($"Load {ui.GetType().Name} successful!");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Cannot found prefab , ui={ui.GetType().Name}, path={path},exception={ex}");
            }
        }

        public override void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < updatables.Count; i++)
            {
                var window = updatables[i];
                if (!window.Enabled) continue;
                window.OnUpdate(deltaTime);
            }
        }

        public override void OnDispose()
        {
            for (int i = 0; i < uiWindows.Count; i++)
                uiWindows[i].Dispose();

            uiWindows.Clear();
        }

        public BaseUI GetOrCreate(Type type)
        {
            var window = variants.ContainsKey(type)
                ? variants[type]
                : (BaseUI)_objectResolver.Resolve(type);

            if (window == null)
            {
                window = (BaseUI)Activator.CreateInstance(type);
                _objectResolver.Inject(window);
                uiWindows.Add(window);
            }

            if (!prefabs.ContainsKey(type) && !variants.ContainsKey(type.BaseType))
            {
                Debug.LogError($"Cannot found prefab {type.FullName}!");
                return window;
            }

            if (!window.Self)
            {
                window.Initialize(Root, prefabs[type]);
                SortOrder();
            }


            return window;
        }

        public T GetOrCreate<T>() where T : BaseUI => (T)GetOrCreate(typeof(T));

        public BaseUI GetOrCreate(string name)
        {
            var ui = uiWindows.FirstOrDefault(u => u.GetType().Name == name);

            if (ui is not null)
            {
                if (!ui.Self)
                {
                    ui.Initialize(Root, prefabs[ui.GetType()]);
                    SortOrder();
                }
                return ui;
            }

            Type tmpType = AssemblyCollection.GetType(name);
            if (tmpType is null)
                return ui;

            return GetOrCreate(tmpType);
        }

        public void Toggle<T>(bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();
            if (window.Enabled) CloseInternal(window);
            else ShowInternal(window, exclude);
        }

        private void Exclude(BaseUI current, Action<BaseUI> action)
        {
            var others = uiWindows
                .Where(w => w.GetType() != current.GetType()
                    && !current.IsInGroup(w)
                    && !current.HasChild(w))
                .ToList();

            foreach (var ui in others)
            {
                action?.Invoke(ui);
            }
        }

        public BaseUI Show(Type windowType, bool exclude = false)
        {
            var window = GetOrCreate(windowType);
            ShowInternal(window, exclude);
            return window;
        }

        public void SetResolution(float? x = null, float? y = null)
        {
            var scaler = Root.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(x ?? scaler.referenceResolution.x, y ?? scaler.referenceResolution.y);
        }

        public BaseUI Show(string name, bool exclude = false)
        {
            var window = GetOrCreate(name);
            ShowInternal(window, exclude);
            return window;
        }

        public TChild CreateChild<TParent, TChild>(GameObject parentGo = null)
            where TParent : BaseUI
            where TChild : BaseUI
        {
            var parent = GetOrCreate<TParent>();
            var child = parent.GetChildWindow<TChild>();
            if (child != null && !child.IsStacking)
                return child;

            child = Activator.CreateInstance<TChild>();
            parent.AddChildWindow(child, prefabs[typeof(TChild)], parentGo);
            return child;
        }

        public T Show<T>(bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();
            ShowInternal(window, exclude);
            return window;
        }

        public T Show<T, A>(A a, bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();
            if (window is IInitializer<A> initializer)
            {
                initializer.Initialize(a);
                foreach (var group in window.Groups)
                    if (group is IInitializer<A> groupInitializer) groupInitializer.Initialize(a);
            }

            ShowInternal(window, exclude);
            return window;
        }

        public T Show<T, A, B>(A a, B b, bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();

            if (window is IInitializer<A, B> initializer)
            {
                initializer.Initialize(a, b);
                foreach (var group in window.Groups)
                    if (group is IInitializer<A, B> groupInitializer) groupInitializer.Initialize(a, b);
            }

            ShowInternal(window, exclude);
            return window;
        }

        public T Show<T, A, B, C>(A a, B b, C c, bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();

            if (window is IInitializer<A, B, C> initializer)
            {
                initializer.Initialize(a, b, c);
                foreach (var group in window.Groups)
                    if (group is IInitializer<A, B, C> groupInitializer) groupInitializer.Initialize(a, b, c);
            }

            ShowInternal(window, exclude);
            return window;
        }

        public T Show<T, A, B, C, D>(A a, B b, C c, D d, bool exclude = false) where T : BaseUI
        {
            var window = GetOrCreate<T>();

            if (window is IInitializer<A, B, C, D> initializer)
            {
                initializer.Initialize(a, b, c, d);
                foreach (var group in window.Groups)
                    if (group is IInitializer<A, B, C, D> groupInitializer) groupInitializer.Initialize(a, b, c, d);
            }

            ShowInternal(window, exclude);
            return window;
        }

        private void ShowInternal(BaseUI ui, bool exclude)
        {
            if (ignores.Contains(ui))
            {
                Debug.Log($"{ui.GetType()} is not supported for this platform!");
                return;
            }
            if (!ui.CanShow())
                return;

            if (exclude)
                Exclude(ui, w => w.Close());

            ui.Show();
            UIChangeCommand.Execute((ui, true));
            Debug.Log($"Current show ui is {ui.GetType().Name}");

            if (ui is not PanelUI current)
                return;

            foreach (var panel in Windows)
            {
                panel.OnPanelShow(current);
            }
        }

        public void SortOrder()
        {
            uiWindows.Sort((a, b) => a.Order.CompareTo(b.Order));
            for (var i = 0; i < uiWindows.Count; i++)
            {
                var window = uiWindows[i];
                if (!window.Self) continue;
                window.Self.transform.SetSiblingIndex(i);
                window.ConfigureOrderSorting();
            }
        }

        public void Close(string name)
        {
            var ui = uiWindows.FirstOrDefault(x => x.GetType().Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (ui == null)
                return;

            CloseInternal(ui);
        }

        public void Close(BaseUI ui) => CloseInternal(ui);

        public void Close(Type type)
        {
            var ui = uiWindows.FirstOrDefault(x => x.GetType() == type);
            if (ui == null)
                return;

            CloseInternal(ui);
        }

        private void CloseInternal(BaseUI ui)
        {
            ui?.Close();
            UIChangeCommand.Execute((ui, false));
            if (ui is not PanelUI current)
                return;

            foreach (var panel in Windows)
            {
                panel.OnPanelHide(current);
            }
        }

        public void Close<T>() where T : BaseUI => Close(typeof(T));

        public void CloseExcept(params BaseUI[] excepWindows)
        {
            var willCloseWindows = uiWindows.Except(excepWindows);
            foreach (var window in willCloseWindows)
                if (window.Enabled) CloseInternal(window);
        }

        public void Destroy<T>() where T : BaseUI
        {
            var ui = GetOrCreate<T>();
            ui?.Dispose();
        }
    }
}
