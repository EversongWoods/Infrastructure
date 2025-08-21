/*
<copyright file="BGSplitPaneSync.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneSync : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private static readonly Dictionary<Type, Type> dataSource2Editor = new Dictionary<Type, Type>();

        public static Dictionary<Type, Type> DataSource2Editor
        {
            get
            {
                if (dataSource2Editor.Count == 0)
                    BGEditorUtility.ForEachWithAttribute<BGPaneDs.DSAttribute>(BGUtil.GetAllSubTypes(typeof(BGPaneDs)), (type, attribute) => dataSource2Editor[attribute.DataSourceType] = type);

                return dataSource2Editor;
            }
        }

        private static Type GetEditor(Type datasourceType)
        {
            return DataSource2Editor[datasourceType];
        }

        private BGSyncI jobManager;
        private string newJobName;
        //1 is excel
        private int newJobIndex = 1;
        private BGListViewSync jobsList;
        private BGView selectedJob;

        private BGPaneDs dsPane;
        private string newDsName;
        //1 is excel
        private int newDsIndex = 1;
        private BGListViewDs dsList;
        private BGView selectedDs;

        private BGTabbedView tabbedView;

        public BGSplitPaneSync()
        {
            Init();
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Model.ExportLeftWidth;
        }

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.ExportLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        public override void Reset()
        {
            var selected = jobsList.Selected;
            var selected2 = dsList.Selected;
            Init();
            jobsList.Selected = selected;
            dsList.Selected = selected2;
        }

        private void Init()
        {
            jobsList = new BGListViewSync { OnSelect = model => SetSelectedJob(model?.Id ?? BGId.Empty) };

            jobsList.OnAdd = () =>
            {
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Add a job", 400, 110, popup =>
                {
                    transferFocus.Start();
                    newJobName = EditorGUILayout.TextField("Name", newJobName, BGStyle.Editor_textField);
                    transferFocus.End();

                    var jobTypes = BGSync.Jobs.ConvertAll(BGAttribute.GetName);
                    jobTypes.Sort(string.CompareOrdinal);
                    newJobIndex = EditorGUILayout.Popup("Job Type", newJobIndex, jobTypes.ToArray(), BGStyle.Editor_MiniPopup);
                    if (!GUILayout.Button("Add", BGStyle.Button)) return;

                    var jobTypeName = jobTypes[newJobIndex];
                    var jobType = BGSync.Jobs.Find(type => BGAttribute.GetName(type) == jobTypeName);
                    var model = new BGSyncModel { JobType = jobType.FullName, SyncName = newJobName };
                    BGSettingsEditor.Model.SyncList.Add(model);
                    BGSettingsEditor.FireChange();
                    popup.Close();
                    BGRepoWindow.RepaintInstance();
                    jobsList.Selected = model;
                });
            };
            jobsList.OnDelete = model =>
            {
                BGEditorUtility.Confirm("Are you sure you want to delete the job [" + model.Name + "] ?", () =>
                {
                    BGSettingsEditor.Model.SyncList.Remove(model);
                    BGSettingsEditor.FireChange();
                    BGRepoWindow.RepaintInstance();
                    jobsList.Selected = null;
                    RightView.Delegate = null;
                    selectedJob = null;
                });
            };

            // Datasources
            dsList = new BGListViewDs
            {
                OnSelect = model => SetSelectedDs(model?.Id ?? BGId.Empty)
            };

            dsList.OnAdd = () =>
            {
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Add a data source", 400, 110, popup =>
                {
                    transferFocus.Start();
                    newDsName = EditorGUILayout.TextField("Name", newDsName, BGStyle.Editor_textField);
                    transferFocus.End();

                    var dsNames = BGDataSource.DataSources.ConvertAll(BGAttribute.GetName);
                    dsNames.Sort(string.CompareOrdinal);
                    newDsIndex = EditorGUILayout.Popup("DataSource Type", newDsIndex, dsNames.ToArray(), BGStyle.Editor_MiniPopup);
                    if (!GUILayout.Button("Add", BGStyle.Button)) return;

                    var dateSourceTypeName = dsNames[newDsIndex];
                    var dataSourceType = BGDataSource.DataSources.Find(type => BGAttribute.GetName(type) == dateSourceTypeName);
                    var model = new BGDataSourceModel { Name = newDsName, DataSource = BGUtil.Create<BGDataSource>(dataSourceType, false) };
                    BGSettingsEditor.Model.DataSourceList.Add(model);
                    BGSettingsEditor.FireChange();
                    popup.Close();
                    BGRepoWindow.RepaintInstance();
                    dsList.Selected = model;
                });
            };
            dsList.OnDelete = model =>
            {
                BGEditorUtility.Confirm("Are you sure you want to delete data source [" + model.Name + "] ?", () =>
                {
                    BGSettingsEditor.Model.DataSourceList.Remove(model);
                    BGSettingsEditor.FireChange();
                    BGRepoWindow.RepaintInstance();
                    dsList.Selected = null;
                    RightView.Delegate = null;
                    selectedDs = null;
                });
            };

            tabbedView = new BGTabbedViewCompact(new string[] { "Jobs", "Data Sources" }, new BGView[]
            {
                new DefaultView(jobsList.Gui),
                new DefaultView(dsList.Gui)
            }) { ExpandHeight = true };
            tabbedView.OnChange += () => RightView.Delegate = tabbedView.SelectedTab == 0 ? selectedJob : selectedDs;
            LeftView.Delegate = tabbedView;
        }

        private void SetSelectedDs(BGId id)
        {
            var model = FindDs(id);
            RightView.Delegate = null;
            selectedDs = null;
            if (model?.DataSource == null) return;

            dsPane = BGUtil.Create<BGPaneDs>(GetEditor(model.DataSource.GetType()), false);
            RightView.Delegate = new DefaultView(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    EditorGUILayout.LabelField(model.DataSource == null ? "Model's datasource is null" : model.DataSource.Error,
                        new GUIStyle { fontStyle = FontStyle.Bold, normal = { textColor = Color.red } });

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Name");
                        var newName = GUILayout.TextField(model.Name ?? "", BGStyle.Editor_textField, GUILayout.Width(200));
                        if (!BGUtil.AreEqual(newName, model.Name))
                        {
                            model.Name = newName;
                            BGSettingsEditor.FireChange();
                        }

                        GUILayout.Space(12);
                        BGEditorUtility.Label("Allowed actions");
                        var newActions = (BGDataSource.ActionsTypeEnum)EditorGUILayout.EnumPopup(model.DataSource.ActionsType, BGStyle.Editor_MiniPopup, GUILayout.Width(90));
                        if (newActions != model.DataSource.ActionsType)
                        {
                            model.DataSource.ActionsType = newActions;
                            BGSettingsEditor.FireChange();
                        }

                        GUILayout.FlexibleSpace();
                        // model.Name = EditorGUILayout.TextField("Name", model.Name, BGStyle.Editor_textField);
                        // model.DataSource.ActionsType = (BGDataSource.ActionsTypeEnum) EditorGUILayout.EnumPopup("Allowed actions", model.DataSource.ActionsType, BGStyle.Editor_MiniPopup);
                    });
                    dsPane.Gui();
                });
                // GUILayout.Space(16);
            });
            selectedDs = RightView.Delegate;
            dsPane.Init(model);
            GUIUtility.keyboardControl = 0; //refresh
        }

        private void SetSelectedJob(BGId id)
        {
            var model = BGSettingsEditor.Model.FindJob(id);
            if (model == null)
            {
                RightView.Delegate = null;
                selectedJob = null;
                return;
            }

            var jobType = BGSync.Jobs.Find(type => string.Equals(type.FullName, model.JobType));
            if (jobType == null)
            {
                RightView.Delegate = null;
                selectedJob = null;
                Debug.LogError("Can not find job type " + model.JobType);
                return;
            }

            jobManager = BGUtil.Create<BGSync>(jobType, false);
            /*
            RightView.Delegate = new BGScrollView.DefaultScrollView(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Vertical(() =>
                    {
                        jobManager.Gui();
                    });
                });
            }, false, false);
            */
            // RightView.Delegate = new DefaultView(() => jobManager.Gui());
            RightView.Delegate = new BGScrollView.DefaultScrollView(jobManager.Gui, false, false);
            selectedJob = RightView.Delegate;
            jobManager.Init(model);
            GUIUtility.keyboardControl = 0; //refresh
            GUIUtility.ExitGUI();
        }

        private static BGDataSourceModel FindDs(BGId id)
        {
            return BGSettingsEditor.Model.DataSourceList.Find(model => model.Id == id);
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public void To(BGRepoGuiState state)
        {
            if (jobsList != null)
            {
                var selected = jobsList.Selected;
                state.SyncCurrentId = selected?.Id.ToString();
            }

            if (dsList != null)
            {
                var selected2 = dsList.Selected;
                state.DatasourceCurrentMetaId = selected2?.Id.ToString();
            }

            if (tabbedView != null) state.JobsSelected = tabbedView.SelectedTab == 0;
        }

        public void From(BGRepoGuiState state)
        {
            if (tabbedView == null) return;
            tabbedView.SelectedTab = state.JobsSelected ? 0 : 1;
            if (tabbedView.SelectedTab == 0)
            {
                fromDs(state);
                FromJobs(state);
            }
            else
            {
                FromJobs(state);
                fromDs(state);
            }
        }

        private void fromDs(BGRepoGuiState state)
        {
            if (dsList == null) return;
            var id = state.GetId(state.DatasourceCurrentMetaId);
            try
            {
                if (id != BGId.Empty) dsList.Selected = FindDs(id);
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }

        private void FromJobs(BGRepoGuiState state)
        {
            if (jobsList == null) return;
            var id = state.GetId(state.SyncCurrentId);
            try
            {
                if (id != BGId.Empty) jobsList.Selected = BGSettingsEditor.Model.FindJob(id);
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }
    }
}