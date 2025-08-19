/*
<copyright file="BGTreeViewMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTreeViewMeta : BGTreeView<BGMetaObject>
    {
        private static readonly List<BGMetaObject> TempList = new List<BGMetaObject>();

        private readonly TreeConfig config;

        public BGTreeViewMeta(TreeConfig config) : base("Metas")
        {
            this.config = config ?? new TreeConfig();
            Rebuild();
        }

        public void Rebuild()
        {
            if (!BGRepo.Ok) return;

            Roots.Clear();

            TempList.Clear();
            BGRepo.I.ForEachMeta(meta => TempList.Add(meta), config.metaFilter);
            if (config.IncludeViews) BGRepo.I.ForEachView(view => TempList.Add(view));
            TempList.Sort((meta1, meta2) => string.Compare(meta1.Name, meta2.Name, StringComparison.Ordinal));
            foreach (var meta in TempList) Roots.Add(new BGTreeNode<BGMetaObject>(this, meta));
            TempList.Clear();
            
            if (config.IncludeFields) ForEachRoot(node => ((BGMetaEntity)node.Model).ForEachField(field => new BGTreeNode<BGMetaObject>(this, field) { Parent = node }, config.fieldFilter));
            BGMetaManagerA.ForEachManager(manager => manager.PostProcess(this));
        }

        protected override void ItemUi(BGMetaObject meta, GUIStyle style, bool isCurrent)
        {
            GUILayout.Label(meta.Name, style);
            switch (meta)
            {
                case BGMetaEntity metaTyped:
                    BGListViewMeta.DrawMetaType(metaTyped, isCurrent);
                    break;
                case BGMetaView _:
                    BGListViewMeta.DrawMetaType("VIEW", isCurrent);
                    break;
            }
        }

        public class TreeConfig
        {
            public bool IncludeFields;
            public Predicate<BGField> fieldFilter;
            public Predicate<BGMetaEntity> metaFilter;
            public bool IncludeViews;
        }
    }
}