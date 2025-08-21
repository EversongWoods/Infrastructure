/*
<copyright file="BGToolScanScriptableObjects.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolScanScriptableObjects : BGEntityTool
    {
        private List<Type> AllTypes;

        private Type scriptableObjectType;
        private bool deleteRowsWithoutScriptableObject;
        private List<string> fields;

        private int scriptableObjectTypeIndex;


        public override string Title => "Scan ScriptableObjects";

        protected override Vector2 Size => new Vector2(500, 300);

        public override string Description => "This utility scans all ScriptableObject assets with given type and insert/update a row for each of them. " +
                                              "ScriptableObject must have [" + BGDataBinderDatabaseGo.IdFieldName + "] string field, which will be mapped to row id.";

        public static List<Type> InjectableSOList
        {
            get
            {
                return BGUtil.GetAllSubTypes(typeof(ScriptableObject), type =>
                {
                    var fieldInfo = BGPrivate.GetField(type, BGDataBinderDatabaseGo.IdFieldName, false);
                    return fieldInfo != null && fieldInfo.FieldType == typeof(string);
                });
            }
        }
        public override bool IsEnabled(BGMetaEntity meta) => !BGLocalizationUglyHacks.IsLocalesTable(meta);
        
        public override void Ui()
        {
            if (AllTypes == null)
            {
                AllTypes = InjectableSOList;

                var defaultIndex = AllTypes.FindIndex(type => string.Equals(Meta.Name, type.Name));
                if (defaultIndex != -1)
                {
                    scriptableObjectTypeIndex = defaultIndex + 1;
                    scriptableObjectType = AllTypes[defaultIndex];
                    MapFields();
                }
            }

            if (AllTypes.Count == 0)
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("ScriptableObject type");
                    BGEditorUtility.HelpBox("You do not have any ScriptableObject with [" + BGDataBinderDatabaseGo.IdFieldName + "] string field in your project", MessageType.Error);
                });
            else
            {
                //type
                var typeList = new List<Type> { null };
                typeList.AddRange(AllTypes);
                BGEditorUtility.Popup("ScriptableObject type", scriptableObjectTypeIndex, typeList.ConvertAll(t => t == null ? "None" : t.Name).ToArray(), newVal =>
                {
                    scriptableObjectTypeIndex = newVal;
                    scriptableObjectType = typeList[scriptableObjectTypeIndex];
                    MapFields();
                });
            }

            var mappedFields = "";
            if (fields != null && fields.Count > 0)
                for (var i = 0; i < fields.Count; i++)
                {
                    var field = fields[i];
                    if (i != 0) mappedFields += ',';
                    mappedFields += field;
                }

            if (scriptableObjectType == null) EditorGUILayout.LabelField("Mapped fields", "Choose ScriptableObject type first.", BGStyle.RedText);
            else if (mappedFields.Length == 0)
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Mapped fields");
                    BGEditorUtility.HelpBox("None. Name your fields exactly as ScriptableObjects fields and give them the same value type", MessageType.Warning);
                });
            else
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Mapped fields");
                    BGEditorUtility.HelpBox(mappedFields, MessageType.Info);
                });

            BGEditorUtility.Toggle(new GUIContent("Delete rows which does not have corresponding ScriptableObject",
                    "Turning this toggle on will result in removing all rows, which does not have corresponding ScriptableObject."),
                deleteRowsWithoutScriptableObject, newVal => deleteRowsWithoutScriptableObject = newVal);
        }

        private void MapFields()
        {
            if (scriptableObjectType == null) fields = null;
            else
            {
                fields = new List<string>();
                Meta.ForEachField(field =>
                {
                    if (scriptableObjectType.GetField(field.Name) != null) fields.Add(field.Name);
                    else
                    {
                        var propertyInfo = scriptableObjectType.GetProperty(field.Name);
                        if (propertyInfo != null && propertyInfo.CanRead) fields.Add(field.Name);
                    }
                });
            }
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(scriptableObjectType == null, "Please choose ScriptableObject type");

            var enyError = false;
            var needToSave = false;
            var addedCount = 0;
            var updatedCount = 0;
            var deletedCount = 0;
            var existingIds = new HashSet<BGId>();
            FieldInfo idFieldInfo = null;
            if (BGEditorUtility.ForEachAssetOfType(scriptableObjectType, asset =>
            {
                BGEntity entity;
                var id = BGDataBinderDatabaseGo.GetId(asset, ref idFieldInfo);
                if (id.IsEmpty)
                {
                    addedCount++;
                    entity = Meta.NewEntity();
                    id = entity.Id;
                    BGPrivate.SetField(asset, BGDataBinderDatabaseGo.IdFieldName, id.ToString());
                    EditorUtility.SetDirty(asset);
                    needToSave = true;
                }
                else
                {
                    entity = Meta[id];
                    if (entity == null)
                    {
                        addedCount++;
                        entity = Meta.NewEntity(id);
                    }
                    else updatedCount++;
                }

                if (fields != null)
                    foreach (var field in fields)
                    {
                        var databaseField = Meta.GetField(field, false);
                        if (databaseField == null) continue;

                        var fieldInfo = BGPrivate.GetField(asset, field);
                        if (fieldInfo != null)
                            try
                            {
                                databaseField.SetValue(entity.Index, fieldInfo.GetValue(asset));
                            }
                            catch (Exception e)
                            {
                                enyError = true;
                                Debug.LogException(e);
                            }
                        else
                        {
                            var propertyInfo = BGPrivate.GetProperty(asset, field);
                            if (propertyInfo != null && propertyInfo.CanRead)
                                try
                                {
                                    databaseField.SetValue(entity.Index, propertyInfo.GetValue(asset, null));
                                }
                                catch (Exception e)
                                {
                                    enyError = true;
                                    Debug.LogException(e);
                                }
                        }
                    }

                existingIds.Add(id);
            }) > 0)
            {
                //-------------------------- at least one asset is found
                if (deleteRowsWithoutScriptableObject)
                {
                    var entities = Meta.FindEntities(null);
                    foreach (var entity in entities)
                    {
                        if (existingIds.Contains(entity.Id)) continue;
                        entity.Delete();
                        deletedCount++;
                    }
                }

                if (needToSave)
                {
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }

                BGEditorUtility.ExitOk((enyError ? "!Check console for errors!." : "")
                                       + " Import completed. "
                                       + addedCount + " rows added, " + updatedCount + " rows updated, " + deletedCount +
                                       " rows deleted. " +
                                       "Review the changes in BGDatabase window and confirm the changes " +
                                       "by pressing 'Save' or revert them by pressing 'Reload'.");
            }
            else
                //-------------------------- no asset is found
                BGEditorUtility.Exit("Can not find any assets of type $", scriptableObjectType.FullName);
        }
    }
}