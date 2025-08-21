/*
<copyright file="BGFieldsExtractionWizard.cs" company="Origine">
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
    public class BGFieldsExtractionWizard : EditorWindow
    {
        private readonly List<FieldInformation> fields = new List<FieldInformation>();
        private BGMetaEntity meta;
        private FieldsTable table;
        private string className;
        private bool includeProperties;

        public BGMetaEntity Meta
        {
            set
            {
                meta = value;
                table = new FieldsTable(meta, fields);
            }
        }

        public static void Open(BGMetaEntity meta)
        {
            var window = GetWindow<BGFieldsExtractionWizard>();
            window.Meta = meta;
            window.titleContent = new GUIContent("BGDatabase:Fields extraction");
            window.Show();
        }

        private void OnGUI()
        {
            if (meta == null || table == null)
            {
                BGEditorUtility.HelpBox("Please reopen this window, because context was lost", MessageType.Error);
                return;
            }

            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGEditorUtility.HelpBox("This wizard extracts fields/properties from C# class/struct and adds them to the database meta", MessageType.Info);
                    EditorGUILayout.LabelField("Target meta:", meta.Name, BGStyle.Editor_label);
                    className = EditorGUILayout.TextField("Class/struct full name:", className, BGStyle.Editor_textField);
                    includeProperties = EditorGUILayout.Toggle("Include properties:", includeProperties, BGStyle.Editor_toggle);

                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        if (BGEditorUtility.Button(new GUIContent("Extract!", "Extract fields/properties from specified C# class/struct"), 60)) Extract();
                        if (BGEditorUtility.Button(new GUIContent("Create fields!", "Add database fields to specified meta"), 100)) CreateFields();
                    });

                    table.Gui();
                });
            }
            catch (ExitGUIException e)
            {
                Repaint();
                throw;
            }
        }

        private void CreateFields()
        {
            BGEditorUtility.ExitIf(fields.Count == 0, "No fields to add!");
            var success = 0;
            var failed = 0;
            foreach (var field in fields)
            {
                if (field.error != null)
                {
                    Debug.LogError(field.error);
                    failed++;
                    continue;
                }

                try
                {
                    if (field.fieldTypeChooser.OnAddHandler != null) field.fieldTypeChooser.OnAddHandler.AddField(meta, field.Name, field.fieldTypeChooser.FieldType);
                    else BGUtil.Create<BGField>(field.fieldTypeChooser.FieldType, false, meta, field.Name);
                    success++;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    failed++;
                }
            }

            if (failed == 0) BGEditorUtility.ShowInfo("$ fields created!", success);
            else BGEditorUtility.ShowInfo("$ fields created, $ fields skipped due to errors! Please see console log for details!", success, failed);
        }

        private void Extract()
        {
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(className), "Class/struct name is not set!");
            var classType = BGUtil.GetType(className);
            BGEditorUtility.ExitIf(classType == null, "Can not find type $! Please use the full class/struct name (including namespace)", className);

            var types = BGField.FieldTypes.FindAll(type =>
            {
                if (!BGUtil.HasAttribute<BGField.FieldDescriptor>(type, false)) return false;
                if (string.IsNullOrEmpty(BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type).Name)) return false;
                return true;
            });

            var valueType2FieldType = new Dictionary<Type, Type> { { typeof(string), typeof(BGFieldString) } };
            var tempRepo = new BGRepo();
            var tempMeta = new BGMetaRow(tempRepo, "temp");
            for (var i = 0; i < types.Count; i++)
            {
                var type = types[i];
                BGField tempField;
                try
                {
                    tempField = BGField.Create(tempMeta, type.FullName, BGId.NewId, "f" + i, "", false, null, null, false);
                }
                catch
                {
                    continue;
                }

                if (!valueType2FieldType.TryGetValue(tempField.ValueType, out _)) valueType2FieldType.Add(tempField.ValueType, type);
            }

            fields.Clear();
            var fieldsInfo = GetFieldInfos(classType, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var fieldInfo in fieldsInfo)
            {
                if (fieldInfo.Name.IndexOf("<", StringComparison.Ordinal) != -1) continue;
                fields.Add(new FieldInformation(fieldInfo, this, BGUtil.Get(valueType2FieldType, fieldInfo.FieldType)));
            }

            if (includeProperties)
            {
                var propertiesInfo = GetPropertiesInfos(classType, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (var propertyInfo in propertiesInfo)
                {
                    if (propertyInfo.Name.IndexOf("<", StringComparison.Ordinal) != -1) continue;
                    fields.Add(new FieldInformation(propertyInfo, this, BGUtil.Get(valueType2FieldType, propertyInfo.PropertyType)));
                }
            }

            BGEditorUtility.ExitOk("$ fields extracted!", fields.Count);
        }

        private static PropertyInfo[] GetPropertiesInfos(Type type, BindingFlags bindingFlags)
        {
            var fieldInfos = type.GetProperties(bindingFlags);

            if (type.BaseType == typeof(object)) return fieldInfos;

            var currentType = type;
            var fieldComparer = new PropertyInfoComparer();
            var fieldInfoList = new HashSet<PropertyInfo>(fieldInfos, fieldComparer);
            while (currentType != typeof(object))
            {
                fieldInfos = currentType.GetProperties(bindingFlags);
                fieldInfoList.UnionWith(fieldInfos);
                currentType = currentType.BaseType;
            }

            return fieldInfoList.ToArray();
        }

        public static FieldInfo[] GetFieldInfos(Type type, BindingFlags bindingFlags)
        {
            var fieldInfos = type.GetFields(bindingFlags);

            if (type.BaseType == typeof(object)) return fieldInfos;

            var currentType = type;
            var fieldComparer = new FieldInfoComparer();
            var fieldInfoList = new HashSet<FieldInfo>(fieldInfos, fieldComparer);
            while (currentType != typeof(object))
            {
                fieldInfos = currentType.GetFields(bindingFlags);
                fieldInfoList.UnionWith(fieldInfos);
                currentType = currentType.BaseType;
            }

            return fieldInfoList.ToArray();
        }

        private class FieldInfoComparer : IEqualityComparer<FieldInfo>
        {
            public bool Equals(FieldInfo x, FieldInfo y)
            {
                return x.DeclaringType == y.DeclaringType && x.Name == y.Name;
            }

            public int GetHashCode(FieldInfo obj)
            {
                return obj.Name.GetHashCode() ^ obj.DeclaringType.GetHashCode();
            }
        }

        private class PropertyInfoComparer : IEqualityComparer<PropertyInfo>
        {
            public bool Equals(PropertyInfo x, PropertyInfo y)
            {
                return x.DeclaringType == y.DeclaringType && x.Name == y.Name;
            }

            public int GetHashCode(PropertyInfo obj)
            {
                return obj.Name.GetHashCode() ^ obj.DeclaringType.GetHashCode();
            }
        }

        private class FieldsTable : BGTableView<FieldInformation>
        {
            private float nameWidth = 100;
            private float typeWidth = 100;
            private readonly float settingsWidth = 60;
            private float errorWidth = 100;

            private readonly BGMetaEntity meta;
            private readonly List<FieldInformation> fields;

            public FieldsTable(BGMetaEntity meta, List<FieldInformation> fields) : base("Extracted fields", () => fields)
            {
                this.meta = meta;
                this.fields = fields;
                UseScrollView = true;

                Add(new Column("Name")
                {
                    Gui = (model, context) =>
                    {
                        model.Name = EditorGUILayout.TextField(model.Name, BGStyle.CellLB, context.Options);
                    },
                    GetWidth = () => nameWidth,
                    SetWidth = width =>
                    {
                        nameWidth = width;
                        GUIUtility.ExitGUI();
                    }
                });
                Add(new Column("Type")
                {
                    Gui = (model, context) =>
                    {
                        model.fieldTypeChooser.Gui(null, BGStyle.CellButtonLB, context.Options, false);
                    },
                    GetWidth = () => typeWidth,
                    SetWidth = width =>
                    {
                        typeWidth = width;
                        GUIUtility.ExitGUI();
                    }
                });
                Add(new Column("Error")
                {
                    Gui = (model, context) =>
                    {
                        if (model.error == null) GUILayout.Label("", BGStyle.CellLB, context.Options);
                        else GUILayout.Label(model.error, new GUIStyle(BGStyle.CellLB) { normal = { textColor = Color.red } }, context.Options);
                    },
                    GetWidth = () => errorWidth,
                    SetWidth = width =>
                    {
                        errorWidth = width;
                        GUIUtility.ExitGUI();
                    }
                });

                Add(new Column("Settings")
                {
                    Gui = (model, context) =>
                    {
                        var onAddHandler = model.fieldTypeChooser.OnAddHandler;
                        if (onAddHandler != null && onAddHandler.HasGUI)
                        {
                            if (GUILayout.Button("Edit", BGStyle.CellButtonLB, context.Options))
                                BGPopup.Popup("Field settings", 300, 200, popup =>
                                {
                                    onAddHandler.OnGui(meta, model.fieldTypeChooser.FieldType);
                                });
                        }
                        else GUILayout.Label("n/a", BGStyle.CellLB, context.Options);
                    },
                    GetWidth = () => settingsWidth
                    // SetWidth = width => settingsWidth = width,
                });
                Add(new Column("D")
                {
                    Gui = (model, context) =>
                    {
                        if (GUILayout.Button("", BGStyle.ButtonDelete, context.Options))
                        {
                            fields.Remove(model);
                            GUIUtility.ExitGUI();
                        }
                    },
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
            }
        }

        private class FieldInformation : BGObjectI
        {
            private readonly BGId id = BGId.NewId;

            public BGId Id => id;

            public readonly BGFieldsExtractionWizard wizard;
            private string name;
            public BGFieldChooser fieldTypeChooser;
            public string error;

            public string Name
            {
                get => name;
                set
                {
                    if (name == value) return;
                    name = value;
                    UpdateError();
                }
            }


            public FieldInformation(string name, BGFieldsExtractionWizard wizard, Type fieldType)
            {
                this.name = name;
                this.wizard = wizard;
                fieldTypeChooser = new BGFieldChooser(wizard.meta);
                fieldTypeChooser.OnChange += UpdateError;
                if (fieldType != null) fieldTypeChooser.FieldType = fieldType;
                UpdateError();
            }

            public FieldInformation(FieldInfo fieldInfo, BGFieldsExtractionWizard wizard, Type fieldType) : this(fieldInfo.Name, wizard, fieldType)
            {
            }

            public FieldInformation(PropertyInfo propertyInfo, BGFieldsExtractionWizard wizard, Type fieldType) : this(propertyInfo.Name, wizard, fieldType)
            {
            }

            public void UpdateError()
            {
                error = null;
                if (string.IsNullOrEmpty(name)) error = "No name";
                else
                {
                    var checkName = BGMetaObject.CheckName(name);
                    if (checkName != null) error = checkName;
                    else if (wizard.meta.HasField(name)) error = "Meta already has field with name " + name;
                    else
                    {
                        foreach (var f in wizard.fields)
                        {
                            if (f == this) continue;
                            if (f.name == name)
                            {
                                error = "Duplicate name " + name;
                                break;
                            }
                        }

                        if (error == null)
                            if (fieldTypeChooser.FieldType == null)
                                error = "No field type";
                    }
                }
            }
        }
    }
}