using System;

namespace Origine
{
    public enum PanelMode
    {
        FullScreen,
        Popup,
    }

    public abstract class PanelUI : BaseUI
    {
        public virtual PanelMode Mode { get; private set; }

        protected InputKeyBinder[] keyBinders = { };

        protected override void AfterInit()
        {
            base.AfterInit();
            keyBinders = Self.GetComponentsInChildren<InputKeyBinder>(true);
        }

        public override void OnPanelShow(PanelUI panel)
        {
            base.OnPanelShow(panel);
            Array.ForEach(keyBinders, keyBinder =>
            {
                if (!keyBinder.gameObject.activeInHierarchy)
                    return;
                keyBinder.OnDisable();
            });
        }

        public override void OnPanelHide(PanelUI panel)
        {
            base.OnPanelHide(panel);
            Array.ForEach(keyBinders, keyBinder =>
            {
                if (!keyBinder.gameObject.activeInHierarchy)
                    return;
                keyBinder.OnEnable();
            });
        }
    }
}
