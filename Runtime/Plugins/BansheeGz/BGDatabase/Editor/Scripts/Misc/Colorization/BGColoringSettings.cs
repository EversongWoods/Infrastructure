/*
<copyright file="BGColoringSettings.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGColoringSettings
    {
        private static bool dirty;
        private static BGColoringModel model;

        public static bool Enabled => model != null;

        public static BGColoringModel Model => model;

        public static void TryToLoad()
        {
            if (model != null) return;
            if (!BGSettingsEditor.Ok) return;
            var path = FilePath;
            if (string.IsNullOrEmpty(path)) return;
            if (!File.Exists(path)) return;
            Load(File.ReadAllText(path));
        }

        private static string FilePath
        {
            get
            {
                var repoGuid = BGSettingsEditor.RepoGuid;
                if (repoGuid == null) return null;
                var filePath = Path.ChangeExtension("BGS_colors_" + repoGuid, "json");
                return Path.Combine(BGSettingsEditor.SettingsFolder, filePath);
            }
        }

        private static string ModelAsJsonString => JsonUtility.ToJson(model);
        public static bool Dirty => dirty;

        public static void Load()
        {
            if (!BGRepo.Ok) throw new Exception("Repo is not loaded!");
            var path = FilePath;
            if (string.IsNullOrEmpty(path)) throw new Exception("File path is null!");
            if (!File.Exists(path)) throw new Exception($"File {path} does not exist!");
            Load(File.ReadAllText(path));
        }
        
        private static void Load(string content)
        {
            model = JsonUtility.FromJson<BGColoringModel>(content);
            dirty = false;
        }

        public static void Enable()
        {
            var path = FilePath;
            if (string.IsNullOrEmpty(path)) throw new Exception("Can not enable colorization- can not resolve file path");
            if (File.Exists(path)) Load(File.ReadAllText(path));
            else
            {
                if (model == null) model = new BGColoringModel();
                File.WriteAllText(path, ModelAsJsonString);
            }

            BGMetaListItemRendererProvider.Init();
        }

        public static void Disable()
        {
            model = null;
            var path = FilePath;
            if (path != null && File.Exists(path)) File.Delete(path);
            BGMetaListItemRendererProvider.Init();
        }

        public static void MarkDirty()
        {
            dirty = true;
            BGRepoWindow.RepaintInstance();
        }

        public static void Save()
        {
            if (model == null) throw new Exception("Can not save colorization- settings is null!");
            dirty = false;

            model.Trim();
            var path = FilePath;
            if (string.IsNullOrEmpty(path)) throw new Exception("Can not save colorization- can not resolve file path");
            File.WriteAllText(path, ModelAsJsonString);
        }
    }
}