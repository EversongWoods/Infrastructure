/*
<copyright file="BGImportStructureWizard.cs" company="Origine">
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
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGImportStructureWizard : EditorWindow, BGWindowWithAttenuation
    {
        private enum StateEnum
        {
            StartPage,
            Extracted,
            Apply
        }

        public const float ButtonHeight = 40;

        public static BGImportStructureWizard I;
        [SerializeField] private StateEnum state;
        [SerializeField] private bool transferData;

        [NonSerialized] private readonly List<BGEXTSyncTable> tables = new List<BGEXTSyncTable>();
        [NonSerialized] private BGImportStructureExcel excelImporter;
        [NonSerialized] private BGImportStructureGoogleSheets googleSheetsImporter;
        [NonSerialized] private BGWizardTransition transition;
        [NonSerialized] private BGSyncDataStructure structure;
        [NonSerialized] private string dataExtractionError;
        [NonSerialized] private bool inited;
        [NonSerialized] private bool useDataSourceSettings;
        [NonSerialized] private BGScrollView.DefaultScrollView loggerView;
        [NonSerialized] private BGDsExcel excelDataSource;
        [NonSerialized] private BGDsGoogleSheets ghDataSource;

        [NonSerialized] private BGButtonGroup dataSourceChooser;
        [NonSerialized] private BGEXTSummaryTable summaryTable;

        public bool Attenuate { get; set; }

        private BGSyncNameMapConfig.BGNameConfigOwner NameMappingConfig
        {
            get
            {
                BGSyncNameMapConfig.BGNameConfigOwner nameConfigOwner = null;
                if (excelDataSource != null) nameConfigOwner = excelDataSource;
                else if (ghDataSource != null) nameConfigOwner = ghDataSource;
                return nameConfigOwner;
            }
        }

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
            excelImporter = new BGImportStructureExcel(excelDataSource);
            googleSheetsImporter = new BGImportStructureGoogleSheets(ghDataSource);
            structure = null;
            dataExtractionError = null;
            this.excelDataSource = excelDataSource;
            this.ghDataSource = ghDataSource;
            this.transferData = transferData;
            useDataSourceSettings = NameMappingConfig != null;
            inited = true;
            dataSourceChooser = new BGButtonGroup(
                new[] { new GUIContent("Excel"), new GUIContent("Google Sheets") }, new[] { 100, 100 }, () =>
                {
                }
            ) { Current = ghDataSource != null ? 1 : 0 };
        }

        private void OnGUI()
        {
            try
            {
                using (BGUsingEditor.DisableGUI(Attenuate))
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
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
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
                    useDataSourceSettings = GUILayout.Toggle(useDataSourceSettings,
                        new GUIContent("Use data source's 'Names mappings' config" + (noDataSource ? " (data source is not used)" : ""),
                            "You can use data source's 'Names mappings' config, if you open this wizard from data source page (Export/Import -> DataSources)." +
                            "Config will be loaded and applied after data is loaded (Step2), and config will be saved after data is applied (Step3)"),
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
                    }, this);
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

            //disabled config
            if (ghDataSource != null) structure.DisabledConfig = ghDataSource.DisabledConfig;
            else if (excelDataSource != null) structure.DisabledConfig = excelDataSource.DisabledConfig;

            //names mapping config
            if (useDataSourceSettings)
            {
                var configOwner = NameMappingConfig;
                if (configOwner?.NameMapConfigEnabled == true) structure.SetNamesConfig(configOwner.NameMapConfig, BGRepo.I);
            }

            for (var i = 0; i < structure.metas.Count; i++)
            {
                var meta = structure.metas[i];
                tables.Add(new BGEXTSyncTable(i, meta));
            }

            summaryTable = new BGEXTSummaryTable(structure, tables);
        }

        private void Extracted()
        {
            BGEditorUtility.Vertical(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    Button("<< Back", () =>
                    {
                        BGEditorUtility.Confirm("Are you sure you want to return to step 1?", () =>
                        {
                            transition = new BGWizardTransition(StartPage, Extracted, true, () => position.width, this);
                            state = StateEnum.StartPage;
                        });
                    });
                    Button("Reread data", () =>
                    {
                        BGEditorUtility.Confirm("Are you sure you want to reread the data (all edits will be lost)?", Import);
                    });
                });

                if (structure == null || dataExtractionError != null || summaryTable == null)
                    BGEditorUtility.HelpBox("Data was not read properly " + (dataExtractionError ?? "")
                                                                          + ". You may need to re-open this window and start wizard again.",
                        MessageType.Error);
                else summaryTable.Gui();

                GUILayout.FlexibleSpace();
                Button("(Step 2/3) Import >>", () =>
                {
                    BGEditorUtility.ExitIf(structure == null, "Data was not extracted. Read data first");
                    BGEditorUtility.ExitIf(structure.ErrorsCount > 0, "All the errors need to be fixed first. View the list of errors on the Summary page");
                    if (!BGEditorUtility.Confirm("Are you sure you want to proceed?")) return;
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

            if (useDataSourceSettings)
            {
                var nameConfigOwner = NameMappingConfig;
                if (nameConfigOwner != null)
                {
                    nameConfigOwner.NameMapConfig = structure.NameConfig;
                    nameConfigOwner.NameMapConfigEnabled = nameConfigOwner.NameMapConfig != null;
                }
                BGSettingsEditor.FireChange();
            }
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
                    BGEditorUtility.HelpBox("Changes were applied to the database. "
                                            + (useDataSourceSettings && NameMappingConfig != null ? "Data source's 'Names mappings' config were updated." : "")
                                            + " Review the changes in BGDatabase window and click 'Save' to apply or 'Reload' to revert", MessageType.Info);
                    loggerView?.Gui();
                }

                GUILayout.FlexibleSpace();

                Button("Close", Close);
            });
        }

        private static void Button(string message, Action action)
        {
            if (!GUILayout.Button(message, new GUIStyle(BGStyle.Button) { fontSize = 17 }, GUILayout.Height(ButtonHeight))) return;
            action();
        }
    }
}