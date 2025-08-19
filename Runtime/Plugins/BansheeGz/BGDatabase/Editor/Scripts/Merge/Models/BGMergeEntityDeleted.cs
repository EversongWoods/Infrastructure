/*
<copyright file="BGMergeEntityDeleted.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeEntityDeleted : BGMergeEntityA
    {
        private BGTableView<BGEntity> table;

        public override OperationEnum Operation => OperationEnum.Deleted;
        public override string Details => Entities.Count + " entities deleted";

        public BGMergeEntityDeleted(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities) : base(meta, meta2, entities)
        {
            Gui = OnGui;
        }

        private void OnGui()
        {
            Init();
            table.Gui();
        }

        private void Init()
        {
            if (table != null) return;
            table = new ReviewTable(Meta, Apply, Entities);
        }

        private void Apply(BGEntity entity)
        {
            entity.Delete();
            Entities.Remove(entity);
        }

        public override void Apply()
        {
            if (Entities == null || Entities.Count == 0) return;
            for (var i = Entities.Count - 1; i >= 0; i--)
            {
                var entity = Entities[i];
                Apply(entity);
            }
        }
    }
}