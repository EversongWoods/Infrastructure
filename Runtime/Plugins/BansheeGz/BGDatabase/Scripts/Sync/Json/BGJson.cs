/*
<copyright file="BGJson.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.IO;

namespace Origine.BGDatabase
{
    /// <summary>
    /// class for dealing with JSON import/export 
    /// </summary>
    public static partial class BGJson
    {
        /// <summary>
        /// Export database to the JSON file 
        /// </summary>
        public static void Export(BGRepo repo, string path, bool skipData = false, bool removeSensitive = false) => File.WriteAllText(path, ExportToString(repo, skipData, removeSensitive));

        /// <summary>
        /// Export database to the JSON string 
        /// </summary>
        public static string ExportToString(BGRepo repo, bool skipData = false, bool removeSensitive = false) =>
            new BGJsonWriter().Write(repo, skipData, removeSensitive ? RemoveSensitive : (Action<BGJsonRepoModel>)null);

        /// <summary>
        /// Import database from JSON file 
        /// </summary>
        public static void Import(BGLogger logger, BGRepo targetRepo, string path, bool skipData = false)
        {
            BGSyncUtil.ReadFile(logger, path, content => ImportFromString(logger, targetRepo, System.Text.Encoding.UTF8.GetString(content), skipData));
        }

        /// <summary>
        /// Import database from JSON string 
        /// </summary>
        public static void ImportFromString(BGLogger logger, BGRepo targetRepo, string jsonContent, bool skipData = false)
        {
            targetRepo.Transaction(() =>
            {
                targetRepo.Addons.Clear();

                var repo = new BGJsonReader(jsonContent, skipData).Repo;

                targetRepo.Addons.AddFrom(repo.Addons);
                targetRepo.Merge(repo);
            });
        }

        //remove sensitive information
        private static void RemoveSensitive(BGJsonRepoModel model)
        {
            if (model?.Addons == null) return;
            if (model.Addons.Count == 0) return;

            model.Addons.ForEach(addon =>
            {
                if (addon.Type != typeof(BGAddonLiveUpdate).FullName) return;
                addon.Config = "{\"content\" : \"[sensitive]\"}";
            });
        }
    }
}