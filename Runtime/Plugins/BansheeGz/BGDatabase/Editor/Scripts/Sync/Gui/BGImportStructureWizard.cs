/*
<copyright file="BGImportStructureWizard.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGImportStructureWizard : EditorWindow
    {
        private enum StateEnum
        {
            StartPage,
            Extracted,
            Apply
        }

        private static BGImportStructureWizard I;
        [SerializeField] private StateEnum state;
        [SerializeField] private bool transferData;

        [NonSerialized] private readonly List<SyncTable> tables = new List<SyncTable>();
        [NonSerialized] private BGImportStructureExcel excelImporter;
        [NonSerialized] private BGImportStructureGoogleSheets googleSheetsImporter;
        [NonSerialized] private BGWizardTransition transition;
        [NonSerialized] private BGSyncDataStructure structure;
        [NonSerialized] private string dataExtractionError;
        [NonSerialized] private BGScrollView.DefaultScrollView scrollView;
        [NonSerialized] private bool inited;
        [NonSerialized] private bool saveMappingToDataSource;
        [NonSerialized] private BGScrollView.DefaultScrollView loggerView;
        [NonSerialized] private BGDsExcel excelDataSource;
        [NonSerialized] private BGDsGoogleSheets ghDataSource;

        [NonSerialized] private BGButtonGroup dataSourceChooser;

        public static void Open(BGDsExcel excelDataSource, BGDsGoogleSheets ghDataSource, bool transferData)
        {
            var window = GetWindow<BGImportStructureWizard>();
            window.Init(excelDataSource, ghDataSource, transferData);
            window.Show();
        }

        private void Init(BGDsExcel excelDataSource, BGDsGoogleSheets ghDataSource, bool transferData)
        {
            titleContent = new GUIContent("Data extraction wizard");
            I = this;
            scrollView = new BGScrollView.DefaultScrollView(StructureEdit, false, false);
            excelImporter = new BGImportStructureExcel(excelDataSource);
            googleSheetsImporter = new BGImportStructureGoogleSheets(ghDataSource);
            structure = null;
            dataExtractionError = null;
            this.excelDataSource = excelDataSource;
            this.ghDataSource = ghDataSource;
            this.transferData = transferData;
            saveMappingToDataSource = false;
            inited = true;
            dataSourceChooser = new BGButtonGroup(
                new[] { new GUIContent("Excel"), new GUIContent("Google Sheets") }, new[] { 100, 100 }, () =>
                {
                }
            ) { Current = ghDataSource != null ? 1 : 0 };
        }

        private void OnGUI()
        {
            if (!BGRepo.Ok)
            {
                BGEditorUtility.HelpBox("Database was not loaded properly. Open BGDatabase window and fix the loading error", MessageType.Error);
                return;
            }

            if (!inited) Init(excelDataSource, ghDataSource, transferData);
            BGEditorUtility.UniformStyle(() =>
            {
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
                    switch (state)
                    {
                        case StateEnum.StartPage:
                            StartPage();
                            break;
                        case StateEnum.Extracted:
                            Extracted();
                            break;
                        case StateEnum.Apply:
                            Apply();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException("state");
                    }
            });
        }


        private void StartPage()
        {
            BGEditorUtility.Vertical(() =>
            {
                BGEditorUtility.HelpBox("This wizard import structure (tables/fields, optionally data) from Excel file or GoogleSheets spreadsheet. " +
                                        "If you want to import/export data only, use Jobs instead", MessageType.Info);
                transferData = GUILayout.Toggle(transferData,
                    new GUIContent("Transfer data", "By default only structure is transferred (table/fields), but you can transfer data as well. " +
                                                    "The recommended way to transfer data, however, is by using jobs"),
                    BGStyle.Editor_Toggle
                );
                var noDataSource = excelDataSource == null && ghDataSource == null;
                using (BGUsingEditor.DisableGUI(noDataSource))
                {
                    saveMappingToDataSource = GUILayout.Toggle(saveMappingToDataSource,
                        new GUIContent("Save 'Names mappings' and 'Disabled config' to data source settings" + (noDataSource ? " (data source is not used)" : ""), 
                            "You can save 'Names mappings config' and 'Disabled sheets/columns' to the data source, if you open this wizard from data source page (Export/Import -> DataSources)"),
                        BGStyle.Editor_Toggle);
                }

                using (BGUsingEditor.DisableGUI(excelDataSource != null || ghDataSource != null))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Data location", (int)EditorGUIUtility.labelWidth);
                        dataSourceChooser.Gui();
                    });
                }

                switch (dataSourceChooser.Current)
                {
                    case 0:
                        excelImporter.StartPage();
                        break;
                    case 1:
                        googleSheetsImporter.StartPage();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("dataSourceChooser.Current");
                }

                GUILayout.FlexibleSpace();

                Button("(Step 1/3) Read data >>", () =>
                {
                    BGEditorUtility.RunWithProgressBar(Import, null, () =>
                    {
                        transition = new BGWizardTransition(StartPage, Extracted, false, () => position.width, this);
                        state = StateEnum.Extracted;
                    }, (e, s) =>
                    {
                        dataExtractionError = e.Message ?? "Unknown error";
                        Debug.LogException(e);
                        BGEditorUtility.Exit("Error: " + e.Message);
                    }, null);
                });
            });
        }

        private void Import()
        {
            structure = null;
            dataExtractionError = null;
            tables.Clear();

            switch (dataSourceChooser.Current)
            {
                case 0:
                    structure = excelImporter.Import();
                    break;
                case 1:
                    structure = googleSheetsImporter.Import();
                    break;
                default:
                    throw new ArgumentOutOfRangeException("dataSourceChooser.Current");
            }

            if (structure == null) throw new Exception("Can not extract data: unknown error, structure is null");
            if (ghDataSource != null) structure.DisabledConfig = ghDataSource.DisabledConfig;
            else if (excelDataSource != null) structure.DisabledConfig = excelDataSource.DisabledConfig;
            for (var i = 0; i < structure.metas.Count; i++)
            {
                var meta = structure.metas[i];
                tables.Add(new SyncTable(i + 1, meta));
            }
        }

        private void Extracted()
        {
            BGEditorUtility.Vertical(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    Button("<< Back", () =>
                    {
                        transition = new BGWizardTransition(StartPage, Extracted, true, () => position.width, this);
                        state = StateEnum.StartPage;
                    });
                    Button("Reread data", () =>
                    {
                        BGEditorUtility.Confirm("Are you sure you want to reread the data (all edits will be lost)?", Import);
                    });
                });

                var errors = 0;
                if (structure == null || dataExtractionError != null)
                    BGEditorUtility.HelpBox("Data was not read properly " + (dataExtractionError ?? "")
                                                                          + ". You may need to re-open this window and start wizard again.",
                        MessageType.Error);
                else
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        errors = structure.ErrorsCount;
                        GUILayout.Label("SUMMARY: " + structure.metas.Count + " tables extracted. Status: " + (errors == 0 ? "ok." : errors + " errors"), BGStyle.Editor_label);
                        if (errors > 0) GUILayout.Label("Fix errors to proceed ", BGStyle.Attention, GUILayout.Width(120));
                        GUILayout.FlexibleSpace();
                    });
                    scrollView.Gui();
                }

                GUILayout.FlexibleSpace();
                Button("(Step 2/3) Import >>", () =>
                {
                    BGEditorUtility.ExitIf(structure == null, "Data was not extracted. Read data first");
                    BGEditorUtility.ExitIf(errors > 0, "All the errors needs to be fixed first");
                    try
                    {
                        Flush();
                    }
                    catch (Exception e)
                    {
                        BGEditorUtility.Exit("Error: " + e.Message);
                        return;
                    }

                    transition = new BGWizardTransition(Extracted, Apply, false, () => position.width, this);
                    state = StateEnum.Apply;
                });
            });
        }

        private void Flush()
        {
            loggerView = null;
            foreach (var metaData in structure.metas)
            {
                if (metaData.disabled) continue;
                var meta = BGRepo.I.GetMeta(metaData.metaName) ?? new BGMetaRow(BGRepo.I, metaData.metaName);
                foreach (var fieldData in metaData.fields)
                {
                    if (fieldData.disabled) continue;
                    var repoField = meta.GetField(fieldData.fieldName, false);
                    if (repoField == null)
                    {
                        if (fieldData.addHandler == null) BGField.Create(meta, fieldData.fieldType.FullName, BGId.NewId, fieldData.fieldName, "", false, null, null, false);
                        else
                        {
                            ((BGFieldManagerA.AddHandler)fieldData.addHandler).AddField(meta, fieldData.fieldName, fieldData.fieldType);
                        }
                    }
                }
            }

            if (transferData)
            {
                BGLogger logger;
                switch (dataSourceChooser.Current)
                {
                    case 0:
                        logger = excelImporter.LoadData(structure);
                        break;
                    case 1:
                        logger = googleSheetsImporter.LoadData(structure);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("dataSourceChooser.Current");
                }

                loggerView = new BGScrollView.DefaultScrollView(() =>
                {
                    BGEditorUtility.Log(logger.Log);
                });
                BGRepoWindow.ResetActiveView();
            }

            if (saveMappingToDataSource)
            {
                BGSyncNameMapConfig.BGNameConfigOwner nameConfigOwner = null;
                if (excelDataSource != null) nameConfigOwner = excelDataSource;
                else if (ghDataSource != null) nameConfigOwner = ghDataSource;
                if (nameConfigOwner != null)
                {
                    nameConfigOwner.NameMapConfig = structure.NameConfig;
                    nameConfigOwner.NameMapConfigEnabled = nameConfigOwner.NameMapConfig != null;
                }
            }
        }

        private void StructureEdit()
        {
            foreach (var table in tables) table.Gui();
        }


        private void Apply()
        {
            BGEditorUtility.Vertical(() =>
            {
                Button("Restart wizard", () =>
                {
                    BGEditorUtility.Confirm("Are you sure you want to restart the wizard? Data was transferred to the database and " +
                                            "if you run wizard again without clearing previously transferred data, it may result in doubling your data", () =>
                    {
                        transition = new BGWizardTransition(StartPage, Apply, true, () => position.width, this);
                        state = StateEnum.StartPage;
                    });
                });
                if (structure == null || dataExtractionError != null) BGEditorUtility.HelpBox("Data was not read properly " + (dataExtractionError ?? ""), MessageType.Error);
                else
                {
                    BGEditorUtility.HelpBox("Changes were applied to the database. Review the changes in BGDatabase window and click 'Save' to apply or 'Reload' to revert", MessageType.Info);
                    loggerView?.Gui();
                }

                GUILayout.FlexibleSpace();

                Button("Close", Close);
            });
        }

        private static void Button(string message, Action action)
        {
            if (!GUILayout.Button(message, new GUIStyle(BGStyle.Button) { fontSize = 17 }, GUILayout.Height(40))) return;
            action();
        }

        private static string GetFieldName(Type type)
        {
            var attr = BGUtil.GetAttribute<BGField.FieldDescriptor>(type);
            return attr == null ? type.Name : attr.Name;
        }

        private static string GetFieldPath(Type type)
        {
            var folder = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type).Folder;
            return (string.IsNullOrEmpty(folder) ? "" : folder + "/") + BGAttribute.GetName(type);
        }

        private class SyncTable : BGTableView<BGSyncDataStructure.BGSyncFieldData>
        {
            private readonly BGSyncDataStructure.BGSyncMetaData meta;
            private BGMetaEntity tempMeta;

            public SyncTable(int index, BGSyncDataStructure.BGSyncMetaData meta) : base("Table #" + index, () => meta.fields)
            {
                this.meta = meta;
                var headerNameWidth = 100f;
                Add(new ColumnString("Header Name", data => data.headerName)
                {
                    GetWidth = () => headerNameWidth,
                    SetWidth = f =>
                    {
                        headerNameWidth = f;
                        I.Repaint();
                    },
                    Tooltip = () => "The value of header row (1st row), which is mapped to field name"
                });
                var fieldNameWidth = 100f;
                Add(new ColumnString("Field Name", data => data.fieldName, (data, s) => data.fieldName = s)
                {
                    GetWidth = () => fieldNameWidth,
                    SetWidth = f =>
                    {
                        fieldNameWidth = f;
                        I.Repaint();
                    },
                    IsDisabled = data => data.disabled || data.fieldType == typeof(BGFieldEntityName) || meta.disabled,
                    Tooltip = () => "Database field name"
                });
                Add(new ColumnBool("Ignored", data => data.disabled, (data, b) =>
                {
                    data.SetDisabled(b);
                    if (data.DisabledConfig != null) BGSettingsEditor.FireChange();
                })
                {
                    GetWidth = () => 80,
                    Tooltip = () => "If ignored, field will be excluded from import",
                    IsDisabled = data => data.fieldType == typeof(BGFieldEntityName) || meta.disabled
                });

                Add(new ColumnString("Status", data =>
                {
                    if (data.disabled) return "Ignored";
                    return GetField(meta.metaName, data.fieldName) == null ? "New" : "Existing";
                })
                {
                    GetWidth = () => 80,
                    Tooltip = () => "Field's status (ok, ignored, error)"
                });

                var errorWidth = 200f;
                Add(new ColumnWithType<string>("Error", data => data.Error)
                {
                    GetWidth = () => errorWidth,
                    SetWidth = f =>
                    {
                        errorWidth = f;
                        I.Repaint();
                    },
                    IsDisabled = data => true,
                    Edit = (s, context) =>
                    {
                        var style = new GUIStyle(context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB) { normal = { textColor = Color.red } };
                        GUILayout.Label(s, style, context.Options);
                        return s;
                    },
                    Tooltip = () => "Field's error (if any)"
                });

                var typeWidth = 120f;
                Add(new ColumnWithButton("Type", () => BGStyle.CellButton, field =>
                {
                    var repoField = GetField(meta.metaName, field.fieldName);
                    var fieldType = repoField == null ? field.fieldType : repoField.GetType();
                    if (fieldType == null) return "[Not set]";
                    var attr = BGUtil.GetAttribute<BGField.FieldDescriptor>(fieldType);
                    if (attr == null) return fieldType.Name;
                    return attr.Name ?? fieldType.Name;
                }, field =>
                {
                    var pos = Event.current.mousePosition;
                    //show menu
                    var menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Show all fields >>>"), false, () => ShowAllFields(field, () => pos));

                    
                    menu.AddItem(new GUIContent("bool"), field.fieldType == typeof(BGFieldBool), () => Set(field, typeof(BGFieldBool)));
                    menu.AddItem(new GUIContent("int"), field.fieldType == typeof(BGFieldInt), () => Set(field, typeof(BGFieldInt)));
                    menu.AddItem(new GUIContent("float"), field.fieldType == typeof(BGFieldFloat), () => Set(field, typeof(BGFieldFloat)));
                    menu.AddItem(new GUIContent("string"), field.fieldType == typeof(BGFieldString), () => Set(field, typeof(BGFieldString)));
                    menu.AddSeparator("");

                    var types = BGField.FieldTypes.Where(type =>
                    {
                        if (typeof(BGFieldEnumI).IsAssignableFrom(type)) return false;
                        if (typeof(BGFieldEnumList).IsAssignableFrom(type)) return false;
                        if (typeof(BGAbstractRelationI).IsAssignableFrom(type)) return false;
                        if (typeof(BGFieldHashtable).IsAssignableFrom(type)) return false;
                        if (typeof(BGFieldUnityAssetI).IsAssignableFrom(type)) return false;
                        return true;
                    }).ToList();

                    for (var j = 0; j < types.Count; j++)
                    {
                        var type = types[j];
                        menu.AddItem(new GUIContent(GetFieldPath(type)), field.fieldType == type, dataItem =>
                        {
                            field.fieldType = (Type)dataItem;
                            field.addHandler = null;
                            field.addHandlerTest = null;
                        }, type);
                    }

                    menu.ShowAsContext();
                })
                {
                    GetWidth = () => typeWidth,
                    SetWidth = f =>
                    {
                        typeWidth = f;
                        I.Repaint();
                    },
                    Tooltip = () => "Field's type (required)",
                    IsDisabled = data => data.disabled || data.fieldType == typeof(BGFieldEntityName) || GetField(meta.metaName, data.fieldName) != null || meta.disabled
                });
            }

            private static void Set(BGSyncDataStructure.BGSyncFieldData field, Type type)
            {
                field.fieldType = type;
                field.addHandlerTest = null;
                field.addHandler = null;
            }

            private void ShowAllFields(BGSyncDataStructure.BGSyncFieldData field, Func<Vector2> positionProvider)
            {
                var folders = BGNewFieldManager.GetFieldDescriptors(type => !BGLocalizationUglyHacks.IsLocaleField(type));
                var currentField = GetCurrentField(field.fieldType, folders);

                BGNewFieldManager.CurrentField = null;
                BGPopup.Popup("Select type", 800, 600, popup =>
                {
                    BGEditorUtility.Vertical(() =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            GUILayout.FlexibleSpace();
                            GUILayout.Label("Additional parameters", BGStyle.TableName);
                        });
                        BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                        {
                            if (field.addHandler is BGFieldManagerA.AddHandler handler && handler.HasGUI)
                            {
                                handler.OnGui(BGRepo.I.GetMeta(field.Meta.metaName) ?? TempMeta, currentField.FieldType);
                            }
                            else GUILayout.Label("", BGStyle.Editor_label);
                        });
                    }, GUILayout.Height(100));
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        if (BGEditorUtility.Button("Close", 80))
                        {
                            popup.Close();
                            I.Repaint();
                        }
                    });

                    GUILayout.Label("Available field types", BGStyle.TableBack);
                    for (var i = 0; i < folders.Count; i += 1)
                        BGNewFieldManager.ShowFolder(folders[i], 200, currentField, description =>
                        {
                            currentField = description;
                            field.fieldType = description.FieldType;
                            var manager = BGFieldManagerA.GetManager(description.FieldType, true);
                            var addHandler = manager.GetAddHandler();
                            if (addHandler != null)
                            {
                                field.addHandlerTest = () =>
                                {
                                    var repo = new BGRepo(BGRepo.I);
                                    var m = repo.GetMeta(field.Meta.metaName) ?? new BGMetaRow(repo, field.Meta.metaName);
                                    addHandler.AddField(m, field.fieldName, field.fieldType);
                                };
                                field.addHandler = addHandler;
                            }
                            else
                            {
                                field.addHandler = null;
                                field.addHandlerTest = null;
                            }

                            popup.Repaint();
                        });
                }, null, positionProvider);
            }

            public BGMetaEntity TempMeta
            {
                get
                {
                    if (tempMeta != null) return tempMeta;
                    var repo = new BGRepo();
                    tempMeta = new BGMetaRow(repo, "temp");
                    return tempMeta;
                }
            }

            private BGNewFieldManager.FieldDescription GetCurrentField(Type fieldType, List<BGNewFieldManager.FolderWithFieldsDescription> folders)
            {
                return folders.SelectMany(folder => folder.Fields.Where(fieldDescription => fieldType == fieldDescription.FieldType)).FirstOrDefault();
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    GUILayout.Label("Sheet", BGStyle.Editor_label);
                    GUILayout.Label(meta.sheetName, new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.blue } });
                    GUILayout.Label("Meta", BGStyle.Editor_label);
                    meta.metaName = GUILayout.TextField(meta.metaName, BGStyle.Editor_textField, GUILayout.Width(140));
                    BGEditorUtility.Toggle(new GUIContent("Ignored", "If ignored, the table is excluded from import"), meta.disabled, b =>
                    {
                        meta.SetDisabled(b);
                        if (meta.DisabledConfig != null) BGSettingsEditor.FireChange();
                    });
                    GUILayout.Label("Status ", BGStyle.Editor_label);
                    if (meta.disabled) GUILayout.Label("Disabled", new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.blue } });
                    else
                    {
                        var error = meta.Error;
                        if (error == null)
                            GUILayout.Label("Ok (" + (BGRepo.I.HasMeta(meta.metaName) ? "Existing" : "New") + ")",
                                new GUIStyle(BGStyle.Editor_label) { normal = { textColor = new Color(0f, 0.59f, 0f) } });
                        else GUILayout.Label("Error: " + error, new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } });
                    }

                    GUILayout.FlexibleSpace();
                });
            }

            private BGField GetField(string metaName, string fieldName)
            {
                var repoMeta = BGRepo.I.GetMeta(metaName);
                return repoMeta?.GetField(fieldName, false);
            }
        }
    }
}