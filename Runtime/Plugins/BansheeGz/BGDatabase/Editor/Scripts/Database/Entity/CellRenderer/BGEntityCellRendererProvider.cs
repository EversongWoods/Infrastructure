/*
<copyright file="BGEntityCellRendererProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEntityCellRendererProvider
    {
        public const string SystemFieldId = "_id";
        public const string SystemFieldIsValid = "_isValid";
        public const string SystemFieldSelected = "_selected";
        public const string SystemFieldIndex = "_index";
        public const string SystemFieldPopupEditor = "_popupEditor";
        public const string SystemFieldDelete = "_deleteButton";

        private static readonly string[] SystemColumns = new string[]
        {
            SystemFieldId, SystemFieldIsValid, SystemFieldIndex, SystemFieldSelected, SystemFieldPopupEditor,
            SystemFieldDelete
        };

        private static readonly Dictionary<string, BGEntityCellRendererI> FieldName2Renderer =
            new Dictionary<string, BGEntityCellRendererI>();

        static BGEntityCellRendererProvider() => Init();

        public static void Init()
        {
            FieldName2Renderer.Clear();
            if (!BGRepo.Ok) return;
            var customRenderers = BGUtil.GetAllImplementations(typeof(BGEntityCellRendererI), type => !typeof(BGCellColorRenderer).IsAssignableFrom(type));
            if (customRenderers != null && customRenderers.Count > 0)
            {
                foreach (var customRenderer in customRenderers)
                {
                    BGEntityCellRendererI renderer;
                    try
                    {
                        renderer = (BGEntityCellRendererI)Activator.CreateInstance(customRenderer);
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        continue;
                    }

                    var filter = renderer.Filter;
                    if (filter == null)
                    {
                        Debug.Log($"No filter provided by renderer {renderer.GetType().FullName} . Skipping renderer..");
                        continue;
                    }

                    foreach (var metaFilter in filter.MetaFilters)
                    {
                        var meta = BGRepo.I.GetMeta(metaFilter.MetaName);
                        if (meta == null)
                        {
                            Debug.Log($"Can not find a meta with name {metaFilter.MetaName}. Skipping meta..");
                            continue;
                        }

                        if (metaFilter.IncludeFields != null)
                        {
                            foreach (var fieldName in metaFilter.IncludeFields)
                                AddRenderer(metaFilter.MetaName + "." + fieldName, renderer);
                        }
                        else
                        {
                            var excludeFields = metaFilter.ExcludeFields;
                            meta.ForEachField(field =>
                            {
                                if (excludeFields != null && Array.Find(excludeFields, s => s == field.Name) != null)
                                    return;
                                AddRenderer(field.FullName, renderer);
                            });
                            foreach (var systemColumn in SystemColumns)
                            {
                                if (excludeFields != null && Array.Find(excludeFields, s => s == systemColumn) != null)
                                    continue;
                                AddRenderer(meta.Name + '.' + systemColumn, renderer);
                            }
                        }
                    }
                }
            }

            if (BGColoringSettings.Enabled)
            {
                BGColoringSettings.Model.ForEachFieldsSetting(fields =>
                {
                    var meta = BGRepo.I.GetMeta(new BGId(fields.MetaId));
                    if (meta == null) return;
                    fields.ForEachFieldSetting(field =>
                    {
                        var dbField = meta.GetField(new BGId(field.FieldId), false);
                        if (dbField == null) return;
                        switch (field.Mode)
                        {
                            case BGColoringModelField.BGColoringModeEnum.SolidColor:
                                AddColorRenderer(dbField.FullName, new BGCellColorRendererSolidColor(field));
                                break;
                            case BGColoringModelField.BGColoringModeEnum.EnumValueBased:
                                AddColorRenderer(dbField.FullName, new BGCellColorRendererEnum(field, meta));
                                break;
                            case BGColoringModelField.BGColoringModeEnum.SingleRelationBased:
                                AddColorRenderer(dbField.FullName, new BGCellColorRendererRelation(field, meta));
                                break;
                            case BGColoringModelField.BGColoringModeEnum.Code:
                                AddColorRenderer(dbField.FullName, new BGCellColorRendererCode(field));
                                break;
                            case BGColoringModelField.BGColoringModeEnum.Graph:
                                AddColorRenderer(dbField.FullName, new BGCellColorRendererGraph(field));
                                break;
                        }
                    });
                });
                BGColoringSettings.Model.ForEachEntitySetting(entity =>
                {
                    var meta = BGRepo.I.GetMeta(new BGId(entity.MetaId));
                    if (meta == null) return;
                    switch (entity.Mode)
                    {
                        case BGColoringModelEntity.BGColoringModeEnum.EnumValueBased:
                            AddEnumRenderers(entity, meta);
                            break;
                        case BGColoringModelEntity.BGColoringModeEnum.SingleRelationBased:
                            AddRelationRenderers(entity, meta);
                            break;
                        case BGColoringModelEntity.BGColoringModeEnum.Code:
                            AddCodeRenderers(entity, meta);
                            break;
                        case BGColoringModelEntity.BGColoringModeEnum.Graph:
                            AddGraphRenderers(entity, meta);
                            break;
                    }
                });
            }
        }

        private static void AddEnumRenderers(BGColoringModelEntity entity, BGMetaEntity meta) => AddCachedEntityRenderers(meta, new BGCellColorRendererEnum(entity, meta));
        private static void AddRelationRenderers(BGColoringModelEntity entity, BGMetaEntity meta) => AddCachedEntityRenderers(meta, new BGCellColorRendererRelation(entity, meta));

        private static void AddCodeRenderers(BGColoringModelEntity entity, BGMetaEntity meta)
        {
            var provider = entity.ProviderInstance;
            if (provider == null) return;
            AddCachedEntityRenderers(meta, new BGCellColorRendererCode(entity));
        }
        private static void AddGraphRenderers(BGColoringModelEntity entity, BGMetaEntity meta)
        {
            if (entity.GraphModel == null || string.IsNullOrEmpty(entity.GraphModel.Graph)) return;
            AddCachedEntityRenderers(meta, new BGCellColorRendererGraph(entity));
        }

        private static void AddCachedEntityRenderers(BGMetaEntity meta, BGCellColorRenderer delegateRenderer)
        {
            var cache = new BGCellColorRendererCachedWithDelegate.EntityTextureCache();
            meta.ForEachField(field => AddColorRenderer(field.FullName, new BGCellColorRendererCachedWithDelegate(delegateRenderer, cache)));
            foreach (var systemColumn in SystemColumns) AddColorRenderer(meta.Name + '.' + systemColumn, new BGCellColorRendererCachedWithDelegate(delegateRenderer, cache));
        }

        private static void AddColorRenderer(string key, BGCellColorRenderer renderer)
        {
            if (FieldName2Renderer.TryGetValue(key, out var oldRenderer))
            {
                if (oldRenderer.Priority >= renderer.Priority)
                {
                    if (oldRenderer is BGCellColorRenderer colorRenderer) colorRenderer.DelegateRenderer = renderer;
                }
                else
                {
                    FieldName2Renderer[key] = renderer;
                    if (oldRenderer is BGCellColorRenderer colorRenderer) renderer.DelegateRenderer = colorRenderer;
                }
            }
            else FieldName2Renderer[key] = renderer;
        }
        private static void AddRenderer(string key, BGEntityCellRendererI renderer)
        {
            if (FieldName2Renderer.TryGetValue(key, out var oldRenderer) &&
                oldRenderer.Priority >= renderer.Priority) return;
            FieldName2Renderer[key] = renderer;
        }

        public static BGEntityCellRendererI GetRenderer(string key) =>
            FieldName2Renderer.TryGetValue(key, out var result) ? result : null;
    }
}