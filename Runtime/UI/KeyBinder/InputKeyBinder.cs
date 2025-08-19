using Origine.BGDatabase;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Origine
{
    public interface IShortcutConfig
    {
        Sprite Icon { get; }
    }

    public class InputKeyBinder : BGEntityGo
    {
        [SerializeField, Header("输入绑定")]
        protected InputAction action;

        public virtual void OnEnable()
        {
            action.Enable();
            action.started += Execte;
        }

        protected virtual void Execte(InputAction.CallbackContext ctx)
        {
        }

        public virtual void OnDisable()
        {
            action.Disable();
            action.started -= Execte;
        }
    }

    [RequireComponent(typeof(Button))]
    public class InputKeyBinder<T> : InputKeyBinder where T : Selectable
    {
        [SerializeField, Header("组件")]
        protected T component;
        [SerializeField, Header("快捷键图标")]
        protected Image shortcut;

        public override void Start()
        {
            base.Start();
            if (component == null)
                component = GetComponent<T>();
            if (!component)
                Debug.LogError($"InputKeyBinder require UnityEngine.UI.Selectable component!");
            if (shortcut && Entity is IShortcutConfig config)
                shortcut.sprite = config.Icon;
        }
    }
}
