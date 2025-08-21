/*
<copyright file="BGMergeEntityAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeEntityAdded : BGMergeEntityA
    {
        protected Func<BGMetaEntity, BGField, BGField> getMatchingField;
        public override OperationEnum Operation => OperationEnum.Added;

        public override string Details => Entities.Count + " entities added";

        private ReviewTable table;

        public override bool DisableApply
        {
            set
            {
                Init();
                table.DisableApply = value;
            }
        }

        public BGMergeEntityAdded(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities) : base(meta, meta2, entities)
        {
            Gui = OnGui;
        }

        private void OnGui(BGMergeTableContext context)
        {
            Init();
            table.TableContext = context;
            table.Gui();
        }

        private void Init()
        {
            if (table != null) return;
            table = new ReviewTable(Meta2, Apply, Entities);
        }

        private void Apply(BGEntity entity2)
        {
            var entity = Meta.NewEntity(entity2.Id);
            AfterAdd(entity);

            IterateMatchingFields(Meta, Meta2, (field, field2) =>
            {
                field.CopyValue(field2, entity2.Id, entity2.Index, entity.Id);
            }, getMatchingField);

            Entities.Remove(entity2);
        }

        protected virtual void AfterAdd(BGEntity entity)
        {
        }

        public override void Apply()
        {
            if (Entities == null || Entities.Count == 0) return;

            for (var i = Entities.Count - 1; i >= 0; i--)
            {
                var entity2 = Entities[i];
                Apply(entity2);
            }
        }
    }
}