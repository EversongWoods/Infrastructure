/*
<copyright file="BGChangeFieldTypeWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGChangeFieldTypeWindow : EditorWindow
    {
        private List<BGField> fields;
        private BGNewFieldManager.FieldDescription newFieldType;
        private BGFieldManagerA manager;
        private BGFieldManagerA.AddHandler addHandler;
        private static BGChangeFieldTypeWindow instance;

        public static void OpenChangeFieldTypeWindow(List<BGField> fields)
        {
            foreach (var field in fields)
            {
                if (BGEditorUtility.ShowInfo(!IsFieldSupported(field), $"Field {field.Name} can not change its type")) return;
            }

            // instance = CreateInstance<BGChangeFieldTypeWindow>();
            instance = GetWindow<BGChangeFieldTypeWindow>();
            instance.titleContent = new GUIContent("Change type");
            instance.fields = fields;
            instance.newFieldType = null;
            instance.manager = null;
            instance.addHandler = null;
            BGNewFieldManager.ResetFilter();
            instance.Show();
        }

        private void OnGUI()
        {
            if (fields.Any(field => field == null || field.IsDeleted || field.Meta.IsDeleted))
            {
                BGEditorUtility.UniformStyle(() => GUILayout.Label("Please re-open this window, because the context was lost.", BGStyle.Attention));
                return;
            }

            BGEditorUtility.WindowLayout("Change field type", Gui);
        }

        private void Gui()
        {
            if (fields.Count == 1)
            {
                var field = fields[0];
                GUILayout.Label("Current field : " + field.FullName, BGStyle.Editor_label);
                GUILayout.Label("Current field type : " + field.DisplayName, BGStyle.Editor_label);
            }
            else
            {
                var fieldNames = "";
                foreach (var field in fields)
                {
                    if (fieldNames.Length > 0) fieldNames += ", ";
                    fieldNames += field.Name;
                }

                GUILayout.Label("Selected fields : " + fieldNames, BGStyle.Editor_label);
            }

            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("New type : ", BGStyle.Editor_label);
                GUILayout.FlexibleSpace();
                var message = newFieldType == null ? "[Select]" : newFieldType.Name;
                if (BGEditorUtility.Button(message, newFieldType == null ? 100 : (int)BGStyle.Button.CalcSize(new GUIContent(message)).x))
                {
                    var folders = BGNewFieldManager.GetFieldDescriptors(type => !BGLocalizationUglyHacks.IsLocaleField(type) && type != typeof(BGFieldNested));
                    var currentField = GetCurrentField(folders);

                    BGNewFieldManager.CurrentField = null;
                    BGPopup.Popup("Select type", 800, 600, popup =>
                    {
                        GUILayout.Label("Available field types", BGStyle.TableBack);
                        for (var i = 0; i < folders.Count; i += 1)
                            BGNewFieldManager.ShowFolder(folders[i], 200, newFieldType ?? currentField, description =>
                            {
                                newFieldType = description;
                                manager = BGFieldManagerA.GetManager(newFieldType.FieldType);
                                addHandler = manager.GetAddHandler();
                                popup.Close();
                                instance.Repaint();
                            });
                    });
                }

                using (BGUsingEditor.DisableGUI(newFieldType == null))
                {
                    if (GUILayout.Button(fields.Count == 1 ? "Change field type" : "Change fields type", BGStyle.Button, GUILayout.Width(120)))
                    {
                        try
                        {
                            foreach (var field in fields)
                            {
                                ChangeFieldType(field, m =>
                                {
                                    BGField newField;
                                    if (addHandler != null)
                                    {
                                        addHandler.AddField(m, field.Name, newFieldType.FieldType);
                                        newField = m.GetField(field.Name);
                                    }
                                    else newField = BGUtil.Create<BGField>(newFieldType.FieldType, false, m, field.Name);

                                    return newField;
                                });
                            }
                        }
                        catch (Exception e)
                        {
                            if (e is ExitGUIException) throw;
                            BGEditorUtility.ShowInfo("Error: " + e.Message);
                            return;
                        }

                        instance.Close();
                    }
                }
            });
            if (addHandler != null)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Additional parameters", BGStyle.TableName);
                    GUILayout.FlexibleSpace();
                });
                BGEditorUtility.Vertical(BGStyle.TableBack, () => { addHandler.OnGui(fields[0].Meta, newFieldType.FieldType); });
            }

            // if (newFieldType?.DeprecationNote != null) BGEditorUtility.HelpBox($"Deprecated! {newFieldType.DeprecationNote}", MessageType.Error);

            BGEditorUtility.HelpBox("1) Very few field types combinations have valid convertible values. " +
                                    "In most cases values are not convertible, meaning the values will be lost and the effect will be the same " +
                                    "as deleting old field and creating the new field with the same ID and name " +
                                    "but with different type" + Environment.NewLine +
                                    "2) All keys and indexes, containing the field, will be removed", MessageType.Warning);
        }

        public static void ChangeFieldType(BGField field, Func<BGMetaEntity, BGField> createFunc)
        {
            //create a new field
            var repo = new BGRepo();
            var meta = new BGMetaRow(repo, "temp");
            var newField = createFunc(meta);

            //copy all values
            field.Meta.ForEachEntity(entity =>
            {
                meta.NewEntity(entity.Id);
                try
                {
                    var valueAsString = field.ToString(entity.Index);
                    newField.FromString(entity.Index, valueAsString);
                }
                catch
                {
                    //ignore
                }
            });

            //delete old field
            var index = field.Index;
            var fieldMeta = field.Meta;
            field.Delete();
            BGPrivate.SetField(newField, "id", field.Id);
            newField.CloneTo(fieldMeta, true);
            for (var i = fieldMeta.CountFields - 1; i > index; i--) fieldMeta.SwapFields(i, i - 1);
        }

        private BGNewFieldManager.FieldDescription GetCurrentField(List<BGNewFieldManager.FolderWithFieldsDescription> folders)
        {
            return folders.SelectMany(folder => folder.Fields.Where(fieldDescription => fields[0].GetType() == fieldDescription.FieldType)).FirstOrDefault();
        }

        public static bool IsFieldSupported(BGField field)
        {
            if (field is BGFieldEntityName) return false;
            if (field is BGFieldNested) return false;
            if (field.System) return false;
            if (!string.IsNullOrEmpty(field.Addon)) return false;
            if (BGLocalizationUglyHacks.IsLocaleField(field)) return false;

            if (field.Meta is BGMetaNestedContract nested && field.Id == nested.OwnerRelationId) return false;


            return true;
        }
    }
}