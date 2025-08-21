/*
<copyright file="BGFieldCellContext.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGFieldCellContext : BGCellContext
    {
        public BGField field;

        public BGFieldCellContext() => columnType = ColumnTypeEnum.Field;

        public CellPointer CreatePointer() => new CellPointer(field, entity);

        public class CellPointer
        {
            private readonly BGField field;
            private readonly BGEntity entity;

            public BGField Field => field;

            public BGEntity Entity => entity;

            internal CellPointer(BGField field, BGEntity entity)
            {
                this.field = field;
                this.entity = entity;
            }

            public object Value
            {
                get => field.GetValue(entity.Index);
                set => field.SetValue(entity.Index, value);
            }
        }
    }
}