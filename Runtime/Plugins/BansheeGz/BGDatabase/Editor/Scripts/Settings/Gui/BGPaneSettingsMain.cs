/*
<copyright file="BGPaneSettingsMain.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSettingsMain : BGSettingsViewA
    {
        public const string PaneMain = "Main";
        public const string RepoFileName = "Origine_database.bytes";

        public override int Order => 0;

        public override string Name => PaneMain;

        //        private static readonly string[] allLoaders = {"Resources", "StreamingAssets", "Custom"};
        private static readonly string[] allLoaders = { "Resources", "StreamingAssets", "Custom" }; //, "Custom"};

/*
        private static readonly string CustomMeta = new StringBuilder()
            .AppendLine("fileFormatVersion: 2")
            .AppendLine("guid: " + BGLoaderForRepoCustom.CustomDatabaseGuid)
            .AppendLine("timeCreated: 1555239777")
            .AppendLine("licenseType: Free")
            .AppendLine("TextScriptImporter:")
            .AppendLine("  userData: ")
            .AppendLine("  assetBundleName: ")
            .AppendLine("  assetBundleVariant: ").ToString();
*/

        private GUIStyle okStyle;
        private GUIStyle errorStyle;
        // private GUIStyle highlightStyle;
        private string newRepoResourcesFolder;
        private string newRepoCustomFolder;
        private string newRepoCustomFile;

        private BGScrollView.DefaultScrollView scrollView;
        private int repoLoaderIndex;


        public BGPaneSettingsMain()
        {
            // highlightStyle = new GUIStyle
            // {
            //     normal = { textColor = new Color(0f, 0f, 0.72f) }
            //     // fontStyle = FontStyle.Bold
            // };

            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Status: ");

                    if (BGRepo.Ok && BGSettingsEditor.Ok) GUILayout.Label("Ok!", okStyle);
                    else GUILayout.Label("Error", errorStyle);
                    GUILayout.FlexibleSpace();
                });
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Version: " + BGRepo.Version);
                    GUILayout.Space(4);
                    BGEditorUtility.Label("Build: " + BGRepo.VersionBuild);
                    GUILayout.Space(4);
                    if (BGRepo.Ok && BGSettingsEditor.Ok) BGEditorUtility.Label("Binary format version: " + BGRepo.I.BinaryFormatVersion);
                    GUILayout.FlexibleSpace();
                });

                if (!BGRepo.Ok) BGEditorUtility.MessageField("Database can not be loaded: $", BGRepo.DefaultRepoErrorOnLoad);
                if (!BGSettingsEditor.Ok) BGEditorUtility.MessageField("Editor config can not be loaded: $", BGSettingsEditor.ErrorOnLoad);

                DatabaseFile();
                SettingsFile();

                CreateNewGuiInternal(() => BGEditorUtility.Button("Create", 160));
            }, false, false);
        }

        private void CreateNewGuiInternal(Func<bool> func)
        {
            if (!BGRepo.Ok || !BGSettingsEditor.Ok) return;
            if (!BGRepo.IsFallbackRepo) return;
            CreateNewGui(func);
        }

        private void SettingsFileTools()
        {
            if (!BGRepo.Ok || !BGSettingsEditor.Ok) return;

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Tools: ", 80);

                NewButton("Export for sharing", "[FOR SHARING/DEBUGGING ONLY] Save settings file content in JSON format WITHOUT sensitive data. " +
                                                "WARNING: created file CAN NOT be used for importing data using 'Import (load)' button, it's meant for debugging ONLY", () =>
                {
                    BGEditorUtility.SaveFile("Create safe settings file", null, "Origine_safe_db_settings", "json", path =>
                    {
                        var settingsContent = BGSettingsEditor.SettingsContent;
                        BGSettingsEditorModel mainModel = null;
                        BGEditorSettingsI localizationModel = null;
                        BGSettingsEditor.Load(settingsContent, ref mainModel, ref localizationModel);
                        if (mainModel?.DataSourceList != null && mainModel.DataSourceList.Count > 0)
                        {
                            foreach (var model in mainModel.DataSourceList)
                            {
                                switch (model.DataSource)
                                {
                                    case BGDsFileBased dsFileBased:
                                        dsFileBased.Path = "[sensitive]";
                                        break;
                                    case BGDsGoogleSheets dsGoogleSheets:
                                        dsGoogleSheets.AccessToken = "[sensitive]";
                                        dsGoogleSheets.ApplicationName = "[sensitive]";
                                        dsGoogleSheets.ClientEmail = "[sensitive]";
                                        dsGoogleSheets.ClientId = "[sensitive]";
                                        dsGoogleSheets.ClientSecret = "[sensitive]";
                                        dsGoogleSheets.PrivateKey = "[sensitive]";
                                        dsGoogleSheets.RefreshToken = "[sensitive]";
                                        dsGoogleSheets.SpreadSheetId = "[sensitive]";
                                        dsGoogleSheets.APIKey = "[sensitive]";
                                        break;
                                }
                            }
                        }

                        var safeContent = BGSettingsEditor.GetContent(mainModel, localizationModel);
                        File.WriteAllText(path, safeContent);
                    });
                });
                NewButton("Export (save as)", "Save settings file content in JSON format at custom location", () =>
                {
                    BGEditorUtility.SaveFile("Create settings file", null, "Origine_db_settings", "json", path =>
                    {
                        File.WriteAllText(path, BGSettingsEditor.SettingsContent);
                    });
                });
                NewButton("Import (load)", "Load settings from existing JSON settings file", () =>
                {
                    BGEditorUtility.Confirm("Are you sure? All current settings will be erased", () =>
                    {
                        BGEditorUtility.OpenFile("Load settings file", null, "json", path =>
                        {
                            BGEditorUtility.ExitIf(!File.Exists(path), "Can not open the file because it does not exist");
                            BGSettingsEditor.Load(File.ReadAllText(path));
                            BGSettingsEditor.FireChange();
                        });
                    });
                });
            });
        }

        private void SettingsFile()
        {
            BGEditorUtility.TabPanel("Settings file", () =>
            {
                BGEditorUtility.HelpBox("Settings file is the file, which contains different settings for editing data in Unity Editor, " +
                                        "like export/import jobs, datasources, column widths etc. " +
                                        "This file is not shared among users, each user has his own settings file.", MessageType.Info);

                if (BGSettingsEditor.Ok)
                {
                    /*
                    BGEditorUtility.Horizontal(() =>
                    {
                        EditorGUILayout.LabelField("Editor settings loaded at path", GUILayout.Width(200));
                        EditorGUILayout.SelectableLabel(BGSettingsEditor.RelativePath == null ? BGSettingsEditor.Path : BGSettingsEditor.RelativePath, highlightStyle);
                    });
                    */
                    using (BGUsingEditor.LabelWidth(200))
                    {
                        EditorGUILayout.TextField("Editor settings file:",
                            BGSettingsEditor.RelativePath == null ? BGSettingsEditor.Path : BGSettingsEditor.RelativePath, BGStyle.Editor_textField);

                        if (BGSettingsEditor.Path != null && BGSettingsEditor.Path.Contains("Resources"))
                            BGEditorUtility.HelpBox("It looks like your settings file is under Unity resources folder. " +
                                                    "Settings file may have sensitive information, so it's recommended to move it outside of Resources folder." +
                                                    " Delete exising settings file (or move to different location), press Reload button and choose new custom location", MessageType.Warning);
                    }

                    SettingsFileTools();
                }
                else if (BGRepo.Ok)
                    BGEditorUtility.Horizontal(() =>
                    {
                        var rect = GUILayoutUtility.GetRect(BGEditorUtility.MinRowHeight, BGEditorUtility.MinRowHeight, BGEditorUtility.OptionsMinRect);
                        if (BGEditorUtility.EventIsRepaint) GUI.DrawTexture(rect, BGBinaryResources.BGUpdateAvailable.Texture);
                        BGEditorUtility.Label("Choose an action to fix settings", 200);
                        if (BGEditorUtility.Button("Create at custom location")) BGEditorUtility.CatchException(BGSettingsEditor.CreateFile);
                    });
                else BGEditorUtility.Label("Database was not loaded properly. Fix database error first");
            });
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Learn more about how database files are resolved");
                var buttonPressed = BGEditorUtility.Button(new GUIContent("here", "Open help page in your browser"), 80);
                GUILayout.FlexibleSpace();
                if (buttonPressed) Application.OpenURL("http://www.Origine.com/BGDatabase/Setup/");
            });
            GUILayout.FlexibleSpace();
        }

        private void DatabaseFile()
        {
            //=============================== Database files
            BGEditorUtility.TabPanel("Database file", () =>
            {
                BGEditorUtility.HelpBox("Database file with all data. "
                                        + "This file is shared among all users of your project. "
                                        + "It can be placed under 1) StreamingAssets folder. 2) Resources folders 3) In custom file. "
                    , MessageType.Info);

                if (BGRepo.Ok)
                {
                    var label = "Database path (" + (BGRepo.DefaultRepoLoader != null ? BGRepo.DefaultRepoLoader.Name : "Unknown") + "):";
                    var labelText = BGRepo.DefaultRepoAssetId != 0 ? AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId) : "Unknown";

                    using (BGUsingEditor.LabelWidth((int)BGStyle.Editor_textField.CalcSize(new GUIContent(label)).x))
                    {
                        EditorGUILayout.TextField(label, labelText, BGStyle.Editor_textField);
                    }

                    /*
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Database path ("+(BGRepo.DefaultRepoLoader != null ? BGRepo.DefaultRepoLoader.Name : "Unknown")+"):");
                        EditorGUILayout.SelectableLabel(BGRepo.DefaultRepoAssetId != 0 ? AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId) : "Unknown", highlightStyle);
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Database loader: " + (BGRepo.DefaultRepoLoader != null ? BGRepo.DefaultRepoLoader.Name : "Unknown"), BGStyle.Editor_label);
                    });
                    EditorGUILayout.LabelField("Database loader:", BGRepo.DefaultRepoLoader != null ? BGRepo.DefaultRepoLoader.Name : "Unknown", BGStyle.Editor_label);
                    */

                    if (BGRepo.IsFallbackRepo)
                        BGEditorUtility.HelpBox("You are using default (fallback) repo. Please choose 'Create new database' tab and create your own database!", MessageType.Warning);
                }
                else EditorGUILayout.LabelField("Database is not loaded");
            });

            GUILayout.Space(4);
        }

        public void CreateNewGui(Func<bool> button)
        {
            //=============================== Create new
            BGEditorUtility.Vertical(BGStyle.Pane, () =>
            {
                var newRepoReason = !BGRepo.Ok
                    ? "Database not loaded"
                    : BGRepo.IsFallbackRepo
                        ? "You are using default (fallback) repo."
                        : null;

                if (newRepoReason != null)
                    using (BGUsingEditor.LabelWidth(220))
                    {
                        BGEditorUtility.Vertical(BGStyle.Pane, () =>
                        {
                            BGEditorUtility.HelpBox(newRepoReason + ". Fill in the form below and press on Create button", MessageType.Warning);

                            repoLoaderIndex = EditorGUILayout.Popup("Loader", repoLoaderIndex, allLoaders, BGStyle.Editor_MiniPopup);
                            switch (repoLoaderIndex)
                            {
                                case 0:
                                {
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        newRepoResourcesFolder = EditorGUILayout.TextField(new GUIContent("Database folder (under Resources)", "Should be directly under Resources folder"),
                                            newRepoResourcesFolder, BGStyle.Editor_textField);
                                        if (BGEditorUtility.Button("Choose", 100))
                                            BGEditorUtility.OpenFolderInProject("New Repo", null, s =>
                                            {
                                                ExitIfNewRepoResourcesPathInvalid(s);
                                                newRepoResourcesFolder = s;
                                            });
                                    });
                                    break;
                                }
                                case 1:
                                {
                                    break;
                                }
                                case 2:
                                {
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        newRepoCustomFolder = EditorGUILayout.TextField(new GUIContent("Database folder (under project folder)", "Should be under project folder"),
                                            newRepoCustomFolder, BGStyle.Editor_textField);
                                        if (BGEditorUtility.Button("Choose", 100))
                                            BGEditorUtility.OpenFolderInProject("New Repo", null, s =>
                                            {
                                                ExitIfNewRepoCustomPathInvalid(s);
                                                newRepoCustomFolder = s;
                                            });
                                    });
                                    BGEditorUtility.HelpBox("When custom loader is used- database is not loaded automatically in runtime and needs to be loaded manually from C# script!",
                                        MessageType.Warning);
                                    break;
                                }
                                default:
                                {
                                    throw new BGException("Unsupported loader: " + repoLoaderIndex);
                                }
                            }


                            /*
                            BGEditorUtility.Horizontal(() =>
                            {
                                newSettingsPath = EditorGUILayout.TextField(new GUIContent("Settings file", "Editor settings json file (can be anywhere)"), newSettingsPath,
                                    BGStyle.Editor_textField);
                                if (BGEditorUtility.Button("Choose", 100))
                                {
                                    BGEditorUtility.SaveFile("New settings file", null, "Origine_database_settings.json", "json", s =>
                                    {
                                        newSettingsPath = s;
                                    });
                                }
                            });
                            */

                            //option to create new database
                            if (!button()) return;
                            BGEditorUtility.ExitIf(Application.isPlaying, "Exit playmode before creating database");
                            
                            switch (repoLoaderIndex)
                            {
                                case 0:
                                {
                                    ExitIfNewRepoResourcesPathInvalid(newRepoResourcesFolder);
                                    break;
                                }

                                case 1:
                                {
                                    break;
                                }
                                case 2:
                                {
                                    ExitIfNewRepoCustomPathInvalid(newRepoCustomFolder);
                                    break;
                                }
                            }

                            // ExitIfNewSettingsPathInvalid(newSettingsPath);
                            string repoFile = null;
                            Action postAction = null;
                            Action postAction2 = null;
                            switch (repoLoaderIndex)
                            {
                                case 0:
                                {
                                    var repoRelativePath = Path.Combine(newRepoResourcesFolder, RepoFileName);
                                    repoFile = BGEditorUtility.GetAbsolutePath(repoRelativePath);
                                    break;
                                }

                                case 1:
                                {
                                    repoFile = BGEditorUtility.GetAbsolutePath(BGLoaderForRepoStreamingAssets.AssetPath);
                                    var folder = Path.GetDirectoryName(repoFile);
                                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                                    break;
                                }
                                case 2:
                                {
                                    var repoRelativePath = Path.Combine(newRepoCustomFolder, RepoFileName);
                                    repoFile = BGEditorUtility.GetAbsolutePath(repoRelativePath);
                                    postAction = () =>
                                    {
                                        File.WriteAllText(repoFile + ".meta", $"fileFormatVersion: 2{Environment.NewLine}guid: " + BGLoaderForRepoCustom.CustomDatabaseGuid);
                                    };
                                    postAction2 = BGRepoCustomLocation.LoadDatabaseFromCustomLocation;
                                    break;
                                }
                            }

                            File.WriteAllText(repoFile, "");
                            postAction?.Invoke();

                            var relativePath = BGEditorUtility.GetRelativePath(repoFile);
                            AssetDatabase.ImportAsset(relativePath);
                            postAction2?.Invoke();

                            //experimentation: create settings file
                            try
                            {
                                if (!Directory.Exists(BGSettingsEditor.SettingsFolder)) Directory.CreateDirectory(BGSettingsEditor.SettingsFolder);
                                var dbGuid = AssetDatabase.AssetPathToGUID(relativePath);
                                var filePath = Path.ChangeExtension(Path.Combine(BGSettingsEditor.SettingsFolder, "BGS_" + dbGuid) , "json");
                                File.WriteAllText(filePath, "");
                            }
                            catch(Exception){}
                            
                            BGRepo.Load();

                            BGSettingsEditor.CreateFile();
                            /*
                            BGSettingsEditor.ChangeSettingsLocation(newSettingsPath);

                            //editor setting file
                            if (!File.Exists(newSettingsPath)) File.WriteAllText(newSettingsPath, "");
                            if (BGEditorUtility.PathUnderProject(newSettingsPath))
                            {
                                var settingsRelativePath = BGEditorUtility.GetRelativePath(newSettingsPath);
                                AssetDatabase.ImportAsset(settingsRelativePath);
                            }

                            //reload
                            BGRepo.Load();
                            BGSettingsEditor.Load();
                        */
                        });
                    }
                else BGEditorUtility.HelpBox("Your own database for your project is already created. Choose 'Database files' tab for more information'", MessageType.Info);
            });
        }

        public override void Gui()
        {
            BGEditorUtility.Assign(ref okStyle, () => new GUIStyle(BGStyle.Editor_label)
            {
                normal = { textColor = new Color(0f, 0.72f, 0f) },
                fontStyle = FontStyle.Bold
            });
            BGEditorUtility.Assign(ref errorStyle, () => new GUIStyle(BGStyle.Editor_label)
            {
                normal = { textColor = new Color(0.72f, 0f, 0f) },
                fontStyle = FontStyle.Bold
            });
            
            scrollView.Gui();
        }

        private void NewButton(string buttonText, string description, Action action)
        {
            if (GUILayout.Button(new GUIContent(buttonText, description), BGStyle.Button)) action();

            /*
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button(buttonText, 200)) action();
                EditorGUILayout.LabelField(description);
            });
        */
        }

        private static void ExitIfNewRepoResourcesPathInvalid(string path)
        {
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(path), "Repo folder is not set");
            BGEditorUtility.ExitIf(!"Resources".Equals(new DirectoryInfo(path).Name), "You need to choose Resources directory");
        }

        private static void ExitIfNewRepoCustomPathInvalid(string path)
        {
            BGEditorUtility.ExitIf(Application.isPlaying, "Exit play mode before creating a database!");
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(path), "Repo folder is not set");
            var folderName = new DirectoryInfo(path).Name;
            BGEditorUtility.ExitIf("Resources".Equals(folderName), "Database folder for custom loader can not be Resources folder! Choose another folder");
            BGEditorUtility.ExitIf("StreamingAssets".Equals(folderName), "Database folder for custom loader can not be StreamingAssets folder! Choose another folder");
            BGEditorUtility.ExitIf(File.Exists(Path.Combine(path, RepoFileName)), $"Database file {RepoFileName} already exists under selected folder {path}! Backup and remove existing file");
        }

        /*
        private static void ExitIfNewRepoCustomPathInvalid(string path)
        {
            BGEditorUtility.ExitIfError(string.IsNullOrEmpty(path), "Repo path is not set");
            BGEditorUtility.ExitIfError(!BGEditorUtility.PathUnderProject(path), "You need to chose folder under your Project folder: " + Application.dataPath);
            BGEditorUtility.ExitIfError(File.Exists(path), "File already exists!");
        }
        */

        private static void ExitIfNewSettingsPathInvalid(string path)
        {
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(path), "Settings path is not set");
            BGEditorUtility.ExitIf(!Directory.Exists(Path.GetDirectoryName(path)), "Folder for a settings file does not exist");
        }
    }
}