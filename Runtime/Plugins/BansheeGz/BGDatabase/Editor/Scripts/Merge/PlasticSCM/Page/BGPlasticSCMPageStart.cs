/*
<copyright file="BGPlasticSCMPageStart.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMPageStart : BGMerge3PageStart
    {
        private static readonly BGPlasticSCMState state = BGPlasticSCMState.I;

        private const int FilesPopupHeight = 300;
        private bool stateRefreshing;
        private bool debug;

        private readonly GUIStyle ErrorStyle = new GUIStyle(BGStyle.Editor_label)
        {
            normal =
            {
                textColor = Color.red
            }
        };

        private readonly GUIStyle AttentionStyle = new GUIStyle(BGStyle.Editor_label)
        {
            normal =
            {
                textColor = Color.blue
            }
        };

        private readonly BGButtonGroup customButtonGroup;

        private readonly BGTabbedViewCompact tabbedView;

        private readonly BGScrollView.DefaultScrollView dbScrollView;
        private readonly BGScrollView.DefaultScrollView logScrollView;
        private double updateStarted;

        private bool initialized;
        
        // private readonly BGScrollView.DefaultScrollView scrollView;
        public BGPlasticSCMPageStart(BGMerge3Wizard wizard) : base(wizard)
        {
            // scrollView = new BGScrollView.DefaultScrollView(MyGuiInternal, false,false);
            logScrollView = new BGScrollView.DefaultScrollView(ShowLog, false, false);
            dbScrollView = new BGScrollView.DefaultScrollView(ShowDatabases, false, false);
            tabbedView = new BGTabbedViewCompact(new[] { "Databases", "Log" }, new[]
            {
                new BGView.DefaultView(dbScrollView.Gui),
                new BGView.DefaultView(logScrollView.Gui),
            })
            {
                ExpandHeight = true
            };

            customButtonGroup = new BGButtonGroup(new[]
            {
                new GUIContent("Branch"),
                new GUIContent("Change set"),
                new GUIContent("Label")
            }, new int[] { 60, 80, 60 }, () =>
            {
                state.DB2State.CustomServerAddress = (BGPlasticSCMStateDb2.CustomServerAddressEnum)customButtonGroup.Current;
                state.Outdated = true;
            });

            repoProvider0.UseSettings = false;
            repoProvider2.UseSettings = false;
        }

        private void ShowLog() => EditorGUILayout.TextArea(state.Log.Log, new GUIStyle(BGStyle.Editor_textArea) { richText = true }, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        private void ShowDatabases()
        {
            if (stateRefreshing) return;

            if (state.Exception != null)
            {
                if (!(state.Exception is BGPlasticSCMException)) Debug.LogException(state.Exception);
                state.Exception = null;
            }

            GUILayout.Space(4);
            BGEditorUtility.TabPanel("Database #0", () =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    ShowFiles(state.DB0State.Files);
                    ShowLabelFlat("Change set", "" + state.DB0State.ChangeSet);
                    ShowLabelFlat("Server path", state.DB0State.ServerPath);
                    GUILayout.FlexibleSpace();
                });
                ShowLabel("Branch", "br:/" + state.DB0State.Branch + "@" + state.DB0State.Repo + "@" + state.DB0State.Server);
            });
            BGEditorUtility.TabPanel("Database #1", () =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    ShowFiles(state.DB1State.Files);
                    ShowLabelFlat("Local DB path", state.DB1State.Folder);
                    GUILayout.FlexibleSpace();
                });
                ShowLabel("Changed", state.DB0State.Changed ? "Yes" : "No");
            });
            BGEditorUtility.TabPanel("Database #2", () =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    ShowFiles(state.DB2State.Files);
                    ShowLabelFlat("Change set", "" + state.DB2State.ChangeSet);
                    GUILayout.FlexibleSpace();
                });
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.LabelWithStyle("Server path", state.DB2State.ServerPathOverride ? AttentionStyle : null);
                    BGEditorUtility.Label("(");
                    BoolField(state.DB2State.ServerPathOverride, "override", b => state.DB2State.ServerPathOverride = b);
                    BGEditorUtility.Label("):");
                    if (state.DB2State.ServerPathOverride)
                    {
                        state.DB2State.CustomServerPath = GUILayout.TextField(state.DB2State.RealServerPath, BGStyle.Editor_textField, GUILayout.MinWidth(200));
                    }
                    else
                    {
                        using (BGUsingEditor.DisableGUI(true)) GUILayout.TextField(state.DB2State.RealServerPath, BGStyle.Editor_textField, GUILayout.MinWidth(200));
                    }

                    GUILayout.FlexibleSpace();
                });

                var address = "";
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.LabelWithStyle("Server spec", state.DB2State.ServerAddressOverride ? AttentionStyle : null);
                    BGEditorUtility.Label("(");
                    BoolField(state.DB2State.ServerAddressOverride, "override", b => state.DB2State.ServerAddressOverride = b);
                    BGEditorUtility.Label("):");
                    using (BGUsingEditor.DisableGUI(!state.DB2State.ServerAddressOverride))
                    {
                        customButtonGroup.Current = !state.DB2State.ServerAddressOverride ? (int)BGPlasticSCMStateDb2.CustomServerAddressEnum.Branch : (int)state.DB2State.CustomServerAddress;
                        customButtonGroup.Gui();

                        if (!state.DB2State.ServerAddressOverride) address = ShowBranch();
                        else
                        {
                            switch (state.DB2State.CustomServerAddress)
                            {
                                case BGPlasticSCMStateDb2.CustomServerAddressEnum.Branch:
                                    address = ShowBranch();
                                    break;
                                case BGPlasticSCMStateDb2.CustomServerAddressEnum.Changeset:
                                    TextField("Changeset", state.DB2State.CustomChangeSet, s => state.DB2State.CustomChangeSet = s);
                                    address = "cs:" + state.DB2State.CustomChangeSet + "@" + state.DB0State.Repo + "@" + state.DB0State.Server;
                                    break;
                                case BGPlasticSCMStateDb2.CustomServerAddressEnum.Label:
                                    TextField("Label", state.DB2State.CustomLabel, s => state.DB2State.CustomLabel = s);
                                    address = "lb:" + state.DB2State.CustomLabel + "@" + state.DB0State.Repo + "@" + state.DB0State.Server;
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                        }

                        GUILayout.FlexibleSpace();
                    }
                });

                ShowLabel("Server spec (Plastic SCM format):", address);


                var updateAvailable = state.DB0State.ChangeSet < state.DB2State.ChangeSet;
                var isError = state.Error != null || state.Outdated;
                ShowLabel("Update available", isError
                        ? "Fix the error first ↑"
                        : updateAvailable
                            ? "Yes"
                            : "No",
                    updateAvailable && !isError ? null : ErrorStyle);
            });
        }

        private string ShowBranch()
        {
            TextField(new GUIContent("Branch"), state.DB2State.ServerAddressOverride ? state.DB2State.CustomBranch : state.DB2State.Branch, s => state.DB2State.CustomBranch = s, 160);
            using (BGUsingEditor.DisableGUI(
                    !state.DB2State.ServerAddressOverride
                    || string.IsNullOrEmpty(state.DB0State.Branch)
                    || state.DB0State.Branch.LastIndexOf("/", StringComparison.Ordinal) <= 0
                )
            )
            {
                if (BGEditorUtility.Button(new GUIContent("↑", "Use parent branch (if it's available)")))
                {
                    var endIndex = state.DB0State.Branch.LastIndexOf('/');
                    var startIndex = state.DB0State.Branch.LastIndexOf('/', endIndex - 1, endIndex - 1);
                    if (startIndex < 0) startIndex = 0;
                    state.DB2State.CustomBranch = state.DB0State.Branch.Substring(startIndex, endIndex - startIndex);
                }
            }

            return "br:/" + state.DB2State.Branch + "@" + state.DB0State.Repo + "@" + state.DB0State.Server;
        }

        private void BoolField(bool value, string label, Action<bool> setter)
        {
            var newValue = GUILayout.Toggle(value, label, BGStyle.Editor_Toggle);
            if (newValue == value) return;
            setter(newValue);
            state.Outdated = true;
        }

        private void TextField(string label, string value, Action<string> action) => TextField(new GUIContent(label), value, action);

        private void TextField(GUIContent label, string value, Action<string> action, int width = 100)
        {
            BGEditorUtility.Label(label);
            var newValue = GUILayout.TextField(value, BGStyle.Editor_textField, GUILayout.MinWidth(width));
            if (newValue == value) return;
            action(newValue);
            state.Outdated = true;
        }

        private bool CompareNotNull(string value1, string value2)
        {
            if (string.IsNullOrEmpty(value1)) return true;
            if (string.IsNullOrEmpty(value2)) return true;
            return value1 == value2;
        }

        protected override void MyGui()
        {
            if (!initialized)
            {
                initialized = true;
                stateRefreshing = true;
                UpdateState();
            }
            ShowTheState();
            if (!stateRefreshing) tabbedView.Gui();
        }

        private void ShowTheState()
        {
            if (BGEditorUtility.EventIsLayout) stateRefreshing = state.Running;
            if (stateRefreshing)
            {
                ShowState(true);
                wizard.Window.Repaint();
            }
            else ShowState(false);
        }

        private void ShowState(bool refreshing)
        {
            BGEditorUtility.Horizontal(() =>
            {
                using (BGUsingEditor.DisableGUI(refreshing))
                {
                    if (BGEditorUtility.Button("Refresh state"))
                    {
                        UpdateState();
                        BGEditorUtility.ExitGui();
                    }

                    debug = GUILayout.Toggle(debug,
                        new GUIContent("Debug", "Print all cm commands to Unity console. More messages than the log prints can be displayed when debug is enabled."),
                        BGStyle.Editor_toggle
                    );
                }

                BGEditorUtility.Label("State :");
                string label;
                GUIStyle style;
                if (refreshing)
                {
                    label = "refreshing, please wait";
                    style = AttentionStyle;
                    var dotsNumber = Mathf.CeilToInt((float)(EditorApplication.timeSinceStartup - updateStarted) % 3f);
                    label += new string('.', dotsNumber);
                }
                else
                {
                    if (state.Error != null)
                    {
                        label = "[error]";
                        style = ErrorStyle;
                    }
                    else if (state.Outdated)
                    {
                        label = "[outdated] Press 'Refresh state' button to refresh the state";
                        style = ErrorStyle;
                    }
                    else
                    {
                        label = "[ok]";
                        style = BGStyle.Editor_label;
                    }
                }

                //current state summary
                GUILayout.Label(label, style);

                //error if any
                if (refreshing) GUILayout.Label("");
                //do not access state fields while refreshing! 
                else GUILayout.Label(new GUIContent(state.Error ?? "", state.Error ?? ""), state.Error != null ? ErrorStyle : BGStyle.Editor_label);

                GUILayout.FlexibleSpace();
            });
        }

        private static void ShowFiles(List<string> files)
        {
            BGEditorUtility.Label("Files :");
            var noData = files == null || files.Count == 0;
            using (BGUsingEditor.DisableGUI(noData))
            {
                if (BGEditorUtility.Button($"Show files [{(noData ? "0" : "" + files.Count)}]"))
                {
                    var filesList = new FilesListView(files);
                    BGPopup.Popup("DB files", 400, FilesPopupHeight, popup => filesList.Gui());
                }
            }
        }

        private static void ShowLabel(string label, string value, GUIStyle style = null, Action action = null, bool valueLabelDisabled = false)
        {
            BGEditorUtility.Horizontal(() =>
            {
                ShowLabelFlat(label, value, style, valueLabelDisabled);
                action?.Invoke();
                GUILayout.FlexibleSpace();
            });
        }

        private static void ShowLabelFlat(string label, string value, GUIStyle style = null, bool valueLabelDisabled = false)
        {
            BGEditorUtility.Label(label + " :");
            using (BGUsingEditor.DisableGUI(valueLabelDisabled)) GUILayout.Label(new GUIContent(value, value), style ?? BGStyle.Editor_label);
        }

        private void UpdateState()
        {
            updateStarted = EditorApplication.timeSinceStartup;
            state.Update(debug);
        }

        // private static void ShowText(string label, string value) => EditorGUILayout.TextField(label, value, BGStyle.Editor_textField);

        protected override void StartMerging()
        {
            string folder0 = null;
            string folder2 = null;
            if (BGPlasticSCMException.CatchException(() =>
            {
                BGPlasticSCMException.Throw(state.Running, "Please wait until state is refreshed");
                BGPlasticSCMException.Throw(state.Outdated, "Please update the state because it's outdated");
                BGPlasticSCMException.Throw(state.Error != null, "Please fix all errors before running");
                //this is nonsense, db can be merged without changes
                // BGEditorUtility.Throw(!state.DB0State.Changed, "Local database was not changed");
                BGPlasticSCMException.Throw(state.DB2State.ChangeSet == state.DB0State.ChangeSet, "Database was not changed, Db #2 changeset=Db #0 changeset=" + state.DB2State.ChangeSet);
                BGPlasticSCMException.Throw(state.DB2State.ChangeSet < state.DB0State.ChangeSet,
                    $"Db #2 changeset [{state.DB2State.ChangeSet}] can not be less than Db #0 changeset [{state.DB0State.ChangeSet}]");
                BGPlasticSCMException.Throw(state.DB2State.ServerPathOverride && string.IsNullOrEmpty(state.DB2State.CustomServerPath),
                    "Please enter custom server path (it's required, because server path override option is used)");


                //retrieve DB#0
                EnsureRootTempDir();
                folder0 = NewTempFolder();
                folder2 = NewTempFolder();
                var cli = new BGPlasticSCMCliHelper(BGPlasticSCMStateDbA.ProjectRoot, new BGPlasticSCMStateLog());
                Retrieve(cli, folder0, state.DB0State.Files, state.DB0State.ChangeSet, state.DB0State.ServerPath);
                Retrieve(cli, folder2, state.DB2State.Files, state.DB2State.ChangeSet, state.DB2State.RealServerPath);
            })) return;
            repoProvider0.SetRepoPath(Path.Combine(folder0, BGPlasticSCMConstants.MainDbFileName));
            repoProvider2.SetRepoPath(Path.Combine(folder2, BGPlasticSCMConstants.MainDbFileName));
            base.StartMerging();
        }

        private void Retrieve(BGPlasticSCMCliHelper cli, string folder, List<string> files, int cs, string serverPath)
        {
            foreach (var file in files)
            {
                var newFile = Path.Combine(folder, file);
                var command = $"cm getfile serverpath:{serverPath}/{file}#cs:{cs} --file={newFile}";
                var result = cli.ExecuteWithStringResult(command);
                if (!string.IsNullOrEmpty(result)) throw new Exception($"Can not retrieve a file from Version Control using command [{command}], response is [{result}]");
            }
        }

        //just some random dir name under temp directory
        private string RootTempDir => Path.Combine(Application.temporaryCachePath, "BGDatabaseMergesTemp1111");

        private void EnsureRootTempDir()
        {
            var root = RootTempDir;
            if (!Directory.Exists(root)) Directory.CreateDirectory(root);
            else
            {
                //clean up temp folder
                var dirs = Directory.GetDirectories(root, "db_*", SearchOption.TopDirectoryOnly);
                foreach (var dir in dirs)
                {
                    var dirName = new DirectoryInfo(dir).Name;
                    if (dirName.Length != 25) continue;
                    if (!BGId.TryParse(dirName.Substring(3, 22).Replace("_", "/"), out _)) continue;
                    Directory.Delete(dir, true);
                }
            }
        }

        private string NewTempFolder()
        {
            var root = RootTempDir;
            string folder = null;
            var count = 0;
            while (folder == null || Directory.Exists(folder))
            {
                var folderName = "db_" + BGId.NewId.ToString().Replace("/", "_");
                folder = Path.Combine(root, folderName);
                if (count++ > 10000) throw new Exception("Unable to create unique dir name, attempts count>10000");
            }

            Directory.CreateDirectory(folder);
            return folder;
        }

        private class FilesListView : BGListView<string>
        {
            public FilesListView(List<string> files) : base(null, () => files)
            {
                HeightProvider = () => FilesPopupHeight;
                CustomNameProvider = s => s;
            }
        }
    }
}