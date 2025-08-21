/*
<copyright file="BGCsv.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// class for dealing with CSV import/export 
    /// </summary>
    public class BGCsv
    {
        /// <summary>
        /// Export data database->csv
        /// </summary>
        public static List<string> Export(ExportRequest request)
        {
            Check(request);
            
            //transfer
            if (request.settings == null || request.settings.Mode == BGMergeModeEnum.Transfer) return Write(request.logger, request.folder, request.repo, GetSeparator(request.separator));
            
            //merge
            var csvRepo = request.settings.NewRepo(request.repo, false);
            Read(request.logger, request.folder, csvRepo, GetSeparator(request.separator), false);
            new BGMergerEntity(new BGLogger(), request.repo, csvRepo, request.settings).Merge();
            return Write(request.logger, request.folder, csvRepo, GetSeparator(request.separator));
        }

        /// <summary>
        /// Import data csv->database
        /// </summary>
        public static void Import(ImportRequest request)
        {
            Check(request);
            BGRepo csvRepo;
            if (request.settings == null || request.settings.Mode == BGMergeModeEnum.Transfer) csvRepo = new BGRepo(request.repo);
            else csvRepo = request.settings.NewRepo(request.repo, false);
            Read(request.logger, request.folder, csvRepo, GetSeparator(request.separator), true);
            new BGMergerEntity(new BGLogger(), csvRepo, request.repo, request.settings).Merge();
        }

        private static void Check(ExportRequest request)
        {
            if (request == null) throw new Exception("Request is null");
            if (request.repo == null) throw new Exception("Repo is null");
            if (request.logger == null) throw new Exception("Logger is null");
            if (request.folder == null) throw new Exception("Request folder is null");
            if (!Directory.Exists(request.folder)) throw new Exception($"Request folder [{request.folder}] does not exist!");
        }

        private static List<string> Write(BGLogger logger, string folder, BGRepo repo, char separator)
        {
            var result = new List<string>();
            logger.Section("Writing repo", () =>
            {
                var resources = new List<Tuple<string, string>>();
                repo.ForEachMeta(meta =>
                {
                    var fields = meta.FindFields();
                    using (var memoryStream = new MemoryStream())
                    {
                        using (var stream = new StreamWriter(memoryStream, Encoding.UTF8))
                        {
                            var row = new List<string>();
                            using (var writer = new CsvFileWriter(stream))
                            {
                                writer.Delimiter = separator;

                                //header
                                row.Add(BGBookInfo.IdHeader);
                                for (var i = 0; i < fields.Count; i++) row.Add(fields[i].Name);
                                writer.WriteRow(row);
                                row.Clear();

                                //rows
                                var countEntities = meta.CountEntities;
                                for (var i = 0; i < countEntities; i++)
                                {
                                    var entity = meta.GetEntity(i);
                                    row.Add(entity.Id.ToString());
                                    for (var j = 0; j < fields.Count; j++) row.Add(BGUtil.ToString(fields[j], entity.Index) ?? "");
                                    writer.WriteRow(row);
                                    row.Clear();
                                }
                            }
                        }

                        logger.AppendLine("Meta $ is processed, $ entities", meta.Name, meta.CountEntities);
                        resources.Add(Tuple.Create(GetMetaFile(folder, meta), Encoding.UTF8.GetString(memoryStream.ToArray())));
                    }
                });

                //check file access permissions
                foreach (var resource in resources)
                    if (!File.Exists(resource.Item1))
                        using (var fs = new FileStream(resource.Item1, FileMode.CreateNew, FileAccess.Write))
                        {
                        }
                    else
                        using (var fs = new FileStream(resource.Item1, FileMode.Open, FileAccess.Write))
                        {
                        }

                //write
                foreach (var resource in resources)
                {
                    File.WriteAllText(resource.Item1, resource.Item2);
                    result.Add(resource.Item1);
                }
            });
            return result;
        }

        private static void Read(BGLogger logger, string folder, BGRepo repo, char separator, bool throwIfNoFileFound)
        {
            logger.Section("Reading repo", () =>
            {
                repo.ForEachMeta(meta =>
                {
                    var file = GetMetaFile(folder, meta);
                    if (!File.Exists(file))
                    {
                        if (throwIfNoFileFound) throw new Exception($"File {file} for meta {meta.Name} is not found!");
                        logger.AppendLine("Meta $ is skipped, $ file not found", meta.Name, file);
                        return;
                    }
                    var row = new List<string>();
                    var fields = new List<Tuple<BGField, int>>();
                    using (var csvReader = new CsvFileReader(new FileStream(file, FileMode.Open)))
                    {
                        csvReader.Delimiter = separator;

                        //header
                        var idIndex = -1;
                        if (!csvReader.ReadRow(row)) return;
                        for (var i = 0; i < row.Count; i++)
                        {
                            var header = row[i];
                            if (header == BGBookInfo.IdHeader) idIndex = i;
                            else
                            {
                                var field = meta.GetField(header, false);
                                if (field == null) continue;
                                fields.Add(Tuple.Create(field, i));
                            }
                        }

                        //fields
                        row.Clear();
                        while (csvReader.ReadRow(row))
                        {
                            BGEntity entity;
                            if (idIndex >= 0)
                            {
                                //no id value with _id column present
                                if (row.Count <= idIndex) continue;
                                //id value is not valid
                                if (!BGId.TryParse(row[idIndex], out var id)) throw new Exception($"Invalid id value {row[idIndex]}");
                                entity = meta.NewEntity(id);
                            }
                            else entity = meta.NewEntity();

                            foreach (var tuple in fields)
                            {
                                if (row.Count <= tuple.Item2) continue;
                                tuple.Item1.FromString(entity.Index, row[tuple.Item2]);
                            }
                            row.Clear();
                        }
                    }
                    logger.AppendLine("Meta $ is processed, $ entities", meta.Name, meta.CountEntities);
                });
            });
        }

        private static char GetSeparator(string separator) => string.IsNullOrEmpty(separator) ? ',' : separator[0];

        private static string GetMetaFile(string folder, BGMetaEntity meta) => Path.ChangeExtension(Path.Combine(folder, meta.Name), "csv");

        public class ExportRequest
        {
            public BGLogger logger;
            public string folder;
            public string separator;
            public BGRepo repo;
            public BGMergeSettingsEntity settings;
        }

        public class ImportRequest : ExportRequest
        {
        }
    }
}