/*
<copyright file="BGEditorDataBinderRowGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderRowGo))]
    public class BGEditorDataBinderRowGo : BGEditorDataBinderGoA
    {
        private BGDataBinderRowGo Binder => (BGDataBinderRowGo)dataBinderGo;

        //----------------- Listeners
        protected override void OnEnableInternal()
        {
            AddListeners();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            RemoveListeners();
        }

        private void AddListeners()
        {
            var entity = Binder.Entity;
            entity?.Meta.AddEntityUpdatedListener(entity.Id, EntityUpdated);
        }

        private void RemoveListeners()
        {
            var entity = Binder.Entity;
            entity?.Meta.RemoveEntityUpdatedListener(entity.Id, EntityUpdated);
        }

        private void EntityUpdated(object sender, BGEventArgsEntityUpdated e)
        {
            Repaint();
        }


        //----------------- Controls
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();

            BGEditorUtility.UniformStyle(() =>
            {
                //======================================== Target
                BGEditorUtility.TabPanel("Target", () =>
                {
                    var allComponents = Binder.GetComponents<Component>();
                    var options = new List<Component> { null };
                    var currentIndex = 0;
                    foreach (var component in allComponents)
                    {
                        if (component == Binder) continue;
                        options.Add(component);
                        if (component == Binder.TargetComponent) currentIndex = options.Count - 1;
                    }

                    var newIndex = EditorGUILayout.Popup("Target", currentIndex, options.ConvertAll(component => component == null ? "None" : component.GetType().Name).ToArray(),
                        BGStyle.Editor_MiniPopup);
                    if (newIndex != currentIndex)
                    {
                        if (newIndex == 0) Change(serializedObject, "targetComponent", property => property.objectReferenceValue = null);
                        else Change(serializedObject, "targetComponent", property => property.objectReferenceValue = options[newIndex]);
                    }
                });

                //======================================== Source
                BGEditorUtility.TabPanel("Source", () =>
                {
                    SourceMethod();

                    //--------Meta
                    
                    var meta = Binder.Meta;
                    var hasMeta = meta != null;
                    BGEditorUtility.WithLabel("Meta", () =>
                    {

                        if (GUILayout.Button(hasMeta ? meta.Name : "[None]", hasMeta ? BGStyle.Button : BGStyle.ButtonError))
                        {
                            var listView = new BGFBMetasList(meta);
                            listView.OnSelect = newMeta =>
                            {
                                Undo.RecordObject(Binder, "meta change");
                                if (newMeta == null) SetEntityId(new BGId(0, 0), new BGId(0, 0));
                                else SetEntityId(newMeta.Id, new BGId(0, 0));
                                listView.Close();
                                GUIUtility.ExitGUI();
                            };
                            BGPopup.Popup("Choose a meta", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                        }
                    });

                    //--------Entity
                    var currentMeta = Binder.Meta;
                    if (currentMeta == null)
                    {
                        EditorGUILayout.LabelField(
                            new GUIContent("Entity", "Click or drag to choose. You can drag ID value from main database window to this parameter to select an entity"),
                            new GUIContent("<color=red>Select meta first</color> (OR DRAG HERE)", "Click and drag the button under ID column of main window here to assign entity"),
                            new GUIStyle(BGStyle.Editor_label) { richText = true }
                        );

                        BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), newEntity =>
                        {
                            SetEntityId(newEntity.MetaId, newEntity.Id);
                            GUIUtility.ExitGUI();
                        });
                    }
                    else
                    {
                        var currentEntity = Binder.Entity;
                        var label = currentEntity == null ? "None" : BGEditorUtility.GetEntityName(currentEntity);

                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("Entity", (int)EditorGUIUtility.labelWidth);

                            if (BGEntityDragNDrop.Button(new BGEntityDragNDrop.BGButtonContext(label, currentEntity != null, newEntity =>
                            {
                                SetEntityId(newEntity.MetaId, newEntity.Id);
                            })))
                            {
                                if (BGEntityNavigation.OnNavigationButtonPressed(currentEntity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                                BGMetaManagerA.GetManager(currentMeta.GetType()).ChoseObject(currentMeta, entity =>
                                {
                                    SetEntityId(currentMeta.Id, entity?.Id ?? BGId.Empty);
                                });
                            }
                        });
                    }
                    BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Inspector);

                    PropertyField("liveUpdate");
                });

                //======================================== Source
                BGEditorUtility.TabPanel("Auto-mapped", () =>
                {
                    PropertyField("ignoreBaseTypes");

                    var hasFields = false;
                    var currentMeta = Binder.Meta;
                    if (currentMeta == null) EditorGUILayout.LabelField("Choose meta first", BGStyle.RedText);
                    else if (Binder.TargetComponent == null) EditorGUILayout.LabelField("Choose target component first", BGStyle.RedText);
                    else
                    {
                        var autoConfig = BGDBAutoMapRegistry.Instance.GetAutoMappedConfig(currentMeta, Binder.TargetComponent.GetType(), !Binder.IgnoreBaseTypes);
                        hasFields = autoConfig.Count > 0;
                        var currentEntity = Binder.Entity;
                        if (currentEntity == null)
                        {
                            if (hasFields)
                            {
                                var mapped = "";
                                autoConfig.ForEachField((id, info) => mapped += ',' + info.Name);
                                autoConfig.ForEachProperty((id, info) => mapped += ',' + info.Name);
                                EditorGUILayout.LabelField("Mapped fields", mapped.Substring(1));
                            }
                            else EditorGUILayout.LabelField("Mapped fields", "none");

                            EditorGUILayout.LabelField("Choose entity", BGStyle.RedText);
                        }
                        else
                        {
                            var context = BGEditorEntityGoDefault.Context;
                            var fieldContext = BGEditorEntityGoDefault.FieldContext;
                            var labelOptions = BGEditorEntityGoDefault.LabelOptions;
                            var first = true;

                            autoConfig.ForEachField((id, info) =>
                            {
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var field = currentMeta.GetField(id);
                                    GUILayout.Label(field.Name, first ? BGStyle.CellHeader : BGStyle.CellHeaderLRB, labelOptions);
                                    BGFieldManagerA.GetManager(field.GetType()).Edit(context, field, currentEntity, fieldContext);
                                    first = false;
                                });
                            });
                            autoConfig.ForEachProperty((id, info) =>
                            {
                                BGEditorUtility.Horizontal(() =>
                                {
                                    var field = currentMeta.GetField(id);
                                    GUILayout.Label(field.Name, first ? BGStyle.CellHeader : BGStyle.CellHeaderLRB, labelOptions);
                                    BGFieldManagerA.GetManager(field.GetType()).Edit(context, field, currentEntity, fieldContext);
                                    first = false;
                                });
                            });

                            if (!first) BindButtons();
                        }
                    }

                    if (!hasFields)
                        BGEditorUtility.HelpBox("Auto-mapped fields are resolved by naming convention. " +
                                                "Name your fields/properties exactly as database fields and they will be auto-resolved. " +
                                                "Also, they need to have the same types.", MessageType.Info);
                });

                IgnoreErrors();
            });

            if (GUI.changed) serializedObject.ApplyModifiedProperties();
        }


        private void SetEntityId(BGId metaId, BGId entityId)
        {
            //is it ok to use long values here?
            RemoveListeners();
            metaId.ToULongKeys(out var metaKey1, out var metaKey2);
            entityId.ToULongKeys(out var entityKey1, out var entityKey2);
            Change(serializedObject, new[] { "metaIdKey1", "metaIdKey2", "entityIdKey1", "entityIdKey2" }, properties =>
            {
                properties[0].longValue = (long)metaKey1;
                properties[1].longValue = (long)metaKey2;
                properties[2].longValue = (long)entityKey1;
                properties[3].longValue = (long)entityKey2;
            });
            AddListeners();
        }
        
        protected override void BeforeBind()
        {
            if (Binder.Error != null) return;
            Undo.RecordObject(Binder.TargetComponent, "before binding");
        }

        protected override void BeforeReverseBind()
        {
            if (Binder.Error != null) return;
            Undo.RecordObject(Binder, "before reverse binding");
        }

    }
}