/*
<copyright file="BGFieldManagerReferenceListMV.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerReferenceListMV : BGFieldManagerA
    {
        private const int PopupWidth = 340;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldReferenceListMV)field;

            var storedValue = typedField.GetStoredValue(entity.Index);
            var value = typedField[entity.Index];

            var idsCount = storedValue?.Count ?? 0;
            var componentsCount = value?.Count ?? 0;

            var button = GUILayout.Button($"[{idsCount}/{componentsCount}]", fieldContext.Last ? BGStyle.CellButton : BGStyle.CellButtonLB, fieldContext.Options);

            //drag
            BGEditorUtility.DragAreaMulti<GameObject>(GUILayoutUtility.GetLastRect(), goList =>
            {
                var list = typedField.GetStoredValue(entity.Index) ?? new List<BGId>();
                foreach (var go in goList)
                {
                    var idComponents = go.GetComponents<BGWithId>();
                    if (idComponents == null || idComponents.Length == 0)
                    {
                        var withId = (BGWithId)Undo.AddComponent(go, typeof(BGWithId));
                        withId.Id = BGId.NewId;
                        if (!list.Contains(withId.Id)) list.Add(withId.Id);
                    }
                    else
                    {
                        var id = idComponents[0].Id;
                        if (!list.Contains(id)) list.Add(id);
                    }
                }

                SetValue(entity, typedField, list);
            });

            if (!button) return;

            var wizard = new Wizard(typedField, entity);
            BGPopup.Popup("IDs", PopupWidth, 300, popup => wizard.Gui(popup));
        }

        private static void SetValue(BGEntity entity, BGFieldReferenceListMV typedField, List<BGId> list)
        {
            typedField.SetStoredValue(entity.Index, list);
            typedField.FireValueChanged(entity);
        }

        private class Wizard
        {
            public static BGPopup Window;

            public readonly BGFieldReferenceListMV field;
            public readonly BGEntity entity;
            private readonly IdsTable table;

            private GameObjectsList list;
            private string newId;
            private string error;
            private BGWizardTransition transition;

            private bool showDetails;

            public Wizard(BGFieldReferenceListMV field, BGEntity entity)
            {
                this.field = field;
                this.entity = entity;
                table = new IdsTable(this);
            }

            public void Gui(BGPopup popup)
            {
                Window = popup;

                if (transition != null)
                {
                    transition.Gui();
                    if (transition.Ended && BGEditorUtility.EventIsRepaint)
                    {
                        transition = null;
                        BGEditorUtility.ExitGui();
                    }
                }
                else
                {
                    if (showDetails) Details();
                    else Table();
                }
            }

            public void GoTable()
            {
                showDetails = false;
                transition = new BGWizardTransition(Table, Details, true, () => PopupWidth, Window);
            }

            public void GoDetails(BGId id)
            {
                list = new GameObjectsList(id);
                showDetails = true;
                transition = new BGWizardTransition(Table, Details, false, () => PopupWidth, Window);
            }

            private void Table()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    newId = EditorGUILayout.TextField(newId, BGStyle.Editor_textField);
                    if (!GUILayout.Button("Add", BGStyle.Button, GUILayout.Width(40))) return;
                    error = null;
                    if (!BGId.TryParse(newId, out var id)) error = "Can not parse ID";
                    else
                    {
                        var stored = field.GetStoredValue(entity.Index) ?? new List<BGId>();
                        if (!stored.Find(id1 => id1 == id).IsEmpty) error = "ID already added";
                        else
                        {
                            stored.Add(id);
                            SetValue(entity, field, stored);
                            table.ReBuild();
                        }
                    }
                });
                if (error != null) GUILayout.Label(error, BGStyle.Attention);
                table.Gui();
            }

            private void Details()
            {
                if (GUILayout.Button("<< Back", BGStyle.Button)) GoTable();
                list.Gui();
            }
        }

        private class GameObjectsList : BGListView<BGWithId>
        {
            public GameObjectsList(BGId id) : base("Game Objects", () => BGWithId.GetAll(id))
            {
            }

            protected override void ItemUi(BGWithId item, GUIStyle guiStyle, bool isCurrent)
            {
                if (!GUILayout.Button(new GUIContent(item.gameObject.name, "Click to ping the object in Hierarchy window" ), 
                        BGStyle.CellButton, GUILayout.Height(BGEditorUtility.MinRowHeight))) return;
                EditorGUIUtility.PingObject(item.gameObject);
            }
        }

        private class IdsTable : BGTableView<BGIdValue>
        {
            private readonly BGFieldReferenceListMV field;
            private readonly int index;
            private static BGEditorUtility.EditorFloatingEffect effect;
            private static readonly GUIContent guiContent = new GUIContent("Ping", "Ping the first component");

            public IdsTable(Wizard wizard) : base("IDs and components", null)
            {
                field = wizard.field;
                index = wizard.entity.Index;
                UseScrollView = true;
                ReBuild();

                Add(new IdColumn());
                Add(new Column("Ping")
                {
                    Gui = (value, context) =>
                    {
                        using (BGUsingEditor.DisableGUI(value.components == 0))
                        {
                            if (GUILayout.Button(guiContent, BGStyle.CellButton, context.Options))
                            {
                                var firstComponent = BGWithId.Get(value.id);
                                if (firstComponent != null) EditorGUIUtility.PingObject(firstComponent.gameObject);
                            }
                        }
                    },
                    Tooltip = () => "Ping the first GameObject",
                    GetWidth = () => 40
                });

                Add(new Column("N")
                {
                    Gui = (value, context) =>
                    {
                        using (BGUsingEditor.DisableGUI(value.components==0))
                        {
                            if (!GUILayout.Button(new GUIContent("" + value.components + (value.components > 0 ? ">" : ""), 
                                "Click to review GameObjects with current ID"), BGStyle.CellButtonLB, context.Options)) return;
                        }
                        wizard.GoDetails(value.id);
                    },
                    Tooltip = () => "Number of currently loaded components with this ID",
                    GetWidth = () => 40
                });
                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, value => "", value =>
                {
                    var storedValue = field.GetStoredValue(index);
                    storedValue?.RemoveAll(id => id == value.id);
                    SetValue(field.Meta.GetEntity(index), field, storedValue?.Count == 0 ? null : storedValue);
                    ReBuild();
                })
                {
                    Tooltip = () => "Delete ID",
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
            }

            public override void Gui()
            {
                base.Gui();
                effect?.Process();
            }

            public void ReBuild()
            {
                var storedValue = field.GetStoredValue(index);
                var list = new List<BGIdValue>();
                if (storedValue != null)
                {
                    foreach (var id in storedValue)
                    {
                        var components = BGWithId.GetAll(id);
                        list.Add(new BGIdValue(id, components?.Count ?? 0));
                    }
                }

                Provider = () => list;
            }

            private class IdColumn : Column
            {
                private static readonly GUIContent guiContent = new GUIContent("C", "Copy ID to clipboard");

                public IdColumn() : base("ID")
                {
                    GetWidth = () => 220;
                    UseGuiMethod = true;
                }

                public override void OnGui(BGIdValue row, BGFieldViewContext context)
                {
                    var buttonWidth = 25;
                    GUILayout.Label(row.id.ToString(), BGStyle.CellLB, BGEditorUtility.GetOptions(context.Width - buttonWidth, context.Height));

                    if (!GUILayout.Button(guiContent, BGStyle.CellButton, BGEditorUtility.GetOptions(buttonWidth, context.Height))) return;

                    BGEditorUtility.CopyToClipboard(row.id.ToString());
                    effect = new BGEditorUtility.EditorFloatingEffect(Wizard.Window, "Id is copied!");
                    effect.OnFinish += () => effect = null;
                    effect.Start(Event.current.mousePosition);
                }
            }
        }

        private class BGIdValue
        {
            public readonly BGId id;
            public readonly int components;

            public BGIdValue(BGId id, int components)
            {
                this.id = id;
                this.components = components;
            }
        }
    }
}