/*
<copyright file="BGEntityNavigation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEntityNavigation
    {
        public enum EffectOrigin
        {
            Buttons,
            TableRelation,
            Inspector,
            RefField
        }

        private static readonly BGEditorUtility.EditorFloatingEffect effect = new BGEditorUtility.EditorFloatingEffect(null, "", .8f);
        private static EffectOrigin effectOrigin;

        private const int Max = 10;
        private static readonly List<RowPointer> backQueue = new List<RowPointer>();
        private static readonly List<RowPointer> forwardQueue = new List<RowPointer>();
        private static bool refreshGui;

        public static bool IgnoreNavigation { get; set; }

        public static void Navigate(RowPointer pointer, EffectOrigin origin)
        {
            try
            {
                if (!BGRepoWindow.Active) throw new Exception("BGDatabase window is not opened");
                var tabbedView = BGRepoWindow.Instance.TabbedView;
                if (tabbedView.SelectedTab != 0) tabbedView.SelectedTab = 0;
                var databaseSplitPane = tabbedView.PaneDatabase;
                databaseSplitPane.Select(pointer);
            }
            catch (Exception e)
            {
                StartEffect("Can not navigate: " + (string.IsNullOrEmpty(e.Message) ? "unknown error" : e.Message), origin);
            }

            BGRepoWindow.RepaintInstance();
        }

        public static void AddBack(BGId metaId, BGId entityId) => AddBack(new RowPointer(metaId, entityId));

        public static void AddBack(RowPointer pointer)
        {
            if (BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity && pointer.EntityId.IsEmpty) return;
            if (backQueue.Count > 0 && backQueue[backQueue.Count - 1].Compatible(pointer)) return;

            if (backQueue.Count >= Max) backQueue.RemoveAt(0);
            backQueue.Add(pointer);
        }

        public static void AddForward(BGId metaId, BGId entityId) => AddForward(new RowPointer(metaId, entityId));

        public static void AddForward(RowPointer pointer)
        {
            if (BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity && pointer.EntityId.IsEmpty) return;
            if (forwardQueue.Count > 0 && forwardQueue[0].Compatible(pointer)) return;

            if (forwardQueue.Count >= Max) forwardQueue.RemoveAt(0);
            forwardQueue.Insert(0, pointer);
        }

        public static void ClearForward() => forwardQueue.Clear();

        private static void NavigateClean(RowPointer pointer) => DisableNavigation(true, () => Navigate(pointer, EffectOrigin.Buttons));

        public static void DisableNavigation(bool condition, Action action)
        {
            if (!condition) action();
            else
            {
                var oldValue = IgnoreNavigation;
                IgnoreNavigation = true;
                try
                {
                    action();
                }
                finally
                {
                    IgnoreNavigation = oldValue;
                }
            }
        }

        public static void Gui(BGTableEntities table)
        {
            if (BGEditorPrefs.DisableNavigationButtons) return;

            if (BGEditorUtility.EventIsRepaint && refreshGui)
            {
                refreshGui = false;
                GUIUtility.ExitGUI();
            }

            //back
            using (BGUsingEditor.DisableGUI(backQueue.Count == 0))
            {
                if (GUILayout.Button(new GUIContent("", backQueue.Count > 0 ? "Back to " + backQueue[backQueue.Count - 1].TargetToString() : ""),
                        BGStyle.NavBack, BGEditorUtility.GetOptions(24, 18)))
                {
                    AddForward(table);

                    if (backQueue.Count > 0)
                    {
                        var target = backQueue[backQueue.Count - 1];
                        backQueue.RemoveAt(backQueue.Count - 1);
                        NavigateClean(target);
                    }
                }

                if (GUILayout.Button("", BGStyle.NavMore, BGEditorUtility.GetOptions(8, 18)))
                {
                    var menu = new GenericMenu();
                    for (var i = backQueue.Count - 1; i >= 0; i--)
                    {
                        var index = i;
                        var pointer = backQueue[index];
                        menu.AddItem(GetName(pointer), false, () =>
                        {
                            for (var j = index + 1; j < backQueue.Count; j++) AddForward(backQueue[j]);
                            for (var j = backQueue.Count - 1; j >= index; j--) backQueue.RemoveAt(j);


                            AddForward(table);
                            NavigateClean(pointer);
                            refreshGui = true;
                        });
                    }

                    menu.ShowAsContext();
                }
            }

            //forward
            GUILayout.Space(1);
            using (BGUsingEditor.DisableGUI(forwardQueue.Count == 0))
            {
                if (GUILayout.Button(new GUIContent("", forwardQueue.Count > 0 ? "Forward to " + forwardQueue[0].TargetToString() : ""),
                        BGStyle.NavForward, BGEditorUtility.GetOptions(24, 18)))
                {
                    AddBack(table);
                    if (forwardQueue.Count > 0)
                    {
                        var target = forwardQueue[0];
                        forwardQueue.RemoveAt(0);
                        NavigateClean(target);
                    }
                }

                if (GUILayout.Button("", BGStyle.NavMore, BGEditorUtility.GetOptions(8, 18)))
                {
                    var menu = new GenericMenu();
                    for (var i = 0; i < forwardQueue.Count; i++)
                    {
                        var index = i;
                        var pointer = forwardQueue[index];
                        menu.AddItem(GetName(pointer), false, () =>
                        {
                            for (var j = 0; j < index; j++) AddBack(forwardQueue[j]);
                            for (var j = index; j >= 0; j--) forwardQueue.RemoveAt(j);


                            AddBack(table);
                            NavigateClean(pointer);

                            refreshGui = true;
                        });
                    }

                    menu.ShowAsContext();
                }
            }

            GUILayout.Space(1);
        }

        public static void AddForward(BGTableEntities table)
        {
            AddForward(table.CreatePointer());
            // if (table is BGTableNested nestedTable && table.LastEditRequestEntityId.IsEmpty) AddForward(new NestedPointer(table.Meta.Id, nestedTable.Owner.Id));
            // else AddForward(table.Meta.Id, table.LastEditRequestEntityId);
        }

        public static void AddBack(BGTableEntities table)
        {
            AddBack(table.CreatePointer());
            // if (table is BGTableNested nestedTable && table.LastEditRequestEntityId.IsEmpty) AddBack(new NestedPointer(table.Meta.Id, nestedTable.Owner.Id));
            // else AddBack(table.Meta.Id, table.LastEditRequestEntityId);
        }

        private static GUIContent GetName(BGEntityPointer pointer)
        {
            var text = "";
            var meta = pointer.GetMeta();
            if (meta != null) text += meta.Name;
            var entity = pointer.GetEntity();
            if (entity != null) text += '[' + BGEditorUtility.GetEntityName(entity) + "]";
            return new GUIContent(text.Length > 0 ? text : "Unknown pointer");
        }

        public static void ProcessEffect(EffectOrigin origin)
        {
            if (effectOrigin != origin) return;
            effect.Process();
        }

        public static bool OnNavigationButtonPressed(BGMetaEntity targetMeta, EffectOrigin origin)
        {
            if (BGEditorPrefs.DisableRightClickNavigation) return false;
            if (Event.current.button != 1) return false;
            if (targetMeta == null) StartEffect("Can not navigate: meta is not set", origin);
            else Navigate(new RowPointer(targetMeta.Id), origin);

            return true;
        }

        public static bool OnNavigationButtonPressed(BGEntity targetEntity, EffectOrigin origin)
        {
            if (BGEditorPrefs.DisableRightClickNavigation) return false;
            if (Event.current.button != 1) return false;
            if (targetEntity == null) StartEffect("Can not navigate: value is not set", origin);
            else Navigate(GetPointer(targetEntity), origin);

            return true;
        }

        private static void StartEffect(string message, EffectOrigin origin)
        {
            if (Event.current == null) return;
            effectOrigin = origin;
            effect.Window = EditorWindow.focusedWindow;
            effect.Message = message;
            effect.Start(Event.current.mousePosition);
        }

        public class RowPointer : BGEntityPointer
        {
            public RowPointer(BGId metaId) : base(metaId, BGId.Empty)
            {
            }

            public RowPointer(BGId metaId, BGId entityId) : base(metaId, entityId)
            {
            }

            public virtual bool Compatible(RowPointer pointer)
            {
                switch (pointer)
                {
                    case NestedPointer nestedPointer:
                    case ReverseRelationPointer reverseRelationPointer:
                        return false;
                    case RowPointer rowPointer: return MetaId == rowPointer.MetaId;
                    default: throw new ArgumentOutOfRangeException(nameof(pointer));
                }
            }

            public string TargetToString()
            {
                var result = "";
                var meta = GetMeta();
                if (meta != null)
                {
                    result = meta.Name;
                    // if (!meta.LazyLoadingEnabledAndNotLoadedYet)
                    // {
                        var entity = GetEntity();
                        if (entity != null) result += '.' + BGEditorUtility.GetEntityName(entity);
                    // }
                }

                return result;
            }
        }

        public class NestedPointer : RowPointer
        {
            public readonly BGId ownerId;
            public NestedPointer(BGId metaId, BGId ownerId) : base(metaId) => this.ownerId = ownerId;
            public BGEntity GetOwner() => ((BGMetaNestedContract)GetMeta()).Owner.GetEntity(ownerId);

            public override bool Compatible(RowPointer pointer)
            {
                switch (pointer)
                {
                    case NestedPointer nestedPointer:
                        return MetaId == nestedPointer.MetaId && nestedPointer.ownerId == ownerId;
                    case ReverseRelationPointer reverseRelationPointer:
                    case RowPointer rowPointer:
                        return false;
                    default: throw new ArgumentOutOfRangeException(nameof(pointer));
                }
            }
        }

        public class ReverseRelationPointer : RowPointer
        {
            public readonly BGId topMetaId;
            public readonly BGId ownerMetaId;
            public readonly BGId relationId;
            public readonly BGId ownerEntityId;

            public ReverseRelationPointer(BGId topMetaId, BGId metaId, BGId entityId, BGId ownerMetaId, BGId relationId, BGId ownerEntityId) : base(metaId, entityId)
            {
                this.topMetaId = topMetaId;
                this.ownerMetaId = ownerMetaId;
                this.relationId = relationId;
                this.ownerEntityId = ownerEntityId;
            }

            public override bool Compatible(RowPointer pointer)
            {
                switch (pointer)
                {
                    case ReverseRelationPointer reverseRelationPointer:
                        return MetaId == reverseRelationPointer.MetaId && ownerEntityId == reverseRelationPointer.ownerEntityId;
                    case NestedPointer nestedPointer:
                    case RowPointer rowPointer:
                        return false;
                    default: throw new ArgumentOutOfRangeException(nameof(pointer));
                }
            }
        }

        public static RowPointer GetPointer(BGEntity entity)
        {
            if (entity.Meta is BGMetaNestedContract nested)
            {
                var owner = nested.OwnerRelation[entity.Index];
                return new NestedPointer(entity.Meta.Id, owner?.Id ?? BGId.Empty);
            }

            return new RowPointer(entity.MetaId, entity.Id);
        }
    }
}