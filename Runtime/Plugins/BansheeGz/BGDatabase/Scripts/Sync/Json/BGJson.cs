/*
<copyright file="BGJson.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        public static void Export(BGRepo repo, string filePath, ExportRequest parameters) => File.WriteAllText(filePath, ExportToString(repo, parameters));

        /// <summary>
        /// Export database to the JSON string 
        /// </summary>
        public static string ExportToString(BGRepo repo, ExportRequest request)
        {
            switch (request.format)
            {
                case BGJsonFormatEnum.Classic:
                    return new BGJsonWriter().Write(repo, request.skipData, request.removeSensitive ? RemoveSensitive : (Action<BGJsonRepoModel>)null, 
                        request.mode, request.metaFilter);
                case BGJsonFormatEnum.CompactRowBased:
                    return new BGJsonCompactWriter().Write(repo, new BGJsonCompactRowBased(), request.skipData, request.removeSensitive,
                        request.mode, request.metaFilter);
                case BGJsonFormatEnum.CompactFieldBased:
                    return new BGJsonCompactWriter().Write(repo, new BGJsonCompactFieldBased(), request.skipData, request.removeSensitive, 
                        request.mode, request.metaFilter);
                default:
                    throw new ArgumentOutOfRangeException(nameof(request.format), request.format, null);
            }
        }

        [Obsolete("Use Export(ExportRequest) instead")]
        public static void Export(BGRepo repo, string filePath, bool skipData = false, bool removeSensitive = false,
            BGJsonFormatEnum format = BGJsonFormatEnum.Classic) => Export(repo, filePath, new ExportRequest
        {
            skipData = skipData,
            removeSensitive = removeSensitive,
            format = format,
        });

        [Obsolete("Use ExportToString(ExportRequest) instead")]
        public static string ExportToString(BGRepo repo, bool skipData = false, bool removeSensitive = false,
            BGJsonFormatEnum format = BGJsonFormatEnum.Classic) => ExportToString(repo, new ExportRequest
        {
            skipData = skipData,
            removeSensitive = removeSensitive,
            format = format,
        });

        /// <summary>
        /// Import database from JSON file 
        /// </summary>
        public static void Import(BGRepo repo, string filePath, ImportRequest request) => BGSyncUtil.ReadFile(request.logger, filePath,
            content => ImportFromString(repo, System.Text.Encoding.UTF8.GetString(content), request));

        /// <summary>
        /// Import database from JSON string 
        /// </summary>
        public static void ImportFromString(BGRepo repo, string jsonContent, ImportRequest request)
        {
            repo.Transaction(() =>
            {
                repo.Addons.Clear();

                BGRepo jsonRepo;
                switch (request.format)
                {
                    case BGJsonFormatEnum.Classic:
                        jsonRepo = new BGJsonReader(jsonContent, request.skipData, request.mode).Repo;
                        break;
                    case BGJsonFormatEnum.CompactRowBased:
                        jsonRepo = new BGJsonCompactReader(jsonContent, new BGJsonCompactRowBased(), request.skipData, request.mode).Repo;
                        break;
                    case BGJsonFormatEnum.CompactFieldBased:
                        jsonRepo = new BGJsonCompactReader(jsonContent, new BGJsonCompactFieldBased(), request.skipData, request.mode).Repo;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(request.format), request.format, null);
                }

                if (request.mode == BGJsonTransferModeEnum.Full)
                {
                    repo.Addons.AddFrom(jsonRepo.Addons);
                    repo.Merge(jsonRepo);
                }
                else
                {
                    var settings = new BGMergeSettingsEntity { AddMissing = false, RemoveOrphaned = false, UpdateMatching = false };
                    repo.ForEachMeta(meta =>
                    {
                        if (request.metaFilter != null && !request.metaFilter.IsMetaIncluded(meta.Id)) return;
                        var metaSettings = settings.Ensure(meta.Id);
                        metaSettings.AddMissing = metaSettings.RemoveOrphaned = metaSettings.UpdateMatching = true;
                    });
                    repo.Merge(jsonRepo, settings);
                }
            });
        }

        [Obsolete("Use Import(ImportRequest) instead")]
        public static void Import(BGLogger logger, BGRepo targetRepo, string filePath, bool skipData = false,
            BGJsonFormatEnum format = BGJsonFormatEnum.Classic) =>
            Import(targetRepo, filePath, new ImportRequest
            {
                logger = logger,
                skipData = skipData,
                format = format,
            });

        /// <summary>
        /// Import database from JSON string 
        /// </summary>
        [Obsolete("Use ImportFromString(ImportRequest) instead")]
        public static void ImportFromString(BGLogger logger, BGRepo targetRepo, string jsonContent, bool skipData = false,
            BGJsonFormatEnum format = BGJsonFormatEnum.Classic) => ImportFromString(targetRepo, jsonContent, new ImportRequest
        {
            logger = logger,
            skipData = skipData,
            format = format,
        });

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

        public class ExportRequest
        {
            public bool skipData;
            public bool removeSensitive;
            public BGJsonFormatEnum format;

            public BGJsonTransferModeEnum mode;
            public MetaFilter metaFilter;
        }

        public class ImportRequest : ExportRequest
        {
            public BGLogger logger;
        }

        public interface MetaFilter
        {
            bool IsMetaIncluded(BGId metaId);
        }
    }
}