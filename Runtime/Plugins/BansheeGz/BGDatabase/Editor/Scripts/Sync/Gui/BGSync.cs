/*
<copyright file="BGSync.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGSync : BGSyncI, BGConfigurableI
    {
        private static readonly List<Type> jobs = new List<Type>();

        private const int LogTab = 2;
        public bool DoNotShowConfirmation;

        protected class SyncDescriptor : BGAttribute
        {
        }


        private List<BGDataSourceModel> AllDataSources()
        {
            var targetType = TypeOfDataSource;
            return BGSettingsEditor.Model.DataSourceList.FindAll(model => model.DataSource.GetType() == targetType);
        }

        public abstract Type TypeOfDataSource { get; }

        protected BGId dataSourceId;
        private int dataSourceIndex;

        protected bool updateNewIds = true;
        protected bool transferRowsOrder;
        protected bool printWarnings;
        protected BGSyncModel Model;
        private GUIStyle errorStyle;
        private BGTabbedView tabbed;
        private BGButtonEffect buttonEffect;

        private BGMergeSettingsEntityEditor mergeSettingsEntityEditor;

        private BGDataSource.ActionsTypeEnum allowedActions;
        //        private BGMergeSettingsMetaEditor mergeSettingsMetaEditor;
//        private BGTabbedView tabbedSettings;

        protected BGDataSourceModel DataSourceModel
        {
            get
            {
                var stringId = dataSourceId.ToString();
                return BGSettingsEditor.Model.DataSourceList.FirstOrDefault(source => string.Equals(source.Id.ToString(), stringId));
            }
        }

        protected virtual string Error
        {
            get
            {
                var model = DataSourceModel;
                if (model == null) return "Datasource is not defined";
                if (model.DataSource == null) return "Datasource is null";
                var dataSourceError = model.DataSource.Error;
                if (!string.IsNullOrEmpty(dataSourceError)) return "DataSource [" + model.Name + "] error: " + dataSourceError;

                if (model.DataSource.RequireMergeSettings)
                {
                    var settings = Model.SettingsEntity;
                    if (settings == null) return "Settings are null";
                    if (settings.Mode == BGMergeModeEnum.Merge && settings.CountIncluded(BGRepo.I) == 0)
                        return "You did not include any meta to 'Merge settings'. " +
                               "'Merge settings' can be found in BGDatabase window under 'Export/Import'->Jobs->Merge Settings tab";
                }

                return null;
            }
        }

        public static List<Type> Jobs
        {
            get
            {
                if (jobs.Count == 0) jobs.AddRange(BGUtil.GetAllSubTypes(typeof(BGSync)));
                return jobs;
            }
        }

        protected virtual bool SupportIdUpdates => true;
        protected virtual bool SupportRowsSort => true;

        public virtual void Init(BGSyncModel model)
        {
            Model = model;
            dataSourceId = string.IsNullOrEmpty(model.DataSourceId) ? BGId.Empty : new BGId(model.DataSourceId);
            updateNewIds = model.UpdateIdsOnImport;
            transferRowsOrder = model.TransferRowsOrder;
            printWarnings = model.PrintWarnings;
            allowedActions = model.ActionsType;


            var supportSettings = BGEditorUtility.GetAttribute<BGDataSource.Descriptor>(TypeOfDataSource).SupportSettings;
            if (supportSettings) mergeSettingsEntityEditor = new BGMergeSettingsEntityEditor(Model.SettingsEntity)
            {
                HideHeader = true,
                TypesTree =
                {
                    HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - 67,
                    UseScrollView = true,
                }
            };
//                mergeSettingsMetaEditor = new BGMergeSettingsMetaEditor(Model.SettingsMeta);
/*
                tabbedSettings = new BGTabbedView(new[] {"Entities", "Metas"}, new BGView[]
                {
                    new BGView.DefaultView(() =>
                    {
                        BGEditorUtility.Toggle("Update Ids on Import", updateNewIds, b =>
                        {
                            updateNewIds = b;
                            Save();
                        });
                        mergeSettingsEntityEditor.Gui();
                    }),
                    new BGView.DefaultView(() => { mergeSettingsMetaEditor.Gui(); }),
                });
*/


            if (model.Settings != null) ConfigFromString(Model.Settings);

            tabbed = new BGTabbedViewCompact(new[] { "Parameters", "Merge Settings", "Log" }, new BGView[]
            {
                new BGView.DefaultView(() =>
                {
                    BGEditorUtility.DelayedTextField("Name", Model.SyncName, s =>
                    {
                        Model.SyncName = s;
                        BGSettingsEditor.FireChange();
                    });


                    var allDataSources = AllDataSources();
                    if (dataSourceId != BGId.Empty)
                    {
                        var stringId = dataSourceId.ToString();
                        dataSourceIndex = allDataSources.FindIndex(0, source => string.Equals(source.Id.ToString(), stringId));
                    }
                    else dataSourceIndex = -1;

                    if (dataSourceIndex == -1) dataSourceIndex = 0;
                    else dataSourceIndex++;

                    //get list options
                    var displayedOptionsList = new List<string> { "None" };
                    displayedOptionsList.AddRange(allDataSources.ConvertAll(ds => ds.Name));

                    BGEditorUtility.TabPanel("Datasource", () =>
                    {
                        BGEditorUtility.Popup("DataSource", dataSourceIndex, displayedOptionsList.ToArray(), index =>
                        {
                            dataSourceId = index == 0 ? BGId.Empty : allDataSources[index - 1].Id;
                            Save();
                        });

                        DataSourceDetails();
                    });
                    if (mergeSettingsEntityEditor != null)
                    {
                        if (SupportIdUpdates)
                        {
                            BGEditorUtility.Toggle(new GUIContent(
                                "Update Ids on Import (turn this on if you adding new rows with empty ids)",
                                "If you add rows in external sources (e.g. in Excel or GoogleSheets), leave their ids empty and turn this on to auto-fill ids on import"
                            ), updateNewIds, b =>
                            {
                                updateNewIds = b;
                                Save();
                            });
                        }

                        if (SupportRowsSort)
                        {
                            BGEditorUtility.Toggle(new GUIContent(
                                "Transfer rows order",
                                "Reorder target rows in exactly the same order as source rows"
                            ), transferRowsOrder, b =>
                            {
                                transferRowsOrder = b;
                                Save();
                            });
                        }

                        BGEditorUtility.Toggle(new GUIContent(
                            "Print warnings to console",
                            "Print all the warnings directly to Unity console"
                        ), printWarnings, b =>
                        {
                            printWarnings = b;
                            Save();
                        });
                    }
                    else BGEditorUtility.HelpBox("This DataSource type do not support merge settings. This means data will be replaced without any merging", MessageType.Info);
                    
                    //allowed actions 
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Allowed actions", 130);
                        var newActions = (BGDataSource.ActionsTypeEnum)EditorGUILayout.EnumPopup(allowedActions, BGStyle.Editor_MiniPopup, GUILayout.Width(90));
                        if (newActions != allowedActions)
                        {
                            allowedActions = newActions;
                            model.ActionsType = newActions;
                            BGSettingsEditor.FireChange();
                        }
                    });
 
                }),
                new BGView.DefaultView(() =>
                {
                    if (mergeSettingsEntityEditor == null) BGEditorUtility.HelpBox("This data source type does not support merge settings", MessageType.Info);
                    else mergeSettingsEntityEditor.Gui();
                }),
                new BGScrollView.DefaultScrollView(() =>
                {
                    //logs
                    BGEditorUtility.Log(Model.Log);
                }, false, false)
            }) { ExpandHeight = true };
        }

        protected virtual bool RequirePlugin(out string url, out bool pluginInstalled)
        {
            url = null;
            pluginInstalled = false;
            return false;
        }

        public void Gui()
        {
            //correct number of included tables
            if (mergeSettingsEntityEditor != null) tabbed.Options[1].text = "Merge Settings [" + mergeSettingsEntityEditor.Settings.CountIncluded(BGRepo.I) + "]";
            if (Model?.Log != null)
            {
                GUIContent logHeaderContent;
                if (Model.WarningCount == 0) logHeaderContent = new GUIContent("Log (" + Model.LastRunTime + ")");
                else logHeaderContent = new GUIContent("Log (" + Model.LastRunTime + ") " + Model.WarningCount + " warnings", BGBinaryResources.BGUpdateAvailable.Texture);
                tabbed.Options[LogTab] = logHeaderContent;
            }
            else tabbed.Options[LogTab].text = "Log (empty)";


            //error
            var disabled = false;
            var error = Error;
            BGEditorUtility.Assign(ref errorStyle, () => new GUIStyle { fontStyle = FontStyle.Bold, normal = { textColor = Color.red } });
            if (!string.IsNullOrEmpty(error)) GUILayout.Label(error, errorStyle);
            else
            {
                if (RequirePlugin(out var url, out var pluginInstalled) && !pluginInstalled)
                {
                    disabled = true;
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Please download and install the latest version of the following plugin before running tasks", errorStyle);
                        if (BGEditorUtility.Button(new GUIContent("Download", "Open plugin home page in your browser"))) Application.OpenURL(url);
                        GUILayout.FlexibleSpace();
                    });
                }
            }

            bool exportDisabled;
            bool importDisabled;
            var model = DataSourceModel;
            var dataSource = model?.DataSource;
            if (dataSource != null)
            {
                exportDisabled = !dataSource.IsExportAllowed || !BGDataSource.ExportAllowed(allowedActions);
                importDisabled = !dataSource.IsImportAllowed || !BGDataSource.ImportAllowed(allowedActions);
            }
            else
            {
                exportDisabled = !BGDataSource.ExportAllowed(allowedActions);
                importDisabled = !BGDataSource.ImportAllowed(allowedActions);
            }


            BGEditorUtility.Horizontal(() =>
            {
                using (BGUsingEditor.DisableGUI(disabled || exportDisabled))
                {
                    //export
                    if (BGEditorUtility.Button((!disabled && exportDisabled) ? "   Export [disabled]" : "   Export   ")) RunNoConfirm(RunExport, true);
                    buttonEffect?.Process(ref buttonEffect, 0, GUILayoutUtility.GetLastRect());
                    GUILayout.FlexibleSpace();
                }

                //pinned
                var isPinned = false;
                var pinnedIdStr = BGSettingsEditor.Model.PinnedSync;
                if (!string.IsNullOrEmpty(pinnedIdStr))
                {
                    var pinnedId = BGId.Parse(pinnedIdStr);
                    if (!pinnedId.IsEmpty && pinnedId == Model.Id) isPinned = true;
                }

                var pinned = GUILayout.Toggle(isPinned, "↑ Pin to toolbar ↑", BGStyle.Editor_toggle);
                if (pinned != isPinned)
                {
                    BGSettingsEditor.Model.PinnedSync = pinned ? Model.Id.ToString() : null;
                    BGSettingsEditor.FireChange();
                    BGEditorUtility.ExitGui();
                }

                using (BGUsingEditor.DisableGUI(disabled || importDisabled))
                {
                    //import
                    GUILayout.FlexibleSpace();
                    if (BGEditorUtility.Button((!disabled && importDisabled) ? "   Import [disabled]" : "   Import   ")) RunNoConfirm(RunImport, false);
                    buttonEffect?.Process(ref buttonEffect, 1, GUILayoutUtility.GetLastRect());
                }
            });
            GUILayout.Space(2);
            tabbed.Gui();
        }

        private void RunNoConfirm(Action<BGLogger> action, bool isExport)
        {
            DoNotShowConfirmation = true;
            Run(action, () =>
            {
                buttonEffect?.Dispose();
                buttonEffect = new BGButtonEffect(BGRepoWindow.Instance, isExport ? 0 : 1);
            });
        }

        private void Run(Action<BGLogger> action, Action onFinished, Action onSuccess = null, Action onFailure = null)
        {
            var error = Error;
            BGEditorUtility.ExitIf(!string.IsNullOrEmpty(error), error);

            if (Model.SettingsEntity.Mode == BGMergeModeEnum.Transfer)
                BGEditorUtility.Confirm("You chose Transfer mode, which will erase all existing data! Are you sure you want to continue?", () =>
                {
                    RunInternal(action, onFinished, onSuccess, onFailure);
                });
            else RunInternal(action, onFinished, onSuccess, onFailure);
        }

        private void RunInternal(Action<BGLogger> action, Action onFinished, Action onSuccess = null, Action onFailure = null)
        {
            var logger = new BGLogger(true);
            BGEditorUtility.RunWithProgressBar(() =>
                {
                    logger.AppendLine("Job started at $", DateTime.Now);
                    logger.AppendLine("Mode $", Model.SettingsEntity.Mode);

                    action(logger);
                    logger.AppendLine("Job finished ok at $", DateTime.Now);
                },
                () =>
                {
                    Model.Log = logger.Log;
                    Model.LastRunTime = DateTime.Now.ToString("h:mm:ss");
                    Model.WarningCount = logger.Warnings;
                    onFinished?.Invoke();
                },
                () =>
                {
                    onSuccess?.Invoke();
                    if (!DoNotShowConfirmation) BGEditorUtility.ExitOk("Finished ok. View Log for details");
                },
                (e, m) =>
                {
                    onFailure?.Invoke();
                    BGEditorUtility.Exit("Error: $. View Log for details", m);
                },
                BGRepoWindow.Active ? BGRepoWindow.Instance : null
            );
        }

        public virtual string ConfigToString()
        {
            return null;
        }

        public virtual void ConfigFromString(string config)
        {
        }


        protected void Save()
        {
            Model.Settings = ConfigToString();
            Model.DataSourceId = dataSourceId == BGId.Empty ? null : dataSourceId.ToString();
            Model.UpdateIdsOnImport = updateNewIds;
            Model.TransferRowsOrder = transferRowsOrder;
            Model.PrintWarnings = printWarnings;
            BGSettingsEditor.FireChange();
        }

        protected abstract void DataSourceDetails();


        public abstract void RunExport(BGLogger logger);
        public abstract void RunImport(BGLogger logger);

        public abstract void Open();

        public static void RunTask(BGSyncModel model, bool isExport, Action onFinished = null, Action onSuccess = null, Action onFailure = null)
        {
            var jobManager = GetJobManager(model);
            jobManager.DoNotShowConfirmation = true;
            jobManager.Run(isExport ? (Action<BGLogger>)jobManager.RunExport : jobManager.RunImport, onFinished, onSuccess, onFailure);
        }

        public static void Open(BGSyncModel model)
        {
            var jobType = Jobs.Find(type => string.Equals(type.FullName, model.JobType));
            BGEditorUtility.ExitIf(jobType == null, "Can not find job type " + model.JobType);
            var jobManager = GetJobManager(model);
            jobManager.Open();
        }

        private static BGSync GetJobManager(BGSyncModel model)
        {
            var jobType = Jobs.Find(type => string.Equals(type.FullName, model.JobType));
            BGEditorUtility.ExitIf(jobType == null, "Can not find job type " + model.JobType);
            var jobManager = BGUtil.Create<BGSync>(jobType, false);
            jobManager.Init(model);
            return jobManager;
        }
    }
}