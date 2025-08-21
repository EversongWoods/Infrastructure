/*
<copyright file="BGExcelIdResolverFactory.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelIdResolverFactory
    {
        private readonly BGRepo mainRepo;
        private readonly BGSyncIdConfig idConfig;

        public BGSyncIdConfig IdConfig => idConfig;

        public BGExcelIdResolverFactory(BGRepo mainRepo, BGSyncIdConfig idConfig)
        {
            this.mainRepo = mainRepo;
            this.idConfig = idConfig;
        }

        public BGExcelIdResolverA Create(BGId metaId, BGLogger logger, bool printWarnings)
        {
            if (idConfig == null) return new BGExcelIdResolverId(logger);
            var metaConfig = idConfig.GetMetaConfig(metaId);
            if (metaConfig == null) return new BGExcelIdResolverId(logger);
            switch (metaConfig.configType)
            {
                case BGSyncIdConfig.IdConfigEnum.IdColumn:
                    return new BGExcelIdResolverId(logger);
                case BGSyncIdConfig.IdConfigEnum.NoId:
                    return new BGExcelIdResolverNoId(logger);
                case BGSyncIdConfig.IdConfigEnum.Index:
                    return new BGExcelIdResolverIndex(logger, mainRepo?.GetMeta(metaId));
                case BGSyncIdConfig.IdConfigEnum.Field:
                    if (mainRepo == null) return new BGExcelIdResolverId(logger);
                    var mainMeta = mainRepo.GetMeta(metaId);
                    if (mainMeta == null) return new BGExcelIdResolverId(logger);
                    var field = mainMeta.GetField(metaConfig.FieldId, false);
                    if (field == null || !BGSyncIdConfig.IsSupported(field)) return new BGExcelIdResolverId(logger);
                    switch (field)
                    {
                        case BGFieldStringContract _:
                        case BGFieldEntityNameContract _:
                            return new BGExcelIdResolverFieldString(logger, (BGField<string>)field){PrintWarnings = printWarnings};
                        case BGFieldIntContract fieldInt:
                            return new BGExcelIdResolverFieldInt(logger, (BGField<int>)fieldInt){PrintWarnings = printWarnings};
                        default:
                            throw new BGException("Can not create id resolver, field type is $, field=$", field.GetType().FullName, field.FullName);
                    }

                default:
                    throw new ArgumentOutOfRangeException("metaConfig.configType", "Unsupported config type=" + metaConfig.configType);
            }
        }
    }
}