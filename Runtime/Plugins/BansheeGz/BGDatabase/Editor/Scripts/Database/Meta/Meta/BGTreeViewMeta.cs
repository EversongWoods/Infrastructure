/*
<copyright file="BGTreeViewMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        private readonly GUILayoutOption[] itemOptions = { GUILayout.Height(BGEditorUtility.MinRowHeight) };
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
            if (BGSettingsEditor.Model.MetasOrder == BGSettingsEditorModel.MetaOrderEnum.Alphabetical)
                TempList.Sort((meta1, meta2) => string.Compare(meta1.Name, meta2.Name, StringComparison.Ordinal));
            foreach (var meta in TempList) Roots.Add(new BGTreeNode<BGMetaObject>(this, meta));
            TempList.Clear();

            if (config.IncludeFields)
                ForEachRoot(node =>
                    ((BGMetaEntity)node.Model).ForEachField(field => new BGTreeNode<BGMetaObject>(this, field) { Parent = node }, config.fieldFilter));
            BGMetaManagerA.ForEachManager(manager => manager.PostProcess(this));
        }

        protected override void ItemUi(BGMetaObject meta, GUIStyle style, bool isCurrent)
        {
            GUILayout.Label(meta.Name, style, itemOptions);
            if (BGEditorUtility.EventIsRepaint)
            {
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
            else
            {
                if (config.KeysNavigationSelect!=null)
                {
                    var @event = Event.current;
                    if (Selected != null && @event.type == EventType.KeyDown && GUIUtility.keyboardControl == 0 &&  !(@event.control || @event.shift || @event.alt))
                    {
                        switch (@event.keyCode)
                        {
                            case KeyCode.UpArrow:
                                MoveUp();
                                break;
                            case KeyCode.DownArrow:
                                MoveDown();
                                break;
                            case KeyCode.LeftArrow:
                                Collapse();
                                break;
                            case KeyCode.RightArrow:
                                Expand();
                                break;
                        }
                    }
                }
            }
        }

        private void Collapse()
        {
            var node = Find(o => o == Selected);
            if (node!=null && !node.Collapsed && node.HasChildren)
            {
                node.Collapsed = true;
                BGEditorUtility.ExitGui();
            }
        }

        private void Expand()
        {
            var node = Find(o => o == Selected);
            if (node!=null && node.Collapsed && node.HasChildren)
            {
                node.Collapsed = false;
                BGEditorUtility.ExitGui();
            }
        }

        private void MoveUp()
        {
            var node = Find(o => o == Selected);
            if (node == null) return;
            var list = node.Parent == null ? Roots : node.Parent.Children;
            var index = list.FindIndex(n => n == node);
            if (index == -1) return;
            if (index == 0)
            {
                var targetNode = node.Parent ?? Roots[Roots.Count - 1];
                config.KeysNavigationSelect(targetNode.Model);
            }
            else
            {
                var targetNode = list[index - 1];
                var currentNode = targetNode;
                var tries = 0;
                while (!currentNode.Collapsed && currentNode.HasChildren && tries++<1000) currentNode = currentNode.Children[currentNode.Children.Count - 1];
                config.KeysNavigationSelect(currentNode.Model);
            }
        }

        private void MoveDown()
        {
            var node = Find(o => o == Selected);
            if (node == null) return;
            var list = node.Parent == null ? Roots : node.Parent.Children;
            var index = list.FindIndex(n => n == node);
            if (index == -1) return;

            if (!node.Collapsed && node.HasChildren) config.KeysNavigationSelect(node.Children[0].Model);
            else
            {
                if (index < list.Count - 1) config.KeysNavigationSelect(list[index + 1].Model);
                else
                {
                    BGTreeNode<BGMetaObject> targetNode = null;
                    var currentNode = node;
                    var tries = 0;
                    while (currentNode.Parent != null && tries++<1000)
                    {
                        var pos= currentNode.Parent.Children.FindIndex(n => n == currentNode);
                        if (pos < currentNode.Parent.Children.Count - 1)
                        {
                            targetNode = currentNode.Parent.Children[pos+1];
                            break;
                        }
                        currentNode = currentNode.Parent;
                    }
                    if(targetNode != null) config.KeysNavigationSelect(targetNode.Model);
                    else
                    {
                        var pos = Roots.FindIndex(n => n == currentNode);
                        if (pos != -1) config.KeysNavigationSelect( pos == Roots.Count - 1 ? Roots[0].Model : Roots[pos + 1].Model);
                    }
                }
            }
        }

        public class TreeConfig
        {
            public bool IncludeFields;
            public Predicate<BGField> fieldFilter;
            public Predicate<BGMetaEntity> metaFilter;
            public bool IncludeViews;
            public Action<BGMetaObject> KeysNavigationSelect;
        }
    }
}