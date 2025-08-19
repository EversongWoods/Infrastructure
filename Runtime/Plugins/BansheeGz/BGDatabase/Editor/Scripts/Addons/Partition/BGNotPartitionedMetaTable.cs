/*
<copyright file="BGNotPartitionedMetaTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGNotPartitionedMetaTable : BGTableView<BGMetaEntity>
    {
        public event Action OnRebuild;

        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();

        private float metaNameWidth = 200;
        private float metaTypeWidth = 80;
        private float enableWidth = 60;

        public BGNotPartitionedMetaTable() : base("Not partitioned metas", null)
        {
            Add(new ColumnString("Meta", meta => meta.Name)
            {
                GetWidth = () => metaNameWidth,
                SetWidth = w => metaNameWidth = w
            });
            Add(new ColumnString("Meta Type", meta => BGMetaManagerA.GetManager(meta.GetType()).MetaTypeName.ToUpper())
            {
                GetWidth = () => metaTypeWidth,
                SetWidth = w => metaTypeWidth = w
            });
            Add(new ColumnWithButton("Enable", () => BGStyle.CellButton, model => "Enable", meta =>
            {
                var menu = new GenericMenu();
                menu.AddDisabledItem(new GUIContent("Select field type:"));
                menu.AddItem(new GUIContent(BGPartitionFieldTypeEnum.Relation.ToString()), false, () => AddPartition(meta, BGPartitionFieldTypeEnum.Relation));
                menu.AddItem(new GUIContent(BGPartitionFieldTypeEnum.Int.ToString()), false, () => AddPartition(meta, BGPartitionFieldTypeEnum.Int));
                menu.AddItem(new GUIContent(BGPartitionFieldTypeEnum.Short.ToString()), false, () => AddPartition(meta, BGPartitionFieldTypeEnum.Short));
                menu.AddItem(new GUIContent(BGPartitionFieldTypeEnum.Byte.ToString()), false, () => AddPartition(meta, BGPartitionFieldTypeEnum.Byte));
                menu.ShowAsContext();
            })
            {
                GetWidth = () => enableWidth,
                SetWidth = w => enableWidth = w
            });

            Rebuild();
            Provider = () => metas;
        }

        private void AddPartition(BGMetaEntity meta, BGPartitionFieldTypeEnum fieldType)
        {
            var partitionMeta = BGAddonPartition.GetPartitionMeta(meta.Repo);
            BGEditorUtility.ExitIf(partitionMeta == null, "Can not get $ meta", BGAddonPartition.PartitionMetaName);
            switch (fieldType)
            {
                case BGPartitionFieldTypeEnum.Relation:
                    new BGFieldRelationSingle(meta, BGAddonPartition.PartitionFieldName, partitionMeta);
                    break;
                case BGPartitionFieldTypeEnum.Byte:
                    new BGFieldByte(meta, BGAddonPartition.PartitionFieldName);
                    break;
                case BGPartitionFieldTypeEnum.Short:
                    new BGFieldShort(meta, BGAddonPartition.PartitionFieldName);
                    break;
                case BGPartitionFieldTypeEnum.Int:
                    new BGFieldInt(meta, BGAddonPartition.PartitionFieldName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("fieldType");
            }

            Rebuild();
            OnRebuild?.Invoke();
        }

        public void Rebuild()
        {
            metas.Clear();
            var provider = new BGMetaPartitionModelProvider();
            provider.ForEachNotPartitionedMeta(BGRepo.I, meta =>
            {
                if (!BGAddonPartition.SupportPartitioningField(meta)) return;
                metas.Add(meta);
            });
        }
    }
}