/*
<copyright file="BGRuntimeEntityToolBind.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityToolBind : BGRuntimeEntityTool
    {
        public override string Name => "Bind";

        public override void OnChoose()
        {
            var binders = Resources.FindObjectsOfTypeAll<BGDataBinderGoA>();
            if (binders != null && binders.Length > 0)
            {
                foreach (var binder in binders) binder.Bind();
                BGRuntimeDialog.Info(binders.Length + " binders are invoked.");
            }
            else BGRuntimeDialog.Info("No binders found.");
        }

        public override bool IsHidden(BGRuntimeEditorHideGui hideGui) => hideGui.HideBindButton;
    }
}