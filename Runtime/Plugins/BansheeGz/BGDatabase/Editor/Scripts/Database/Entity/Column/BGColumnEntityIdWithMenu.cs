/*
<copyright file="BGColumnEntityIdWithMenu.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColumnEntityIdWithMenu : BGTableView<BGEntity>.ColumnIdWithMenu
    {
        public event Action DataChanged;

        private readonly MenuOption[] menuOptions;
        private readonly BGTableEntities table;
        private readonly bool supportDuplication;
        private readonly Action updateData;
        private GUIContent copyContent;
        private BGId copiedEntityId;

        public BGColumnEntityIdWithMenu(BGTableEntities table, BGMetaEntity meta, MenuOption[] menuOptions, bool supportDuplication) : base(meta, table.Window)
        {
            this.table = table;
            this.menuOptions = menuOptions;
            this.supportDuplication = supportDuplication;
        }

        protected override void AddMenuItems(BGId val, Vector2 mousePos, GenericMenu menu)
        {
            var entity = Meta[val];
            if (entity == null) return;

            menu.AddItem(new GUIContent("Edit in popup form"), false, data => BGEntityEditWindow.OpenWindow(entity), null);
            menu.AddSeparator("");

            if (!Meta.IsManagingItsOwnEntities)
            {
                //======================================= insert
                menu.AddItem(new GUIContent("Insert before"), false, data =>
                {
                    var newEntity = Meta.NewEntity();
                    Meta.MoveEntities(newEntity.Index, entity.Index, 1);
                    table.LastEditRequestEntityId = newEntity.Id;
                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);
                menu.AddItem(new GUIContent("Insert after"), false, data =>
                {
                    var newEntity = Meta.NewEntity();
                    if (entity.Index != Meta.CountEntities - 2) Meta.MoveEntities(newEntity.Index, entity.Index + 1, 1);
                    table.LastEditRequestEntityId = newEntity.Id;
                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);
            }

            //======================================= move rows
            menu.AddSeparator("");

            if (entity.Index > 0)
                menu.AddItem(new GUIContent("Move 1 row up"), false, data =>
                {
                    Meta.SwapEntities(entity.Index, entity.Index - 1);
                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);
            else menu.AddDisabledItem(new GUIContent("Move 1 row up"));

            if (entity.Index < Meta.CountEntities - 1)
                menu.AddItem(new GUIContent("Move 1 row down"), false, data =>
                {
                    Meta.SwapEntities(entity.Index, entity.Index + 1);
                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);
            else menu.AddDisabledItem(new GUIContent("Move 1 row down"));

            menu.AddItem(new GUIContent("Move to row # ‎"), false, data =>
            {
                var newRow = 0;
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Move entity", 300, 100, popup =>
                {
                    transferFocus.Start();
                    newRow = EditorGUILayout.IntField("Move to row #(0-" + (Meta.CountEntities - 1) + ")", newRow, BGStyle.Editor_textField);
                    transferFocus.End();
                    if (!BGEditorUtility.Button("Move", 100)) return;

                    popup.CloseIf(newRow == entity.Index, "Entity already at position # $", newRow);
                    popup.CloseIf(newRow < 0 || newRow >= Meta.CountEntities, "Invalid row number- it should be in range (0,$)", Meta.CountEntities - 1);

                    Meta.MoveEntities(entity.Index, newRow, 1);
                    RemoveHotControlRequest = true;
                    FireUpdate();
                    popup.Close();
                }, null, () => mousePos);
            }, null);

            menu.AddItem(new GUIContent("Swap with row # ‎"), false, data =>
            {
                var newRow = 0;
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Swap entities", 300, 100, popup =>
                {
                    transferFocus.Start();
                    newRow = EditorGUILayout.IntField("Swap with row #(0-" + (entity.Meta.CountEntities - 1) + ")", newRow, BGStyle.Editor_textField);
                    transferFocus.End();
                    if (!BGEditorUtility.Button("Swap", 100)) return;

                    popup.CloseIf(newRow == entity.Index, "Entity already at position # $", newRow);
                    popup.CloseIf(newRow < 0 || newRow >= Meta.CountEntities, "Invalid row number- it should be in range (0,$)", Meta.CountEntities - 1);

                    Meta.SwapEntities(entity.Index, newRow);
                    RemoveHotControlRequest = true;
                    FireUpdate();
                    popup.Close();
                }, null, () => mousePos);
            }, null);

            //====================================== Copy
            if (supportDuplication)
            {
                menu.AddSeparator("");
                menu.AddItem(new GUIContent("Copy row"), false, data => { copiedEntityId = val; }, null);

                menu.AddItem(new GUIContent("Paste row"), false, data =>
                {
                    BGEditorUtility.ExitIf(copiedEntityId.IsEmpty, "Please copy row first");
                    var toCopy = Meta[copiedEntityId];
                    BGEditorUtility.ExitIf(toCopy == null, "Can not find copied entity");

                    var index = entity.Index + 1;
                    var copy = toCopy.Duplicate();
                    if (index < Meta.CountEntities - 1) Meta.MoveEntities(copy.Index, index, 1);

                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);

                menu.AddItem(new GUIContent("Duplicate row"), false, data =>
                {
                    var copy = entity.Duplicate();
                    //move newly inserted row just right after initial row
                    if (entity.Index != Meta.CountEntities - 2) Meta.MoveEntities(copy.Index, entity.Index + 1, 1);
                    table.LastEditRequestEntityId = copy.Id;
                    RemoveHotControlRequest = true;
                    FireUpdate();
                }, null);
            }

            //====================================== Components
            //add generic component and assign id
            menu.AddSeparator("");

            //add BGEntityGo
            var selectedObjects = Selection.gameObjects;
            var selected = selectedObjects?.Length ?? 0;
            AddForSelected(menu, selected, "add BGEntityGo component to selected game objects (if not added) and assign row id", go =>
            {
                var entityGo = go.GetComponent<BGEntityGo>();
                if (entityGo != null)
                {
                    if (entityGo.GetType() != typeof(BGEntityGo))
                    {
                        Debug.Log($"Can not add BGEntityGo component to GameObject={go.name} because other database component " +
                                  $"with different type={entityGo.GetType()} already attached");
                        return;
                    }
                }
                else entityGo = Undo.AddComponent<BGEntityGo>(go);

                entityGo.Entity = entity;
                EditorUtility.SetDirty(go);
            });


            //add field binder
            AddForSelected(menu, selected, "add BGDataBinderFieldGo to selected game objects (if not added) and assign row id", go =>
            {
                var binder = go.GetComponent<BGDataBinderFieldGo>();
                if (binder == null) binder = Undo.AddComponent<BGDataBinderFieldGo>(go);
                binder.Meta = Meta;
                binder.Entity = entity;
                // BGPrivate.SetField(binder, "metaIdString", Meta.Id.ToString());
                // BGPrivate.SetField(binder, "entityIdString", entity.Id.ToString());
                EditorUtility.SetDirty(go);
            });

            //add component from CodeGen
            var codeGenModel = BGSettingsEditor.Model.CodeGenMonoBehaviorClasses;
            var className = (string.IsNullOrEmpty(codeGenModel.ClassesNamePrefix) ? "" : codeGenModel.ClassesNamePrefix) + Meta.Name;
            var classNameWithPackage = (string.IsNullOrEmpty(codeGenModel.Package) ? "" : codeGenModel.Package + ".") + className;
            var type = BGUtil.GetType(classNameWithPackage);
            if (type != null && typeof(BGEntityGo).IsAssignableFrom(type))
            {
                menu.AddSeparator("");
                AddForSelected(menu, selected, $" add {type.Name} (from CodeGen) to selected game objects (if not added) and assign row id", go =>
                {
                    var entityGo = go.GetComponent(type) as BGEntityGo;
                    if (entityGo == null) entityGo = (BGEntityGo)Undo.AddComponent(go, type);
                    entityGo.Entity = entity;
                    EditorUtility.SetDirty(go);
                });
            }


            if (menuOptions != null && menuOptions.Length > 0)
            {
                menu.AddSeparator("");
                foreach (var option in menuOptions)
                    menu.AddItem(option.Content, false, data => { option.Action(val); }, null);
            }

            //add user extensions
            BGEditorUtility.AddMenuItems<BGMenuItemEntity, BGEntity>(menu, true, entity);
        }

        private void AddForSelected(GenericMenu menu, int selected, string message, Action<GameObject> action)
        {
            if (selected == 0) menu.AddDisabledItem(new GUIContent($"[0] selected: {message}"));
            else
                menu.AddItem(new GUIContent($"[{selected}] selected: {message}"), false, data =>
                {
                    var selectedGO = new List<GameObject>();
                    BGTableEntities.ForEachSelectedObject(go => selectedGO.Add(go));
                    Undo.RecordObjects(selectedGO.ToArray(), "before modification");
                    BGTableEntities.ForEachSelectedObject(action);
                }, null);
        }

        private void FireUpdate() => DataChanged?.Invoke();


        protected override string Tooltip => "1) Click to copy id\n2) Click+drag to entity button to assign entity";

        private BGId activeEntityId;
        private bool dragging;

        protected override bool ShowButton(Rect buttonRect, GUIContent buttonContent, BGMetaEntity metaEntity, BGId entityId, BGFieldViewContext fieldViewContext)
        {
            var contains = buttonRect.Contains(Event.current.mousePosition);

            // var last = fieldViewContext.Last;
            // var buttonStyle = last ? BGStyle.CellEntityId : BGStyle.CellEntityId;
            var buttonStyle = BGStyle.CellEntityId;
            if (activeEntityId == entityId && contains)
                buttonStyle = new GUIStyle(buttonStyle)
                {
                    normal =
                    {
                        background = buttonStyle.active.background,
                        textColor = buttonStyle.active.textColor
                    }
                };

            GUI.Label(buttonRect, buttonContent, buttonStyle);


            var pressed = false;
            if (activeEntityId.IsEmpty)
            {
                if (contains && Event.current.type == EventType.MouseDown)
                {
                    activeEntityId = entityId;
                    GUIUtility.ExitGUI();
                }
            }
            else
            {
                if (entityId == activeEntityId)
                    switch (Event.current.type)
                    {
                        case EventType.DragExited:
                        case EventType.DragPerform:
                        {
                            activeEntityId = BGId.Empty;
                            dragging = false;
                            GUIUtility.ExitGUI();
                            break;
                        }
                        case EventType.MouseDrag:
                            if (contains && activeEntityId == entityId)
                                if (!dragging)
                                {
                                    //drag start
                                    dragging = true;
                                    BGEntityDragNDrop.StartDrag(metaEntity.GetEntity(entityId));
                                }

                            break;
                        case EventType.MouseUp:
                        {
                            if (contains) pressed = true;

                            activeEntityId = BGId.Empty;
                            dragging = false;
                            break;
                        }
                    }
            }

            return pressed;
        }


        private static void Copy(BGEntity @from, BGEntity to, Predicate<BGField> cancelCopy = null)
        {
            @from.Meta.ForEachField(field =>
            {
                if (cancelCopy != null && cancelCopy(field)) return;
                switch (field)
                {
                    case BGFieldNested nested:
                    {
                        var value = nested[@from.Index];
                        if (!BGUtil.IsEmpty(value))
                            foreach (var entity in value)
                            {
                                var metaNested = (BGMetaNestedContract)nested.NestedMeta;
                                var nestedCopy = metaNested.NewEntity(to);
                                Copy(entity, nestedCopy, f => f.Equals(metaNested.OwnerRelation));
                            }

                        break;
                    }
                    case BGFieldEntityName _:
                        to.Name = BGEditorUtility.GenerateEntityName(@from.Meta, @from.Name);
                        break;
                    default:
                        field.CopyValue(field, @from.Id, @from.Index, to.Id);
                        break;
                }
            });
        }

        public class MenuOption
        {
            public readonly GUIContent Content;
            public readonly Action<BGId> Action;

            public MenuOption(GUIContent content, Action<BGId> action)
            {
                Content = content;
                Action = action;
            }
        }
    }
}