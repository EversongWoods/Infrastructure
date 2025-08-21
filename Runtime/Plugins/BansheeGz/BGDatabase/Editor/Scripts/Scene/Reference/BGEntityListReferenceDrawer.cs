/*
<copyright file="BGEntityListReferenceDrawer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGEntityListReference), true)]
    public class BGEntityListReferenceDrawer : BGMetaReferenceDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();

            var isBase = IsBase(property);

            var entityProp = property.FindPropertyRelative("entityIds");
            BGMetaEntity meta = null;

            EditorGUI.BeginProperty(position, label, property);
            try
            {
                if (isBase)
                    meta = ShowMeta(new Rect(position) { height = EditorGUIUtility.singleLineHeight }, property, label, () =>
                    {
                        entityProp.arraySize = 0;
                    });
                else if (!ExtractMeta(position, property, ref meta)) return;

                using (BGUsingEditor.DisableGUI(meta == null))
                {
                    Rect entityRect;
                    if (isBase)
                    {
                        entityRect = new Rect(position) { y = position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing, height = EditorGUIUtility.singleLineHeight };
                        entityRect = EditorGUI.PrefixLabel(entityRect, new GUIContent(" "));
                    }
                    else entityRect = EditorGUI.PrefixLabel(position, label);

                    var entityList = new List<BGEntity>();
                    if (meta != null)
                        for (var i = 0; i < entityProp.arraySize; i++)
                        {
                            BGEntity entity = null;
                            var entityId = GetId(entityProp.GetArrayElementAtIndex(i).stringValue);
                            if (!entityId.IsEmpty) entity = meta.GetEntity(entityId);
                            if (entity == null) continue;
                            entityList.Add(entity);
                        }

                    if (GUI.Button(entityRect, entityList.Count == 0 ? "[None]" : entityList.Count + " entities", entityList.Count == 0 ? BGStyle.ButtonError : BGStyle.Button))
                    {
                        //COPIED FROM  BGFieldManagerRelationMultiple
                        var PopupHeight = 400;
                        var Spacer = 18;
                        var LeftSectionWidth = 320;

                        MemberInfo field = null;
                        GetTargetObjectOfProperty(property, ref field);
                        var attributes = field.GetCustomAttributes(typeof(BGAttributeReferenceListAllowDuplicates), false);
                        var allowMultiple = /*attributes != null &&*/ attributes.Length > 0;


                        //included
                        var context = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, new BGHistoryManager(null));
                        var table = new BGRelatedEntitiesTable(() => entityList, list =>
                        {
                            if (list != entityList)
                            {
                                entityList.Clear();
                                entityList.AddRange(list);
                            }

                            Set(entityProp, entityList);
                        }, () => LeftSectionWidth - Spacer, context);

                        //not included
                        var manager = BGMetaManagerA.GetManager(meta.GetType());
                        var chooser = manager.GetEntityChoser(meta);
                        chooser.ClearValueDisabled = true;
                        chooser.Filter = e =>
                        {
                            if (allowMultiple) return true;
                            var includedEntities = entityList;
                            return /*includedEntities == null ||*/ !includedEntities.Contains(e);
                        };
                        chooser.OnSelect = e =>
                        {
                            if (e == null || !allowMultiple && entityList.Contains(e)) return;
                            entityList.Add(e);
                            Set(entityProp, entityList);
                            chooser.Selected = null;
                            GUIUtility.ExitGUI();
                        };
                        var scrollPane = new BGScrollView.DefaultScrollView(chooser.Gui, false, false);

                        BGFieldManagerRelationMultiple.RelationSplitPane splitPane = null;

                        BGPopup2.Popup("Select values", 900, PopupHeight, popup =>
                        {
                            if (splitPane == null)
                            {
                                table.OnClear = () =>
                                {
                                    entityList.Clear();
                                    Set(entityProp, entityList);
                                    popup.Close();
                                };
                                splitPane = new BGFieldManagerRelationMultiple.RelationSplitPane(new BGView.DefaultView(() =>
                                {
                                    BGEditorUtility.Horizontal(() => BGEditorUtility.Vertical(() => table.Gui()));
                                }), new BGView.DefaultView(() =>
                                {
                                    BGEditorUtility.Vertical(() =>
                                    {
                                        scrollPane.Gui();
                                    });
                                }));
                                table.getWidth = () => (int)splitPane.GetLeftWidth() - Spacer;
                            }

                            splitPane.Gui();
                        });
                    }
                }
            }
            finally
            {
                EditorGUI.EndProperty();
            }
        }

        private void Set(SerializedProperty entityProp, List<BGEntity> entityList)
        {
            Undo.RecordObject(entityProp.serializedObject.targetObject, "change entity list");
            entityProp.arraySize = entityList.Count;
            for (var i = 0; i < entityList.Count; i++)
            {
                var entity = entityList[i];
                entityProp.GetArrayElementAtIndex(i).stringValue = entity.Id.ToString();
            }

            entityProp.serializedObject.ApplyModifiedProperties();
        }


        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (IsBase(property))
            {
                var lineCount = 2;
                return EditorGUIUtility.singleLineHeight * lineCount + EditorGUIUtility.standardVerticalSpacing * (lineCount - 1);
            }

            return EditorGUIUtility.singleLineHeight;
        }

        private static bool IsBase(SerializedProperty property)
        {
            return string.Equals(property.type, "BGEntityListReference");
        }
    }
}