/*
<copyright file="BGBindersTableField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGBindersTableField : BGBindersTable<BGDBField>
    {
        public BGBindersTableField(BGDataBinderBatchGo binder) : base("Field binders", binder, () => binder.FieldBinders ?? new List<BGDBField>())
        {
        }


        protected override Type GetValueType(BGDBField binder) => binder.FieldType;

        protected override void ShowResult(BGDBField item, float totalWidth)
        {
            var itemValueToBind = item.ValueToBind;
            var text = itemValueToBind == null ? "[null]" : itemValueToBind.ToString();
            if (text.IndexOf('\n') != -1) GUILayout.TextArea(text, BGStyle.Editor_textArea, GUILayout.Width(totalWidth));
            else GUILayout.Label(text, BGStyle.Editor_textField, BGEditorUtility.GetOptions(totalWidth, BGEditorUtility.MinRowHeight));
        }

        protected override void AddColumnsInternal(float availableSpace)
        {
            var repo = BGRepo.I;

            var widthRatio = availableSpace / 3;

            //Meta
            columns.Add(new Column(widthRatio, "Meta", "Source meta (can be replaced with template)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;

                var meta = BGRepo.I[BGId.Parse(myBinder.MetaIdString)];
                var hasMeta = meta != null;
                if (!GUILayout.Button(hasMeta ? meta.Name : "[None]", hasMeta ? BGStyle.CellButtonLB : BGStyle.CellButtonInvalidLB, options)) return;
                if (BGEntityNavigation.OnNavigationButtonPressed(meta, BGEntityNavigation.EffectOrigin.Inspector)) return;

                var listView = new BGEditorDataBinderFieldGo.MetasList(meta);
                listView.OnSelect = newMeta =>
                {
                    Undo.RecordObject(batchBinder, "meta change");
                    myBinder.MetaIdString = newMeta?.Id.ToString();
                    myBinder.FieldIdString = null;
                    myBinder.EntityIdString = null;
                    listView.Close();

                    //assign $locale field as default
                    if (newMeta != null && BGLocalizationEditorUglyHacks.IsLocalizationSingleValue(newMeta))
                    {
                        myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        var targetType = myBinder.TargetType;
                        if (targetType != null)
                        {
                            var tableType = BGLocalizationEditorUglyHacks.GetTableType(newMeta);
                            if (!BGUtil.IsAssignable(tableType, targetType)) ClearTargets(myBinder);
                        }
                    }


                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a meta", 400, 500, popup => listView.Gui(popup));
            }));

            //Field
            columns.Add(new Column(widthRatio, "Field", "Source field (can be replaced with template or graph)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;
                var targetGo = binder.TargetGameObject;
                var meta = myBinder.Meta;
                if (meta == null) GUILayout.Label("Choose meta", ErrorStyle, options);
                else
                {
                    var fieldPath = myBinder.BindSourceProvider.FieldPath;
                    var hasField = fieldPath != null;
                    if (!GUILayout.Button(
                        hasField ? new GUIContent(fieldPath.PathAsNames, fieldPath.PathAsNames) : new GUIContent("[None]"),
                        hasField ? BGStyle.CellButtonLB : BGStyle.CellButtonInvalidLB, options
                    )) return;

                    var listView = new BGEditorDataBinderFieldGo.FieldsList(meta, null, fieldPath);
                    listView.OnSelect = t =>
                    {
                        Undo.RecordObject(batchBinder, "field change");
                        var oldFieldType = myBinder.FieldType;
                        myBinder.FieldIdString = t == null ? null : t.PathAsIds;

                        var clearTargets = true;
                        if (t != null)
                        {
                            var targetType = t.UseSpecial ? t.ValueProvider.GetValueType(meta) : t.TargetField.ValueType;
                            if (oldFieldType != null && targetType == oldFieldType) clearTargets = false;
                        }

                        if (clearTargets) ClearTargets(myBinder);


                        listView.Close();
                        Refresh(myBinder);
                        GUIUtility.ExitGUI();
                    };
                    BGPopup.Popup("Choose a field", 400, 500, popup => listView.Gui(popup));
                }
            }));

            //Entity
            columns.Add(new Column(widthRatio, "Entity", "Source entity (can be replaced with template)", (i, binder, options) =>
            {
                var myBinder = (BGDBField)binder;
                var meta = myBinder.Meta;
                if (meta == null)
                {
                    GUILayout.Label("Choose meta", ErrorStyle, options);
                    BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), entity =>
                    {
                        Undo.RecordObject(batchBinder, "entity change");
                        myBinder.MetaIdString = entity.MetaId.ToString();
                        myBinder.EntityIdString = entity.Id.ToString();
                        if (AutoAssignLocaleField(entity.Meta)) myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        Refresh(myBinder);
                        GUIUtility.ExitGUI();
                    });
                }
                else
                {
                    var entity = myBinder.Entity;
                    if (BGEntityDragNDrop.Button(new BGEntityDragNDrop.BGButtonContext(entity == null ? "None" : BGEditorUtility.GetEntityName(entity), entity != null, newEntity =>
                    {
                        Undo.RecordObject(batchBinder, "entity change");
                        var metaChanged = meta.Id != newEntity.MetaId;
                        if (metaChanged)
                        {
                            myBinder.MetaIdString = newEntity.MetaId.ToString();
                            myBinder.FieldIdString = null;
                            if (AutoAssignLocaleField(newEntity.Meta, myBinder)) myBinder.FieldIdString = BGLocalizationEditorUglyHacks.DataBinderLocale;
                        }

                        myBinder.EntityIdString = newEntity.Id.ToString();
                        Refresh(myBinder);
                    })
                    {
                        style = entity == null ? BGStyle.CellButtonInvalidLB : BGStyle.CellButtonLB,
                        options = options
                    }))
                    {
                        if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                        BGMetaManagerA.GetManager(meta.GetType()).ChoseObject(meta, newEntity =>
                        {
                            Undo.RecordObject(batchBinder, "entity change");
                            myBinder.EntityIdString = newEntity.Id.ToString();
                            Refresh(myBinder);
                        });
                    }
                }
            }));
        }

        private static bool AutoAssignLocaleField(BGMetaEntity meta, BGDBField binder = null)
        {
            var targetType = binder?.TargetType;
            if (targetType != null) return BGLocalizationEditorUglyHacks.IsAssignableFrom(targetType, meta);

            return BGLocalizationEditorUglyHacks.IsAssignableFrom(BGLocalizationEditorUglyHacks.GetTableType(meta), meta);
        }

        protected override void ClearAll(BGDBField item)
        {
            base.ClearAll(item);
            item.MetaIdString = null;
            item.FieldIdString = null;
            item.EntityIdString = null;
        }

        protected override BGDBField Add()
        {
            var field = new BGDBField();
            batchBinder.EnsureFieldBinders().Add(field);
            return field;
        }

        protected override void Delete(BGDBField binder) => batchBinder.FieldBinders.Remove(binder);

        private static void Refresh(BGDBField item)
        {
            if (!Application.isPlaying) return;
            // if (!item.LiveUpdate) return;
            if (item.Error != null) return;

            item.Bind();
            if (item.LiveUpdate) item.AddFieldsListeners(() => item.Bind());
        }
    }
}