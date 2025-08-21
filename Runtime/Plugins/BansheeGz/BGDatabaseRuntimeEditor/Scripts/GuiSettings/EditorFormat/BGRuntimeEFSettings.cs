using System;
using System.IO;
using Origine.BGDatabase.EF;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGRuntimeEFSettings
    {
        private const string MainKey = "Origine.BGDatabase.Editor.BGSettingsEditorModel";

        public static void FireChange()
        {
        }

        public static float MinRowHeight => 22;
        private static BGHashtableString2String type2Config;
        private static BGSettingsEditorModel mainModel;

        public static event Action OnChange;


        public static BGSettingsEditorModel Model => mainModel;
        public static string DefaultFile => Path.Combine(Application.persistentDataPath, "bgdatabase_runtime_settings.json");


        public static void Load(string settingsContent)
        {
            mainModel = null;
            if (!string.IsNullOrEmpty(settingsContent))
            {
                try
                {
                    type2Config = JsonUtility.FromJson<BGHashtableString2String>(settingsContent) ?? new BGHashtableString2String();
                    foreach (var pair in type2Config)
                    {
                        var typeName = pair.Key;

                        if (string.Equals(typeName, MainKey)) mainModel = JsonUtility.FromJson(pair.Value, typeof(BGSettingsEditorModel)) as BGSettingsEditorModel;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            mainModel = mainModel ?? new BGSettingsEditorModel();
        }


        public static void Save(string file)
        {
            if (type2Config == null) type2Config = new BGHashtableString2String();
            if (mainModel != null) type2Config[MainKey] = JsonUtility.ToJson(mainModel);

            var contents = JsonUtility.ToJson(type2Config, true);

            if (string.IsNullOrEmpty(file)) file = DefaultFile;
            File.WriteAllText(file, contents);
        }


        public static void Init(string file, string defaultSettings)
        {
            string content;
            if (!string.IsNullOrEmpty(file))
            {
                content = File.Exists(file) ? File.ReadAllText(file) : defaultSettings;
            }
            else
            {
                content = File.Exists(DefaultFile) ? File.ReadAllText(DefaultFile) : defaultSettings;
            }

            Load(content);
        }

        public static void Reset()
        {
            type2Config = null;
            mainModel = null;
            OnChange = null;
        }

        [Serializable]
        public class BGHashtableString2String : BGHashtableForSerialization<string, string>
        {
        }
    }
}