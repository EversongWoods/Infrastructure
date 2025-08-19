/*
<copyright file="BGEntityNavigation.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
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
        }

        private static readonly BGEditorUtility.EditorFloatingEffect effect = new BGEditorUtility.EditorFloatingEffect(null, "", .8f);
        private static EffectOrigin effectOrigin;

        private const int Max = 10;
        private static readonly List<BGEntityPointer> backQueue = new List<BGEntityPointer>();
        private static readonly List<BGEntityPointer> forwardQueue = new List<BGEntityPointer>();
        private static bool refreshGui;

        public static bool IgnoreNavigation { get; set; }

        public static void Navigate(BGMetaEntity meta, BGEntity entity, EffectOrigin origin, BGEntity owner = null)
        {
            try
            {
                if (!BGRepoWindow.Active) throw new Exception("BGDatabase window is not opened");
                var tabbedView = BGRepoWindow.Instance.TabbedView;
                if (tabbedView.SelectedTab != 0) tabbedView.SelectedTab = 0;
                var databaseSplitPane = (BGSplitPaneDatabase)tabbedView.Views[0];
                databaseSplitPane.Select(meta, entity, owner);
            }
            catch (Exception e)
            {
                StartEffect("Can not navigate: " + (string.IsNullOrEmpty(e.Message) ? "unknown error" : e.Message), origin);
            }

            BGRepoWindow.RepaintInstance();
        }

        public static void AddBack(BGId metaId, BGId entityId) => AddBack(new BGEntityPointer(metaId, entityId));

        private static void AddBack(BGEntityPointer pointer)
        {
            if (BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity && pointer.EntityId.IsEmpty) return;
            if (backQueue.Count > 0 && Equals(backQueue[backQueue.Count - 1].MetaId, pointer.MetaId)) return;

            if (backQueue.Count >= Max) backQueue.RemoveAt(0);
            backQueue.Add(pointer);
        }

        public static void AddForward(BGId metaId, BGId entityId) => AddForward(new BGEntityPointer(metaId, entityId));

        private static void AddForward(BGEntityPointer pointer)
        {
            if (BGEditorPrefs.IgnoreNavigationHistoryWithoutEntity && pointer.EntityId.IsEmpty) return;
            if (forwardQueue.Count > 0 && Equals(forwardQueue[0].MetaId, pointer.MetaId)) return;

            if (forwardQueue.Count >= Max) forwardQueue.RemoveAt(0);
            forwardQueue.Insert(0, pointer);
        }

        public static void ClearForward() => forwardQueue.Clear();

        private static void NavigateClean(BGEntityPointer target)
        {
            IgnoreNavigation = true;
            try
            {
                Navigate(target.GetMeta(), target.GetEntity(), EffectOrigin.Buttons, target is BGEntityNestedPointer nestedPointer ? nestedPointer.GetOwner() : null);
            }
            finally
            {
                IgnoreNavigation = false;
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
                if (GUILayout.Button(new GUIContent("", backQueue.Count > 0 ? GetToolTip(backQueue[backQueue.Count - 1], true) : ""),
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
                if (GUILayout.Button(new GUIContent("", forwardQueue.Count > 0 ? GetToolTip(forwardQueue[0], false) : ""),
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
            if (table is BGTableNested nestedTable && table.LastEditRequestEntityId.IsEmpty) AddForward(new BGEntityNestedPointer(table.Meta.Id, nestedTable.Owner.Id));
            else AddForward(table.Meta.Id, table.LastEditRequestEntityId);
        }
        public static void AddBack(BGTableEntities table)
        {
            if (table is BGTableNested nestedTable && table.LastEditRequestEntityId.IsEmpty) AddBack(new BGEntityNestedPointer(table.Meta.Id, nestedTable.Owner.Id));
            else AddBack(table.Meta.Id, table.LastEditRequestEntityId);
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

        private static string GetToolTip(BGEntityPointer lastTarget, bool back)
        {
            var tooltip = "";
            var meta = lastTarget.GetMeta();
            if (meta != null)
            {
                tooltip = (back ? "Back" : "Forward") + " to " + meta.Name;
                var entity = lastTarget.GetEntity();
                if (entity != null) tooltip += '.' + BGEditorUtility.GetEntityName(entity);
            }

            return tooltip;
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
            else Navigate(targetMeta, null, origin);

            return true;
        }

        public static bool OnNavigationButtonPressed(BGEntity targetEntity, EffectOrigin origin)
        {
            if (BGEditorPrefs.DisableRightClickNavigation) return false;
            if (Event.current.button != 1) return false;
            if (targetEntity == null) StartEffect("Can not navigate: value is not set", origin);
            else Navigate(targetEntity.Meta, targetEntity, origin);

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

        private class BGEntityNestedPointer : BGEntityPointer
        {
            public readonly BGId ownerId;

            public BGEntityNestedPointer(BGId metaId, BGId ownerId) : base(metaId, BGId.Empty)
            {
                this.ownerId = ownerId;
            }

            public BGEntity GetOwner() => ((BGMetaNested)GetMeta()).Owner.GetEntity(ownerId);
        }
    }
}