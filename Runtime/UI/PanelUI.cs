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

        protected override void AfterInit()
        {
            base.AfterInit();
        }

        public override void OnPanelShow(PanelUI panel)
        {
            base.OnPanelShow(panel);
        }

        public override void OnPanelHide(PanelUI panel)
        {
            base.OnPanelHide(panel);
        }
    }
}
