/*
<copyright file="BGMetaToolPopupA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMetaToolPopupA : BGMetaToolA
    {
        protected abstract Vector2 Size { get; }
        
        public override void Run(BGMetaEntity meta, Vector2 currentMousePosition)
        {
            BGPopup.Popup(Name, Size.x, Size.y, popup => Gui(popup, meta), null, () => currentMousePosition);
        }
        
        protected abstract void Gui(BGPopup popup, BGMetaEntity meta);

    }
}