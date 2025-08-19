/*
<copyright file="BGPaneLiveUpdate.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLiveUpdate : BGAddonPane<BGAddonLiveUpdate>
    {
        protected override string Description => "Addon tries to read updated Repo information from GoogleSheets after repo is loaded. This addon does not work on WebGl.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/LiveUpdate/";

        private BGMergeSettingsEntityEditor mergeSettingsEditor;

        private BGButtonGroup dataSourceTypeButtonGroup;

        public BGButtonGroup DataSourceTypeButtonGroup
        {
            get
            {
                if (dataSourceTypeButtonGroup != null) return dataSourceTypeButtonGroup;

                dataSourceTypeButtonGroup = new BGButtonGroup(new GUIContent("Google API to use", "Each type uses it's own parameters to access GoogleSheets API"), 150, new[]
                {
                    new GUIContent("GoogleSheets API", "Recommended DataSource"),
                    new GUIContent("Visualization API", "Get data via VisualizationAPI"),
                    new GUIContent("Excel export", "Export data to excel and parse excel file. This is the fastest method if you update several tables")
                }, new[] { 120, 120, 120 }, null);
                return dataSourceTypeButtonGroup;
            }
        }

        private BGTabbedViewCompact tabbedView;
        private BGAddonLiveUpdate addon;

        private readonly BGButtonGroup sourceGroup;

        private BGLiveUpdateUrlsTable urlsTable;

        public BGTabbedViewCompact TabbedView
        {
            get
            {
                if (tabbedView != null) return tabbedView;
                tabbedView = new BGTabbedViewCompact(new[] { "Data Source", "Parameters", "Merge settings", "Last log" }, new[]
                {
                    new DefaultView(() =>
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
                                    dataSourceType.StateChanged = () =>
                                    {
                                        addon.DataSourceType = (BGAddonLiveUpdate.DataSourceTypeEnum)dataSourceType.Current;
                                    };
                                    dataSourceType.Gui((int)addon.DataSourceType);

                                    BGEditorUtility.TextField(new GUIContent("Spreadsheet Id", "Spreadsheet Id from Google sheets"), addon.SpreadsheetId, s => addon.SpreadsheetId = s);

                                    switch (addon.DataSourceType)
                                    {
                                        case BGAddonLiveUpdate.DataSourceTypeEnum.GoogleSheetsAPI:
                                            BGEditorUtility.TextField(new GUIContent("API key", "API key from Google sheets"), addon.ApiKey, s => addon.ApiKey = s);
                                            break;
                                        case BGAddonLiveUpdate.DataSourceTypeEnum.VisualizationAPI:
                                            BGEditorUtility.HelpBox("This is experimental data source, which does not require API key. It uses Visualization API to read data from GoogleSheets",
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
                    }),
                    new DefaultView(() =>
                    {
                        BGEditorUtility.DelayedFloatField(
                            new GUIContent("Timeout", "Timeout for web request in seconds (between " + BGAddonLiveUpdate.MinTimeout + " and " + BGAddonLiveUpdate.MaxTimeout + ")"),
                            addon.Timeout, s =>
                            {
                                BGEditorUtility.ExitIf(s < BGAddonLiveUpdate.MinTimeout || s > BGAddonLiveUpdate.MaxTimeout,
                                    "Timeout value should be between " + BGAddonLiveUpdate.MinTimeout + " and " + BGAddonLiveUpdate.MaxTimeout);
                                addon.Timeout = s;
                            });
                        BGEditorUtility.EditorToggle(
                            new GUIContent("Manual load",
                                "Addon will not be executed automatically, " +
                                "you will need to trigger it manually from script by calling  BGRepo.I.Addons.Get<BGAddonLiveUpdate>().Load() method"), addon.ManualLoad,
                            b => addon.ManualLoad = b);

                        BGEditorUtility.EditorToggle(new GUIContent("Force asynchronous", "Addon will use asynchronous loading."), addon.ForceAsynchronous, b => addon.ForceAsynchronous = b);
                        if (addon.ForceAsynchronous)
                            BGEditorUtility.HelpBox(
                                "You chose to use 'Force asynchronous', it may require special set up. Read more at addon's documentation page https://www.Origine.com/BGDatabase/Addons/LiveUpdate/",
                                MessageType.Info);

                        BGEditorUtility.EditorToggle(new GUIContent("In Builds only", "Addon will not be executed in Editor, only in builds."), addon.InBuildOnly, b => addon.InBuildOnly = b);

                        addon.LogLevel = (BGLiveUpdateLog.LogLevelEnum)EditorGUILayout.EnumPopup(new GUIContent("Log level",
                            "Log level defines how much information will be gathered in Log property during load attempt." +
                            "You can print log information to Unity console by turning 'printLogOnLoad' toggle on " +
                            "OR use this information from code to find out is loading was successful or not"), addon.LogLevel, BGStyle.Editor_MiniPopup);

                        BGEditorUtility.EditorToggle(new GUIContent("Print log on load", "Log will be printed to Unity console on load."), addon.PrintLogOnLoad, b => addon.PrintLogOnLoad = b);

                        BGEditorUtility.TextField(new GUIContent(
                                "Value resolver type",
                                "Value resolver type is full C# type name. This type should implement Origine.BGDatabase.BGLiveUpdateValueResolver interface." +
                                "Use Resolve method to convert formatted GoogleSheets values to proper format"),
                            addon.ValueResolverType, b => addon.ValueResolverType = b);
                    }),
                    new DefaultView(() =>
                    {
                        mergeSettingsEditor.Gui();
                    }),
                    new DefaultView(() =>
                    {
                        BGEditorUtility.Log(addon.Log.GetLog());
                    })
                });
                return tabbedView;
            }
        }

        public BGPaneLiveUpdate()
        {
            sourceGroup = new BGButtonGroup(
                new GUIContent[] { new GUIContent("GoogleSheet"), new GUIContent("WebServer") },
                new int[] { 100, 100 },
                SourceChanged);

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
                mergeSettingsEditor = new BGMergeSettingsEntityEditor(mergeSettings);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
                mergeSettings.ForEachSetting(settings => settings.OnChange += SettingsChanged);
            }

            var error = addon.Error;
            if (error == null) BGEditorUtility.HelpBox("Status ok.", MessageType.Info);
            else BGEditorUtility.HelpBox("Status error. " + error, MessageType.Error);

            this.addon = addon;
            TabbedView.Gui();
            if (!addon.ManualLoad && !addon.InBuildOnly)
                GUILayout.TextField("LiveUpdate addon can slow down startup time significantly! We recommend to toggle 'In Builds Only' ON as soon as you are sure it works correctly",
                    BGStyle.Attention);
        }


        private void SettingsChanged()
        {
            Repo.Events.FireAnyChange();
        }
    }
}