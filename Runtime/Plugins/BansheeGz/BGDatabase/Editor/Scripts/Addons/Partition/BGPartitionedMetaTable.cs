/*
<copyright file="BGPartitionedMetaTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPartitionedMetaTable : BGTableView<BGPartitionedMetaTable.PartitionedMetaModel>
    {
        public event Action OnRebuild;

        private readonly List<PartitionedMetaModel> models = new List<PartitionedMetaModel>();

        private float metaNameWidth = 200;
        private float metaTypeWidth = 80;
        private float fieldTypeWidth = 100;
        private float nestedWidth = 200;
        private float disableWidth = 60;

        public BGPartitionedMetaTable() : base(null, null)
        {
            HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 5;
            Add(new ColumnString("Meta", model => model.Meta.Name)
            {
                GetWidth = () => metaNameWidth,
                SetWidth = w => metaNameWidth = w
            });
            Add(new ColumnString("Meta Type", model => BGMetaManagerA.GetManager(BGReplacementUtils.GetMetaType(model.Meta)).MetaTypeName.ToUpper())
            {
                GetWidth = () => metaTypeWidth,
                SetWidth = w => metaTypeWidth = w
            });
            Add(new ColumnString("Field type", model => model.FieldType.ToString())
            {
                GetWidth = () => fieldTypeWidth,
                SetWidth = w => fieldTypeWidth = w
            });
            Add(new ColumnString("Nested metas", model => model.Nested)
            {
                GetWidth = () => nestedWidth,
                SetWidth = w => nestedWidth = w
            });
            Add(new ColumnWithButton("Disable", () => BGStyle.CellButton, model => "Disable", model =>
            {
                BGEditorUtility.Confirm("This will remove the partition field and all related data. Are you sure?", () =>
                {
                    var field = model.Meta.GetField(BGAddonPartition.PartitionFieldName, false);
                    BGEditorUtility.ExitIf(field == null, "Unable to remove partition field- field is not found!");
                    field.Delete();
                    Rebuild();
                    OnRebuild?.Invoke();
                });
            })
            {
                GetWidth = () => disableWidth,
                SetWidth = w => disableWidth = w
            });

            Rebuild();
            Provider = () => models;
        }


        public void Rebuild()
        {
            models.Clear();
            var provider = new BGMetaPartitionModelProvider();
            provider.ForEachModelWithField(BGRepo.I, model =>
            {
                models.Add(new PartitionedMetaModel(model.Meta, model.FieldType));
            });
        }

        public class PartitionedMetaModel : BGObjectI
        {
            private readonly BGMetaEntity meta;
            private readonly BGPartitionFieldTypeEnum fieldType;
            private string nested = "";

            public BGId Id => meta.Id;

            public BGMetaEntity Meta => meta;

            public string Nested => nested;

            public BGPartitionFieldTypeEnum FieldType => fieldType;

            public PartitionedMetaModel(BGMetaEntity meta, BGPartitionFieldTypeEnum fieldType)
            {
                this.meta = meta;
                this.fieldType = fieldType;
                GatherNested(meta);
            }

            private void GatherNested(BGMetaEntity metaEntity)
            {
                metaEntity.ForEachField(field =>
                {
                    if (nested.Length != 0) nested += ',';
                    var relatedMeta = ((BGFieldNested)field).RelatedMeta;
                    nested += relatedMeta.Name;
                    GatherNested(relatedMeta);
                }, field => field is BGFieldNested);
            }
        }
    }
}