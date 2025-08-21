/*
<copyright file="BGPaneLiveUpdate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLiveUpdate : BGAddonPane<BGAddonLiveUpdate>
    {
        protected override string Description =>
            "Addon tries to read updated Repo information from GoogleSheets/WebServer after repo is loaded. WebGl platform requires special setup.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/LiveUpdate/";

        private BGMergeSettingsEntityEditor mergeSettingsEditor;

        private BGButtonGroup dataSourceTypeButtonGroup;

        private BGButtonGroup DataSourceTypeButtonGroup
        {
            get
            {
                if (dataSourceTypeButtonGroup != null) return dataSourceTypeButtonGroup;

                dataSourceTypeButtonGroup = new BGButtonGroup(
                    new GUIContent("Google API to use", "Each type uses it's own parameters to access GoogleSheets API"), 150, new[]
                    {
                        new GUIContent("Visualization API", "Get data via VisualizationAPI"),
                        new GUIContent("GoogleSheets API", "Recommended DataSource"),
                        new GUIContent("Excel export", "Export data to excel and parse excel file. This is the fastest method if you update several tables")
                    }, new[] { 120, 120, 120 }, null);
                return dataSourceTypeButtonGroup;
            }
        }

        private BGAddonLiveUpdate addon;

        private readonly BGButtonGroup sourceGroup;

        private BGLiveUpdateUrlsTable urlsTable;

        private BGTabbedViewCompact tabbedView;

        public BGTabbedViewCompact TabbedView
        {
            get
            {
                if (tabbedView != null) return tabbedView;
                tabbedView = new BGTabbedViewCompact(new[] { "Data Source", "Parameters", "Merge settings", "Last log" }, new BGView[]
                {
                    new BGScrollView.DefaultScrollView(() =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("Update source", 140);
                            sourceGroup.Gui((int)addon.SourceType);
                        });

                        switch (sourceGroup.Current)
                        {
                            case 0:
                            {
                                BGEditorUtility.TabPanel("Google Sheets parameters", () =>
                                {
                                    //GoogleSheets
                                    var dataSourceType = DataSourceTypeButtonGroup;
                                    dataSourceType.StateChanged = () => addon.DataSourceType = GetCurrentDS(dataSourceType);
                                    dataSourceType.Gui(GetCurrentDSIndex(addon.DataSourceType));

                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        BGEditorUtility.TextField(new GUIContent("Spreadsheet Id", "Spreadsheet Id from Google sheets"), addon.SpreadsheetId,
                                            s => addon.SpreadsheetId = s);
                                        using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(addon.SpreadsheetId)))
                                        {
                                            if (BGEditorUtility.Button(new GUIContent("Open", "Open spreadsheet in your browser"), 100))
                                                Application.OpenURL("https://docs.google.com/spreadsheets/d/" + addon.SpreadsheetId + "/view");
                                        }
                                    });

                                    switch (addon.DataSourceType)
                                    {
                                        case BGAddonLiveUpdate.DataSourceTypeEnum.GoogleSheetsAPI:
                                            BGEditorUtility.TextField(new GUIContent("API key", "API key from Google sheets"), addon.ApiKey,
                                                s => addon.ApiKey = s);
                                            break;
                                        case BGAddonLiveUpdate.DataSourceTypeEnum.VisualizationAPI:
                                            BGEditorUtility.HelpBox(
                                                "This is experimental data source, which does not require API key. It uses Visualization API to read data from GoogleSheets",
                                                MessageType.Info);
                                            break;
                                        case BGAddonLiveUpdate.DataSourceTypeEnum.ExcelExport:
                                            BGEditorUtility.HelpBox(
                                                "This is experimental data source, which does not require API key. It exports data from GoogleSheets to Excel file and read data from excel file",
                                                MessageType.Info);
                                            break;
                                        default:
                                            throw new ArgumentOutOfRangeException();
                                    }
                                });

                                break;
                            }
                            case 1:
                            {
                                //WebServer
                                BGEditorUtility.TabPanel("WebServer parameters", () =>
                                {
                                    urlsTable = urlsTable ?? new BGLiveUpdateUrlsTable(addon.Urls);
                                    urlsTable.Gui();
                                });
                                break;
                            }
                            default:
                            {
                                throw new ArgumentException("sourceGroup.Current");
                            }
                        }
                    }, false, false),
                    new BGScrollView.DefaultScrollView(() =>
                    {
                        BGEditorUtility.DelayedFloatField(
                            new GUIContent("Timeout",
                                "Timeout for web request in seconds (between " + BGAddonLiveUpdate.MinTimeout + " and " + BGAddonLiveUpdate.MaxTimeout + ")"),
                            addon.Timeout, s =>
                            {
                                BGEditorUtility.ExitIf(s < BGAddonLiveUpdate.MinTimeout || s > BGAddonLiveUpdate.MaxTimeout,
                                    "Timeout value should be between " + BGAddonLiveUpdate.MinTimeout + " and " + BGAddonLiveUpdate.MaxTimeout);
                                addon.Timeout = s;
                            });
                        BGEditorUtility.EditorToggle(
                            new GUIContent("Enable manual load",
                                "Enables manual loading mode. Addon will not be executed automatically, " +
                                "you will need to trigger it manually from script by calling BGAddonLiveUpdate.LoadDefault() method"), addon.ManualLoad,
                            b => addon.ManualLoad = b);

                        BGEditorUtility.EditorToggle(new GUIContent("Force asynchronous", "Addon will use asynchronous loading."), addon.ForceAsynchronous,
                            b => addon.ForceAsynchronous = b);
                        if (addon.ForceAsynchronous)
                            BGEditorUtility.HelpBox(
                                "You chose to use 'Force asynchronous', it may require special set up. Read more at addon's documentation page https://www.Origine.com/BGDatabase/Addons/LiveUpdate/",
                                MessageType.Info);

                        BGEditorUtility.EditorToggle(new GUIContent("In Builds only", "Addon will not be executed in Editor, only in builds."),
                            addon.InBuildOnly,
                            b => addon.InBuildOnly = b);

                        BGEditorUtility.EditorToggle(new GUIContent("Apply last data on failure",
                                "Addon caches last successfully loaded data locally and apply it in case loading data fails."),
                            addon.ApplyLastOnFailure, b => addon.ApplyLastOnFailure = b);

                        addon.LogLevel = (BGLiveUpdateLog.LogLevelEnum)EditorGUILayout.EnumPopup(new GUIContent("Log level",
                            "Log level defines how much information will be gathered in Log property during load attempt." +
                            "You can print log information to Unity console by turning 'printLogOnLoad' toggle on " +
                            "OR use this information from code to find out is loading was successful or not"), addon.LogLevel, BGStyle.Editor_MiniPopup);

                        BGEditorUtility.EditorToggle(new GUIContent("Print log to console", "Log will be printed to Unity console."), addon.PrintLogOnLoad,
                            b => addon.PrintLogOnLoad = b);

                        BGEditorUtility.TextField(new GUIContent(
                                "Value resolver type",
                                "Value resolver type is full C# type name. This type should implement Origine.BGDatabase.BGLiveUpdateValueResolver interface." +
                                "Use Resolve method to convert formatted GoogleSheets values to proper format"),
                            addon.ValueResolverType, b => addon.ValueResolverType = b);

                        GUILayout.Space(4);
                        BGEditorUtility.TabPanel("Localization addon integration", () =>
                        {
                            BGEditorUtility.EditorToggle(new GUIContent("Apply on locale change", 
                                    "If data was loaded, apply the last loaded data automatically after locale is changed."), 
                                addon.ApplyOnLocaleChange, b => addon.ApplyOnLocaleChange = b);
                            BGEditorUtility.EditorToggle(new GUIContent("Include only current locale", 
                                    "Exclude all localization fields, except the current locale field on data merge to avoid loading of other locales data"), 
                                addon.ExcludeNonCurrentLocalesOnMerge, b => addon.ExcludeNonCurrentLocalesOnMerge = b);
                        });
                    }, false, false),
                    new DefaultView(() => mergeSettingsEditor.Gui()),
                    new BGScrollView.DefaultScrollView(() => BGEditorUtility.Log(addon.Log.GetLog()), false, false)
                })
                {
                    ExpandHeight = true
                };
                return tabbedView;
            }
        }

        private BGAddonLiveUpdate.DataSourceTypeEnum GetCurrentDS(BGButtonGroup dataSourceType)
        {
            switch (dataSourceType.Current)
            {
                case 0: return BGAddonLiveUpdate.DataSourceTypeEnum.VisualizationAPI;
                case 1: return BGAddonLiveUpdate.DataSourceTypeEnum.GoogleSheetsAPI;
                case 2: return BGAddonLiveUpdate.DataSourceTypeEnum.ExcelExport;
                default:
                    throw new ArgumentOutOfRangeException(nameof(dataSourceType.Current), dataSourceType.Current, "Unsupported DS index");
            }
        }

        private static int GetCurrentDSIndex(BGAddonLiveUpdate.DataSourceTypeEnum ds)
        {
            switch (ds)
            {
                case BGAddonLiveUpdate.DataSourceTypeEnum.GoogleSheetsAPI: return 1;
                case BGAddonLiveUpdate.DataSourceTypeEnum.VisualizationAPI: return 0;
                case BGAddonLiveUpdate.DataSourceTypeEnum.ExcelExport: return 2;
                default:
                    throw new ArgumentOutOfRangeException(nameof(ds), ds, "Unsupported DS index value");
            }
        }

        public BGPaneLiveUpdate()
        {
            sourceGroup = new BGButtonGroup(
                new[] { new GUIContent("GoogleSheet"), new GUIContent("WebServer") },
                new[] { 100, 100 },
                SourceChanged);

            UseScrollView = false;
            if (!enabled) return;

            // var addon = repo.Addons.Get<BGAddonLiveUpdate>();
            // mergeSettingsEditor = new BGMergeSettingsEntityEditor(addon.MergeSettings);
        }

        private void SourceChanged()
        {
            addon.SourceType = (BGLiveUpdateSourceTypeEnum)sourceGroup.Current;
        }

        //================================================================================================
        //                                              Enable
        //================================================================================================


        //================================================================================================
        //                                              Disable
        //================================================================================================
        protected override bool Disable()
        {
            if (mergeSettingsEditor != null)
            {
                var addon = Repo.Addons.Get<BGAddonLiveUpdate>();
                if (addon?.MergeSettings != null)
                {
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                    addon.MergeSettings.ForEachSetting(settings => settings.OnChange -= SettingsChanged);
                }
            }

            mergeSettingsEditor = null;
            return true;
        }


        //================================================================================================
        //                                              Gui
        //================================================================================================

        protected override void GuiEnabled(BGAddonLiveUpdate addon)
        {
            if (mergeSettingsEditor == null)
            {
                var mergeSettings = addon.MergeSettings;
                mergeSettingsEditor = new BGMergeSettingsEntityEditor(mergeSettings)
                {
                    TypesTree =
                    {
                        HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 10,
                        UseScrollView = true
                    }
                };
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
            }

            var error = addon.Error;
            if (error == null) GUILayout.Label("Status ok.", BGStyle.Editor_label);
            else GUILayout.Label("Status error. " + error, BGStyle.Attention);

            this.addon = addon;
            TabbedView.Gui();
            if (!addon.ManualLoad && !addon.InBuildOnly)
                GUILayout.TextField(
                    "LiveUpdate addon can slow down startup time significantly! We recommend to toggle 'In Builds Only' ON as soon as you are sure it works correctly",
                    BGStyle.Attention);
        }


        private void SettingsChanged()
        {
            Repo.Events.FireAnyChange();
        }
    }
}