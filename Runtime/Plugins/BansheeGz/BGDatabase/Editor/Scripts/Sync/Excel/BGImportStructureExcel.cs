/*
<copyright file="BGImportStructureExcel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGImportStructureExcel
    {
        private string path;
        private readonly BGDsExcel dataSource;
        private BGSyncDataStructure structure;

        public BGImportStructureExcel(BGDsExcel dataSource)
        {
            this.dataSource = dataSource;
        }

        private static BGExcelServiceI ExcelService
        {
            get
            {
                var service = BGDsExcel.Service;
                if (service == null) throw new Exception("Excel plugin is not installed");
                if (!(service is BGExcelDataStructureProvider)) throw new Exception("Excel plugin is outdated");
                return service;
            }
        }

        private string ExcelPath => dataSource == null ? path : dataSource.RealPath;

        public void StartPage()
        {
            if (dataSource != null) Label("Datasource excel file path: ", dataSource.RealPath);
            else
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.TextField(new GUIContent("Excel file path", "File path to excel file"), path, s => path = s);

                    if (BGEditorUtility.Button("Choose a file", 92))
                    {
                        string folder = null;
                        if (!string.IsNullOrEmpty(path))
                            try
                            {
                                folder = Path.GetDirectoryName(path);
                            }
                            catch
                            {
                                //ignore
                            }

                        BGEditorUtility.OpenFile("Open Excel file", folder, "", s =>
                        {
                            path = s;
                        });
                    }
                });

            CheckPlugin();
        }

        public static void Label(string label, string label2)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(label);
                GUILayout.Label(label2, new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.blue } });
                GUILayout.FlexibleSpace();
            });
        }

        public static void CheckPlugin()
        {
            var service = BGDsExcel.Service;
            if (service == null)
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Excel plugin is not installed", BGStyle.Attention);
                    if (BGEditorUtility.Button(new GUIContent("Download", "Open plugin home page in your browser"), 100)) 
                        Application.OpenURL(BGDsExcel.PluginPage);
                });
            else if (!(service is BGExcelDataStructureProvider))
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Excel plugin is outdated", BGStyle.Attention);
                    if (GUILayout.Button(new GUIContent("Download the latest version", "Open plugin home page in your browser"))) 
                        Application.OpenURL(BGDsExcel.PluginPage);
                });
        }

        public BGSyncDataStructure Import()
        {
            var filePath = ExcelPath;
            if (string.IsNullOrEmpty(filePath)) throw new Exception("Path is not set");
            if (!File.Exists(filePath)) throw new Exception("File does not exist, path=" + filePath);
            return Import(BGSyncUtil.ReadFile(new BGLogger(), filePath), BGDsExcel.UseXml(filePath));
        }

        public BGSyncDataStructure Import(byte[] fileContent, bool useXml)
        {
            var logger = new BGLogger();
            return (ExcelService as BGExcelDataStructureProvider).Extract(new BGExcelDataStructureProviderContext()
            {
                logger = logger,
                content = fileContent,
                useXml = useXml,
            });
        }

        public BGLogger LoadData(BGSyncDataStructure structure)
        {
            var logger = new BGLogger();
            var filePath = ExcelPath;
            return LoadData(logger, structure, BGSyncUtil.ReadFile(logger, filePath), BGDsExcel.UseXml(filePath));
        }

        public BGLogger LoadData(BGLogger logger, BGSyncDataStructure structure, byte[] fileContent, bool useXml)
        {
            if (fileContent == null) throw new Exception("File content is null!");

            (ExcelService as BGExcelServiceV2).Import(new BGExcelServiceV2ImportTask
            {
                logger = logger,
                content = fileContent,
                repo = BGRepo.I,
                modelSettingsEntity = structure.GetSetting(BGRepo.I),
                updateNewIds = false,
                transferRowsOrder = false,
                useXml = useXml,
                nameMapConfig = structure.NameConfig
            });
            return logger;
        }
    }
}