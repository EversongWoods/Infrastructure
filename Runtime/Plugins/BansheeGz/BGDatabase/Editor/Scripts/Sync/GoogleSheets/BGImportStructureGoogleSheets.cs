/*
<copyright file="BGImportStructureGoogleSheets.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGImportStructureGoogleSheets
    {
        private readonly BGDsGoogleSheets dataSource;
        private string spreadSheetsId;
        private byte[] loadedData;
        private readonly BGButtonGroup loaderType;
        
        private string apiKey;
        private BGGoogleSheetServiceI service;

        public BGImportStructureGoogleSheets(BGDsGoogleSheets dataSource)
        {
            this.dataSource = dataSource;
            loaderType = new BGButtonGroup(
                new[] { new GUIContent("Export spreadsheet as Excel file"), new GUIContent("Google Sheets v4 API") }, new[] { 200, 160 }, () =>
                {
                }
            );
        }

        public void StartPage()
        {
            if (dataSource != null) BGImportStructureExcel.Label("Datasource spreadsheet : ", dataSource.SpreadSheetId);
            else
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.TextField(new GUIContent("Spreadsheet ID", "Google Sheets spreadsheet ID, can be obtained from URL"), spreadSheetsId, s => spreadSheetsId = s);
                    BGPaneDsGHUtils.GetFromUrlButton(s => spreadSheetsId = s);
                });

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Loader");
                loaderType.Gui();
            });

            if (loaderType.Current == 1)
            {
                if (dataSource == null)
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.TextField(new GUIContent("API key", "To access GoogleSheets API v4 you need to provide API key"), apiKey, s => apiKey = s);
                        if (BGEditorUtility.Button(new GUIContent("How to get API key?", "Open help page in your browser"), 150)) 
                            Application.OpenURL("https://developers.google.com/sheets/api/guides/authorizing#APIKey");
                    });
                }
                else
                {
                    var error = dataSource.Error;
                    if (error == null && dataSource.DataSourceType == BGDsGoogleSheets.DataSourceTypeEnum.Anonymous) error = "Anonymous datasource type is not supported- switch to API key.";
                    if (error != null) GUILayout.Label($"DataSource error: {error}", BGStyle.Attention);
                    
                }
            }

            if (loaderType.Current == 0 || dataSource ==null || 
                dataSource.DataSourceType==BGDsGoogleSheets.DataSourceTypeEnum.Anonymous || dataSource.DataSourceType==BGDsGoogleSheets.DataSourceTypeEnum.APIKey)
            {
                BGEditorUtility.HelpBox("IMPORTANT! Google spreadsheet must be public or shared with a link!", MessageType.Warning);
            }
            
            if (loaderType.Current == 0)
            {
                BGEditorUtility.HelpBox("If Excel loader fails- switch to GoogleSheets loader. " +
                                        "Excel loader is fast, requires no credentials, but can produce errors if formulas are used.", MessageType.Warning);
                BGImportStructureExcel.CheckPlugin();
            }
            else CheckPlugin();
        }

        public BGSyncDataStructure Import()
        {
            BGSyncDataStructure result = null;
            loadedData = null;
            var spreadsheet = dataSource == null ? spreadSheetsId : dataSource.SpreadSheetId;

            if (string.IsNullOrEmpty(spreadsheet)) throw new Exception("Spreadsheet ID is not set");

            if (loaderType.Current == 0)
            {
                //Excel file export
                var url = BGLiveUpdateDataSourceExcelExport.GetUrl(spreadsheet);
                new BGLiveUpdateLoaderWebClient(10 * 1000).LoadBinary(new BGLiveUpdateLoaderA.LoadContext(url, new BGLiveUpdateLog(BGLiveUpdateLog.LogLevelEnum.Summary)), 
                    binary =>
                {
                    if (binary.IsError)
                    {
                        var error = binary.Error;
                        if (error.IndexOf("Wrong Local header signature", StringComparison.Ordinal) != -1)
                            error = "Content, downloaded with URL=" + url + ", does not seem to be a valid Excel content. " +
                                    "Please make sure your GoogleSheets spreadsheet is available without logging in (i.e. it's shared)";
                        throw new Exception(error);
                    }

                    loadedData = binary.Result;
                    result = new BGImportStructureExcel(null).Import(loadedData, true);
                });
                if (loadedData == null) throw new Exception("Can not load data: connection timeout");
            }
            else
            {
                //GoogleSheets v4
                BGDsGoogleSheets dataSourceToUse;
                if (dataSource == null)
                {
                    BGEditorUtility.Throw(string.IsNullOrEmpty(apiKey), "API key can not be null");
                    dataSourceToUse = new BGDsGoogleSheets
                    {
                        DataSourceType = BGDsGoogleSheets.DataSourceTypeEnum.APIKey,
                        APIKey = apiKey,
                        SpreadSheetId = spreadSheetsId,
                    };
                }
                else
                {
                    var error = dataSource.Error;
                    BGEditorUtility.Throw(error!=null, "DataSource error: " + error);
                    dataSourceToUse = dataSource;
                }

                service = dataSourceToUse.Service;
                if (!(service is BGGoogleSheetDataStructureProvider dataStructureProvider)) throw new Exception($"Google Sheet plugin is outdated- download the latest package from {BGDsGoogleSheets.PluginPage} page");

                var logger = new BGLogger();
                result = dataStructureProvider.Extract(new BGGoogleSheetDataStructureProviderContext
                {
                    logger = logger,
                    headerRowConfig = dataSourceToUse.HeaderRowConfig
                });
            }
            result?.metas.RemoveAll(data => string.Equals("_dblock_", data.metaName));
            return result;
        }

        public BGLogger LoadData(BGSyncDataStructure structure)
        {
            var logger = new BGLogger();
            if(loaderType.Current==0) return new BGImportStructureExcel(null).LoadData(logger, structure, loadedData, true);
            
            if (service == null) throw new Exception("GoogleSheets service is null!");
            
            (service as BGGoogleSheetServiceV2).Import(new BGGoogleSheetServiceV2ImportTask()
            {
                logger = logger,
                repo = BGRepo.I,
                modelSettingsEntity = structure.GetSetting(BGRepo.I),
                updateNewIds = false,
                transferRowsOrder = false,
                nameMapConfig = structure.NameConfig,
            });
            return logger;
        }
        
        public static void CheckPlugin()
        {
            var service = BGDsGoogleSheets.NotInitiatedService;
            if (service == null)
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Google Sheet plugin is not installed", BGStyle.Attention);
                    if (BGEditorUtility.Button(new GUIContent("Download", "Open plugin home page in your browser"), 100)) 
                        Application.OpenURL(BGDsGoogleSheets.PluginPage);
                });
            else if (!(service is BGGoogleSheetDataStructureProvider))
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Google Sheet plugin is outdated", BGStyle.Attention);
                    if (GUILayout.Button(new GUIContent("Download the latest version", "Open plugin home page in your browser"))) 
                        Application.OpenURL(BGDsGoogleSheets.PluginPage);
                });
        }

    }
}