/*
<copyright file="BGSettingsEditor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SysPath = System.IO.Path;


namespace Origine.BGDatabase.Editor
{
    public static partial class BGSettingsEditor
    {
        public const string NotLoaded = "Editor settings not loaded";
        public const string NotFound = "Editor settings file not found";
        public static string ErrorOnLoad = NotLoaded;


        // private static BGHashtableString2String type2Config = new BGHashtableString2String();
        private static BGSettingsEditorModel mainModel;
        private static BGEditorSettingsI localizationModel;

        public static event Action OnChange;


        public static bool Ok =>
            //                if (ErrorOnLoad != null) Load();
            ErrorOnLoad == null;

        public static bool OkWithLoad
        {
            get
            {
                if (ErrorOnLoad != null) Load();
                return ErrorOnLoad == null;
            }
        }


        public static void FireChange()
        {
            Changed = true;
            OnChange?.Invoke();
        }

        public static BGSettingsEditorModel Model
        {
            get
            {
                if (ErrorOnLoad != null) Load();
                if (mainModel != null) return mainModel;
                mainModel = new BGSettingsEditorModel();
                return mainModel;
            }
        }

        public static T Get<T>() where T : class, BGEditorSettingsI
        {
            if (ErrorOnLoad != null) Load();
            var type = typeof(T);
            if (type == typeof(BGSettingsEditorModel))
            {
                if (mainModel == null) mainModel = new BGSettingsEditorModel();
                return mainModel as T;
            }
            else
            {
                if (localizationModel == null) localizationModel = BGUtil.Create<T>(type, true);
                return localizationModel as T;
            }

            /*
            var model = (T) BGUtil.Get(Type2Model, type);
            if (model == null)
            {
                model = BGUtil.Create<T>(type, true);
                Type2Model[type] = model;
            }

            return model;
        */
        }

        public static string SettingsFolder
        {
            get
            {
                var myDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var backUpFolder = System.IO.Path.Combine(myDocuments, "BGDatabaseSettings");
                return backUpFolder;
            }
        }

        private static string SettingsFileName
        {
            get
            {
                var repoGuid = RepoGuid;
                if (repoGuid == null) return null;
                return System.IO.Path.ChangeExtension("BGS_" + repoGuid, "json");
            }
        }

        public static string RepoGuid
        {
            get
            {
                var assetPath = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);

                if (string.IsNullOrEmpty(assetPath))
                    //try custom location
                    assetPath = AssetDatabase.GUIDToAssetPath(BGLoaderForRepoCustom.CustomDatabaseGuid);
                if (string.IsNullOrEmpty(assetPath)) return null;
                var repoGuid = AssetDatabase.AssetPathToGUID(assetPath);
                return string.IsNullOrEmpty(repoGuid) ? null : repoGuid;
            }
        }

        private static string SettingsFilePath => System.IO.Path.Combine(SettingsFolder, SettingsFileName);

        public static string Path { get; private set; }
        public static string RelativePath { get; private set; }
        public static bool DefaultPathIsUsed { get; private set; }
        public static bool Changed { get; set; }

        public static void Load()
        {
            if (!BGRepo.Ok)
            {
                ErrorOnLoad = "Repo is not loaded";
                return;
            }
//                if (!System.IO.Path.IsPathRooted(filePath)) filePath = BGEditorUtility.GetAbsolutePath(filePath);

            //try to find settings file
            RelativePath = null;
            string settingsContent;
            var needToUpdateLocation = false;
            var needToSave = false;
            var config = DefaultConfig;
            if (config != null)
            {
                settingsContent = config.text;
                Path = BGEditorUtility.GetAbsolutePath(AssetDatabase.GetAssetPath(config));
                DefaultPathIsUsed = true;
            }
            else
            {
                var settingsFilePath = SettingsFilePath;
                if (File.Exists(settingsFilePath)) settingsContent = File.ReadAllText(settingsFilePath);
                else
                {
                    //legacy
                    string filePath;
                    ErrorOnLoad = null;
                    settingsContent = SettingsLoaderLegacy.LoadLegacy(out filePath);
                    if (settingsContent == null || ErrorOnLoad != null)
                    {
                        CreateFile();
                        settingsContent = "";
                        ErrorOnLoad = null;
                    }
                    else needToSave = true;
                }

                Path = settingsFilePath;
                DefaultPathIsUsed = false;
            }

            Load(settingsContent);
            BGColoringSettings.TryToLoad();
            if (needToSave) Save();
        }

        private static string DefaultConfigPath
        {
            get
            {
                if (BGRepo.DefaultRepoAssetId == 0) return null;
                var path = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                if (string.IsNullOrEmpty(path)) return null;
                path = SysPath.ChangeExtension(path, null);
                return path + "_settings";
            }
        }


        private static string DefaultConfigPathWithExtension
        {
            get
            {
                var path = DefaultConfigPath;
                if (string.IsNullOrEmpty(path)) return null;
                path = SysPath.ChangeExtension(path, "json");
                return path;
            }
        }

        private static TextAsset DefaultConfig
        {
            get
            {
                var path = DefaultConfigPathWithExtension;
                if (string.IsNullOrEmpty(path)) return null;
                return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            }
        }

        private static readonly Type localizationModelType = BGUtil.GetType(BGLocalizationEditorUglyHacks.SettingsModelClass);

        private static BGEditorSettingsI NewLocalizationModel
        {
            get
            {
                try
                {
                    return localizationModelType == null ? null : (BGEditorSettingsI)Activator.CreateInstance(localizationModelType);
                }
                catch
                {
                    //ignore
                }

                return null;
            }
        }

        public static void Load(string settingsContent) => Load(settingsContent, ref mainModel, ref localizationModel);

        public static void Load(string settingsContent, ref BGSettingsEditorModel mainSettingsModel, ref BGEditorSettingsI localizationSettingsModel)
        {
            try
            {
                if (string.IsNullOrEmpty(settingsContent))
                {
                    mainSettingsModel = new BGSettingsEditorModel();
                    localizationSettingsModel = NewLocalizationModel;
                }
                else
                {
                    const int deprecationLengthMax = 16;
                    if (settingsContent.Length > deprecationLengthMax && settingsContent.Substring(0, deprecationLengthMax).IndexOf("keys", StringComparison.Ordinal) != -1)
                    {
                        //OLD deprecated content
                        var modelType2Config = JsonUtility.FromJson<BGHashtableString2String>(settingsContent) ?? new BGHashtableString2String();
                        mainSettingsModel = null;
                        localizationSettingsModel = null;
                        foreach (var pair in modelType2Config)
                        {
                            var type = BGUtil.GetType(pair.Key);
                            if (type == null)
                            {
                                Debug.Log(BGUtil.Format("Can not load settings for type $. This settings will be skipped.", pair.Key));
                                continue;
                            }

                            var model = JsonUtility.FromJson(pair.Value, type) as BGEditorSettingsI;
                            if (type == typeof(BGSettingsEditorModel)) mainSettingsModel = model as BGSettingsEditorModel;
                            else localizationSettingsModel = model;
                        }
                    }
                    else
                    {
                        //new format
                        mainSettingsModel = JsonUtility.FromJson<BGSettingsEditorModel>(settingsContent);
                        try
                        {
                            if (localizationModelType != null)
                            {
                                if (!string.IsNullOrEmpty(mainSettingsModel.LocalizationSettings))
                                    localizationSettingsModel = JsonUtility.FromJson(mainSettingsModel.LocalizationSettings, localizationModelType) as BGEditorSettingsI;
                                else localizationSettingsModel = NewLocalizationModel;
                            }
                        }
                        catch
                        {
                            //ignore
                        }
                    }
                }

                ErrorOnLoad = null;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                ErrorOnLoad = BGUtil.Format("Error while loading editor settings: $", e.Message);
                return;
            }
        }

        public static string SettingsContent
        {
            get
            {
                //before save
                mainModel?.BeforeSave();
                localizationModel?.BeforeSave();
                return GetContent(mainModel, localizationModel);
            }
        }

        public static string GetContent(BGSettingsEditorModel mainSettingsModel, BGEditorSettingsI localizationSettingsModel)
        {
            /*
            //OLD deprecated version 
            var modelType2Config = new BGHashtableString2String();
            if (mainSettingsModel != null) modelType2Config[mainSettingsModel.GetType().FullName] = JsonUtility.ToJson(mainSettingsModel);
            if (localizationSettingsModel != null) modelType2Config[localizationSettingsModel.GetType().FullName] = JsonUtility.ToJson(localizationSettingsModel);

            var contents = JsonUtility.ToJson(modelType2Config, true);
            return contents;
        */
            mainSettingsModel.LocalizationSettings = (localizationSettingsModel != null) ? JsonUtility.ToJson(localizationSettingsModel, false) : "";
            var content = JsonUtility.ToJson(mainSettingsModel, true);
            return content;
        }

        public static void Save()
        {
            if (!Ok) throw new BGException("Editor config is not loaded: $", ErrorOnLoad);
            if (string.IsNullOrEmpty(Path)) throw new BGException("Setting file path is null");

            var directory = System.IO.Path.GetDirectoryName(Path);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(Path, SettingsContent);
            if (DefaultPathIsUsed)
            {
                var config = DefaultConfig;
                if (config != null) AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(config));
            }

            Changed = false;
        }

        public static void TextField(string message, string value, Action<string> action, bool fireSettingChange = true)
        {
            BGEditorUtility.TextField(message, value, s =>
            {
                action(s);
                if (fireSettingChange) FireChange();
            });
        }

        public static void TextField(GUIContent message, string value, Action<string> action, bool fireSettingChange = true)
        {
            BGEditorUtility.TextField(message, value, s =>
            {
                action(s);
                if (fireSettingChange) FireChange();
            });
        }

        public static void BoolField(GUIContent message, bool value, Action<bool> action, bool fireSettingChange = true)
        {
            BGEditorUtility.Toggle(message, value, s =>
            {
                action(s);
                if (fireSettingChange) FireChange();
            });
        }

        /*
        public static void ChangeSettingsLocation(string path)
        {
            BGEditorUtility.ExitIf(!BGRepo.Ok, "Can not change settings file location: main database is not loaded");
            var locationKey = SettingsFileLocationKey;
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(locationKey), "Can not change settings file location: main database asset not found");


            BGEditorPrefs.SetString(locationKey, path);
        }
        */


        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        [Serializable]
        public class BGHashtableString2String : BGHashtableForSerialization<string, string>
        {
        }

        private static class SettingsLoaderLegacy
        {
            private static string SettingsFileLocationKey
            {
                get
                {
                    var assetPath = AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId);
                    if (string.IsNullOrEmpty(assetPath)) return null;
                    var repoGuid = AssetDatabase.AssetPathToGUID(assetPath);
                    if (string.IsNullOrEmpty(repoGuid)) return null;
                    return "BGS_" + repoGuid;
                }
            }

            private static string SettingsFileLocation
            {
                get
                {
                    var key = SettingsFileLocationKey;
                    return string.IsNullOrEmpty(key) ? null : BGEditorPrefs.GetString(key);
                }
            }

            public static string LoadLegacy(out string filePath)
            {
                filePath = SettingsFileLocation;
                if (string.IsNullOrEmpty(filePath))
                {
                    // needToUpdateLocation = true;
                    filePath = BGEditorPrefs.SettingsFile;
                    if (string.IsNullOrEmpty(filePath))
                    {
//                    var newConfigPath = BGRepo.DefaultRepoAssetPath + "_settings";
                        var newConfigPath = SysPath.GetFileNameWithoutExtension(BGRepo.DefaultRepoAssetPath) + "_settings";
                        filePath = SysPath.ChangeExtension(SysPath.Combine(Application.dataPath, newConfigPath), "json");
                        if (!File.Exists(filePath))
                        {
                            File.WriteAllText(filePath, "");
                            AssetDatabase.ImportAsset(SysPath.Combine("Assets", SysPath.ChangeExtension(newConfigPath, "json")));
                        }
                    }
                    else
                    {
                        if (!SysPath.IsPathRooted(filePath))
                        {
                            //relative->absolute
                            RelativePath = filePath;
                            if (BGRepo.DefaultRepoAssetId == 0)
                            {
                                ErrorOnLoad = "Can not identify database location- the origin of database is not known!";
                                return null;
                            }

                            var databasePath = BGEditorUtility.GetAbsolutePath(AssetDatabase.GetAssetPath(BGRepo.DefaultRepoAssetId));
                            filePath = SysPath.GetFullPath(SysPath.Combine(SysPath.GetDirectoryName(databasePath), filePath));
                        }
                    }
                }


                if (!File.Exists(filePath))
                {
                    ErrorOnLoad = BGUtil.Format("Editor settings file does not exist at path $. You can change the path at at Settings->Main->Settings file", filePath);
                    return null;
                }

                /*
                if (needToUpdateLocation)
                {
                    var locationKey = SettingsFileLocationKey;
                    if (!string.IsNullOrEmpty(locationKey))
                    {
                        BGEditorPrefs.SetString(locationKey, filePath);
                    }
                }
                */

                return File.ReadAllText(filePath);
            }
        }

        public static void CreateFile()
        {
            var directory = SettingsFolder;
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(SettingsFilePath, "");
            Load();
        }
    }
}