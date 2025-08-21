/*
<copyright file="BGListViewAddons.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewAddons : BGListViewWithView
    {
        private static readonly Dictionary<string, Type> Name2Type = new Dictionary<string, Type>();

        private bool rebuildRequested = true;

        public BGListViewAddons() : base("Addons", null)
        {
        }

        public void Rebuild()
        {
            rebuildRequested = false;
            var list = new List<ListItemWithView>();
            Name2Type.Clear();
            foreach (var type in BGAddon.AddonTypes)
            {
                var name = BGAttribute.GetName(type);
                list.Add(new ListItemWithView(name, BGAddonManagerA.GetManager(type).GetView()));
                Name2Type[name] = type;
            }

            Provider = () => list;
        }

        public override void Gui()
        {
            if (rebuildRequested) Rebuild();
            base.Gui();
        }

        protected override void ItemUi(ListItemWithView item, GUIStyle guiStyle, bool isCurrent)
        {
            GUILayout.Label(item.Name, guiStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
            if (!BGEditorUtility.EventIsRepaint) return;

            var included = BGRepo.I.Addons.Has(Name2Type[item.Name]);
            if (!included) return;

            //included
            GUI.DrawTexture(BGListViewPlugins.IncludedIconRect, BGListViewPlugins.GetIncludedTexture(isCurrent));
        }
    }
}