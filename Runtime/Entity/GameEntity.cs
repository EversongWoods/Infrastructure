using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using UnityEngine;
using UnityEngine.Pool;

namespace Origine
{
    /// <summary>
    /// 自动引用特性, 
    /// 在<see cref="GameEntity"/>中标记字段, 将会在执行<see cref="GameEntity.CollectAutoReferences"/>时,
    /// 从<see cref="GameEntity.Self"/>>中搜索字段名称和类型匹配的组件, 如果显式为<see cref="Name"/> 赋值,
    /// 在匹配失败的情况下, 会直接调用 <see cref="GameObject.Transform.Find(Name)"/> 查找对象及其组件,
    /// 如果 <see cref="Name=/</> 则从自身组件开始匹配
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class AutoRefAttribute : Attribute
    {
        public string Name { get; set; }

        public AutoRefAttribute() { }
        public AutoRefAttribute(string name) => Name = name;
    }

    /// <summary>
    /// 游戏实体, 必须为游戏实体指定一个 <see cref="GameObject"/>
    /// </summary>
    public partial class GameEntity : Entity
    {
        #region Properties
        public GameObject Self
        {
            get => objRef;
            protected set
            {
                objRef = value;
                if (objRef != null)
                    References[value] = this;
            }
        }
        private GameObject objRef;

        public Transform Transform => Self ? Self.transform : null;
        public virtual bool Initialized { get; protected set; }
        public virtual bool IsNullOrDisposed => !Self || disposed;
        public virtual IObjectPool<GameObject> ObjectPool { get; protected set; }
        #endregion

        #region LifeCircle
        protected virtual void CollectAutoReferences()
        {
            var fields = GetType().GetFields(BindingFlags.Public
                | BindingFlags.NonPublic
                | BindingFlags.Instance
                | BindingFlags.IgnoreCase);

            var binders = fields.Select(f =>
            {
                var bind = f.TryGetAttribute(out AutoRefAttribute autoRefAttribute);
                return (field: f, bind: autoRefAttribute);
            })
            .Where(b =>
            {
                var isSubClass = b.field.FieldType.IsSubclassOf(typeof(Component)) || b.field.FieldType == typeof(GameObject);
                return b.bind != null && isSubClass;
            });

            if (!binders.Any())
                return;

            var caches = new Dictionary<string, HashSet<GameObject>>(StringComparer.OrdinalIgnoreCase);
            var descendants = Self.DescendantsAndSelf();
            foreach (var descendant in descendants)
            {
                if (!caches.ContainsKey(descendant.name)) caches[descendant.name] = new HashSet<GameObject>() { descendant };
                else caches[descendant.name].Add(descendant);
            }

            foreach (var (field, bind) in binders)
            {
                Component comp = null;
                GameObject go = null;
                var bindName = string.IsNullOrWhiteSpace(bind.Name) ? field.Name : bind.Name;

                if (string.IsNullOrWhiteSpace(bind?.Name)
                    || !bind.Name.Equals("/", StringComparison.OrdinalIgnoreCase))
                {
                    if (caches.ContainsKey(bindName))
                        foreach (var target in caches[bindName])
                        {
                            if (field.FieldType == typeof(GameObject))
                            {
                                go = target;
                                break;
                            }
                            if (target.TryGetComponent(field.FieldType, out comp))
                                break;
                        }

                    if (!comp)
                    {
                        var target = Self.transform.Find(bindName);
                        if (target != null) target.TryGetComponent(field.FieldType, out comp);
                    }
                }
                else
                {
                    comp = Self.GetComponent(field.FieldType);
                }

                if (go != null)
                { 
                    field.SetValue(this, go);
                    continue;
                }

                if (!comp)
                {
                    Debug.LogError($"Entity {GetType().Name} Cannot found component {field.FieldType}:{field.Name} from {bindName}", Self);
                    continue;
                }


                field.SetValue(this, comp);
            }
        }
        public override void Dispose()
        {
            base.Dispose();
            disposables.Dispose();
            if (ObjectPool != null)
                ObjectPool.Release(Self);
            else
                UnityEngine.Object.Destroy(Self);
        }
        #endregion

        #region Components
        public bool TryGetNativeComponent<T>(out T comp) => Self.TryGetComponent(out comp);
        public T FindNativeComponent<T>(string name) where T : Component => Utility.Find<T>(Self, name);
        public T GetNativeComponent<T>() where T : Component => Self.GetComponent<T>();
        #endregion

        #region static
        public static readonly Dictionary<GameObject, GameEntity> References = new Dictionary<GameObject, GameEntity>();
        public static implicit operator GameObject(GameEntity value) => value.Self;
        public static implicit operator GameEntity(GameObject value) => References.ContainsKey(value) ? References[value] : null;
        #endregion
    }
}