/*
<copyright file="BGListViewPlugins.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGListViewPlugins : BGListView<BGPluginsManager.PluginModel>
    {
        public BGListViewPlugins() : base("Plugins", null)
        {
            Provider = () =>
            {
                var list = BGPluginsManager.List;
                if (list != null && list.plugins != null) return list.plugins;
                return new List<BGPluginsManager.PluginModel>();
            };
        }

        protected override void ItemUi(BGPluginsManager.PluginModel item, GUIStyle guiStyle, bool isCurrent)
        {
            base.ItemUi(item, guiStyle, isCurrent);
            if (!BGEditorUtility.EventIsRepaint) return;

            var installedVersion = BGPluginsManager.GetInstalled(item);
            if (installedVersion == null) return;

            var availableVersion = BGPluginsManager.GetAvailable(item);
            if (availableVersion.UpdateAvailable(installedVersion))
                //update available
                GUI.DrawTexture(IncludedIconRect, BGBinaryResources.BGUpdateAvailable.Texture);
            else
                //included
                GUI.DrawTexture(IncludedIconRect,GetIncludedTexture(isCurrent));
        }

        public static Texture GetIncludedTexture(bool isCurrent) => isCurrent ? BGBinaryResources.BGIncludedSelected.Texture : BGBinaryResources.BGIncluded.Texture;
        public static Rect IncludedIconRect
        {
            get
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                var position = new Rect
                {
                    x = lastRect.max.x - BGEditorUtility.MinRowHeight,
                    y = lastRect.y,
                    width = BGEditorUtility.MinRowHeight,
                    height = lastRect.height
                };
                position = BGEditorUtility.AddPadding(position, 2);
                return position;
            }
        }
    }
}