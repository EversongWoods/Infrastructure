/*
<copyright file="BGPaneLazyLoad.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLazyLoad : BGAddonPane<BGAddonLazyLoad>
    {
        protected override string Description => "Lazyload addon deters table content loading (rows, fields, keys, indexes) unless it's queried";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/LazyLoad/";

        protected override void GuiEnabled(BGAddonLazyLoad addon)
        {
            GUILayout.Label("LazyLoad addon was removed in version 1.9.1", BGStyle.Attention);
            return;
            //we disable lazy load addon for localization users
            if (BGLocalizationUglyHacks.HasLocalizationAddon(addon.Repo))
            {
                GUILayout.Label("Lazyload addon is temporarily disabled for localization addon users!", BGStyle.Attention);
                return;
            }
            
            BGEditorUtility.Toggle("Disconnect Entities", addon.DisconnectEntity, b => addon.DisconnectEntity = b);
            BGEditorUtility.HelpBox("'Disconnect Entities' means, that while the rows for BGEntityGo objects in the scene are not loaded, no error checks are performed for them, " +
                                    "cause error checks trigger loading. " + 
                                    "Errors icons are shown in the Hierarchy view next to the GameObject name." + 
                                    "", MessageType.Info);

            BGEditorUtility.Toggle("Enable In Build (not recommended)", addon.EnabledForPlayMode, b => addon.EnabledForPlayMode = b);
            BGEditorUtility.HelpBox("'Enable In Build' means, that lazy-loading will also work in the build. This is not recommended" +
                                    "", MessageType.Info);
        }
    }
}