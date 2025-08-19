/*
<copyright file="BGPaneLazyLoad.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLazyLoad : BGAddonPane<BGAddonLazyLoad>
    {
        protected override string Description => "Addon adds support for loading Repo data on demand";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/LazyLoad/";

        protected override void GuiEnabled(BGAddonLazyLoad addon)
        {
            //we disable lazy load addon for localization users
            if (BGLocalizationUglyHacks.HasLocalizationAddon(addon.Repo))
            {
                GUILayout.Label("Lazyload addon is temporarily disabled for localization addon users!", BGStyle.Attention);
                return;
            }
            
            BGEditorUtility.Toggle("Disconnect Entities", addon.DisconnectEntity, b => addon.DisconnectEntity = b);
            BGEditorUtility.HelpBox("'Disconnect Entities' means, that all BGEntityGo objects in the scene will be disconnected from database until it's actually lazy-loaded" +
                                    "", MessageType.Info);

            BGEditorUtility.Toggle("Enable In Build", addon.EnabledForPlayMode, b => addon.EnabledForPlayMode = b);
            BGEditorUtility.HelpBox("'Enable In Build' means, that lazy-loading will also work in the build. This is not recommended" +
                                    "", MessageType.Info);
        }
    }
}