/*
<copyright file="BGExcelService.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    [BGPlugin(Version = "1.10")]
    public class BGExcelService : BGExcelServiceI, BGExcelServiceV2, BGExcelServiceV3, BGExcelDataStructureProvider
    {
        //====================== v1
        public byte[] Import(BGLogger logger, byte[] content,
            BGRepo repo, BGMergeSettingsEntity modelSettingsEntity, BGMergeSettingsMeta mergeSettingsMeta, bool updateNewIds, bool transferRowsOrder, bool useXml)
        {
            return new BGExcel(logger, repo, modelSettingsEntity, mergeSettingsMeta).Import(content, updateNewIds, useXml, transferRowsOrder);
        }

        public byte[] Export(BGLogger logger, byte[] content,
            BGRepo repo, BGMergeSettingsEntity modelSettingsEntity, BGMergeSettingsMeta mergeSettingsMeta, bool transferRowsOrder, bool useXml)
        {
            return new BGExcel(logger, repo, modelSettingsEntity, mergeSettingsMeta).Export(content, useXml, transferRowsOrder);
        }

        //====================== v2
        public byte[] Import(BGExcelServiceV2ImportTask task)
        {
            return new BGExcel(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig)
                .Import(task.content, task.updateNewIds, task.useXml, task.transferRowsOrder);
        }

        public byte[] Export(BGExcelServiceV2ExportTask task)
        {
            return new BGExcel(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig)
                .Export(task.content, task.useXml, task.transferRowsOrder);
        }

        //====================== v3
        public byte[] Import(BGExcelServiceV3ImportTask task)
        {
            return new BGExcel(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig, task.idConfig, task.relationsConfig, task.printWarnings)
                .Import(task.content, task.updateNewIds, task.useXml, task.transferRowsOrder);
        }

        public byte[] Export(BGExcelServiceV3ExportTask task)
        {
            return new BGExcel(task.logger, task.repo, task.modelSettingsEntity, new BGMergeSettingsMeta(), task.nameMapConfig, task.idConfig, task.relationsConfig, task.printWarnings)
                .Export(task.content, task.useXml, task.transferRowsOrder);
        }

        //====================== Data structure
        public BGSyncDataStructure Extract(BGExcelDataStructureProviderContext context) => new BGExcelDataStructureProviderDelegate().Extract(context);
    }
}