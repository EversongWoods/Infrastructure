/*
<copyright file="BGPaneDsSOSettingsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsSOSettingsTable : BGTableView<BGMetaEntity>
    {
        private static Texture2D yesTexture;
        internal  static Texture2D YesTexture => BGEditorUtility.Texture1X1(ref yesTexture, () => new Color(0, 1, 0, .1f));
        private static Texture2D noTexture;
        internal  static Texture2D NoTexture => BGEditorUtility.Texture1X1(ref noTexture, () => new Color(1, 0, 0, .1f));


        private readonly BGDsSO ds;
        private float nameWidth = 150;

        public BGPaneDsSOSettingsTable(BGDsSO ds) : base(null, null)
        {
            HeightProvider = () => (int)BGRepoWindow.Instance.position.height;
            this.ds = ds;
            Provider = () => BGRepo.I.FindMetas(null);

            Add(new ColumnString("Meta", meta => meta.Name)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = Math.Max(w, 100),
            });

            Add(new Column("Included?")
            {
                Gui = (meta, context) =>
                {
                    var included = ds.Settings.IsMetaIncluded(meta.Id);
                    var result = included ? "Yes" : "No";
                    if (ds.Settings.GetMetaSettings(meta.Id) == null) result += " (by default)";
                    // GUILayout.Label(result, BGStyle.CellLB, context.Options);
                    var newValue = GUILayout.Toggle(included, result, BGStyle.CellToggleLB, context.Options);
                    if (newValue != included)
                    {
                        ds.Settings.EnsureMetaSettings(meta.Id).Included = newValue;
                        BGSettingsEditor.FireChange();
                    }

                    if (BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), included ? YesTexture : NoTexture, new Rect(0, 0, 1, 1));
                    }
                },
                IsDisabled = meta => ds.Settings.GetMetaSettings(meta.Id) == null,
                GetWidth = () => 120,
            });

            Add(new Column("Fields")
            {
                Gui = (meta, context) =>
                {
                    var supported = 0;
                    if (ds.Settings.IsMetaIncluded(meta.Id))
                    {
                        meta.ForEachField(field =>
                        {
                            if (ds.Settings.IsFieldIncluded(field) == null) supported++;
                        });
                    }

                    if (GUILayout.Button(supported + "/" + meta.CountFields + " fields included", BGStyle.CellButtonLB, context.Options))
                    {
                        var fieldsTable = new BGPaneDsSOSettingsFieldsTable(meta, ds);
                        var metaSettings = ds.Settings.GetMetaSettings(meta.Id);
                        BGPopup.Popup("Fields", 700, 400, popup =>
                        {
                            if (metaSettings == null) GUILayout.Label("Create meta settings to edit data", BGStyle.Attention);
                            else
                            {
                                BGEditorUtility.Toggle(new GUIContent("Fields are excluded by default", "Toggle on to exclude all fields by default"),
                                    metaSettings.FieldsExcludedByDefault, value =>
                                    {
                                        metaSettings.FieldsExcludedByDefault = value;
                                        BGSettingsEditor.FireChange();
                                    });
                            }

                            fieldsTable.Gui();
                        });
                    }
                },
                GetWidth = () => 150,
            });
            Add(new Column("Name provider")
            {
                Gui = (meta, context) =>
                {
                    var settings = ds.Settings.GetMetaSettings(meta.Id);
                    if (settings == null) GUILayout.Label(new GUIContent("NameField", "Create meta settings to edit the value"), BGStyle.CellLB, context.Options);
                    else
                    {
                        if (GUILayout.Button(settings.NameStrategy.ToString(), BGStyle.CellButtonLB, context.Options))
                        {
                            BGPopup.Popup("Name provider", 400, 100, popup =>
                            {
                                using (BGUsingEditor.LabelWidth(100))
                                {
                                    BGEditorUtility.EnumPopup(new GUIContent("Name strategy"), settings.NameStrategy, strategy =>
                                    {
                                        settings.NameStrategy = strategy;
                                        BGSettingsEditor.FireChange();
                                    });
                                    switch (settings.NameStrategy)
                                    {
                                        case BGDsSOSettings.NameStrategy.CustomField:
                                            BGEditorUtility.Horizontal(() =>
                                            {
                                                BGEditorUtility.Label("Field");
                                                var field = BGId.TryParse(settings.NameFieldId, out var id) ? meta.GetField(id, false) : null;
                                                if (BGEditorUtility.Button(field == null ? "[no value]" : field.Name))
                                                {
                                                    FieldsList fieldList = null;
                                                    BGPopup2.Popup("Select a field", 600, 600, popup2 =>
                                                    {
                                                        if (fieldList == null)
                                                        {
                                                            fieldList = new FieldsList(meta.FindFields());
                                                            fieldList.HeightProvider = () => 600;
                                                            if (field != null) fieldList.Selected = field;
                                                            fieldList.OnSelect = newField =>
                                                            {
                                                                settings.NameFieldId = newField?.Id.ToString();
                                                                BGSettingsEditor.FireChange();
                                                                popup2.Close();
                                                            };
                                                        }

                                                        fieldList.Gui();
                                                    });
                                                }
                                            });
                                            break;
                                        case BGDsSOSettings.NameStrategy.CustomProvider:
                                            BGEditorUtility.Horizontal(() =>
                                            {
                                                BGEditorUtility.TextField(new GUIContent("Full type name", "The full C# type name, implementing BGSOAssetNameProvider interface"),
                                                    settings.NameProvider, s => settings.NameProvider = s);
                                                if (BGEditorUtility.Button("Select", 80))
                                                {
                                                    void Set(string value)
                                                    {
                                                        settings.NameProvider = value;
                                                        BGSettingsEditor.FireChange();
                                                    }

                                                    var classes = BGUtil.GetAllImplementations(typeof(BGSOAssetNameProvider));
                                                    if (classes.Count == 0) BGEditorUtility.ShowInfo("No classes, implementing BGSOAssetNameProvider interface were found");
                                                    else
                                                    {
                                                        var menu = new GenericMenu();
                                                        foreach (var type in classes) menu.AddItem(new GUIContent(type.FullName), type.FullName == settings.NameProvider, () => Set(type.FullName));
                                                        menu.ShowAsContext();
                                                    }
                                                }
                                            });
                                            break;
                                    }
                                }
                            });
                        }
                    }
                },
                Tooltip = () => "How the name of scriptable object asset is constructed",
                GetWidth = () => 100,
                IsDisabled = meta => ds.Settings.GetMetaSettings(meta.Id) == null
            });
            Add(new Column("Custom settings")
            {
                Gui = (meta, context) =>
                {
                    var settings = ds.Settings.GetMetaSettings(meta.Id);
                    if (GUILayout.Button(settings == null ? "Create" : "Remove", settings == null ? BGStyle.CellButtonNoValueLB : BGStyle.CellButtonLB, context.Options))
                    {
                        if (settings == null) ds.Settings.EnsureMetaSettings(meta.Id);
                        else ds.Settings.RemoveMetaSettings(meta.Id);
                        BGSettingsEditor.FireChange();
                    }
                },
                GetWidth = () => 100,
            });
        }

        private class FieldsList : BGListView<BGField>
        {
            public FieldsList(List<BGField> availableFields) : base("Fields", () => availableFields)
            {
            }
        }
    }
}