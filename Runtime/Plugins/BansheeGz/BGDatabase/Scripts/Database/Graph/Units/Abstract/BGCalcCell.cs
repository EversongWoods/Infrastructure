/*
<copyright file="BGCalcCell.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// data container for cell pointer
    /// </summary>
    public class BGCalcCell : BGObjectI
    {
        private BGField field;
        private BGEntity entity;

        public BGId Id => entity?.Id ?? BGId.Empty;

        public BGField Field
        {
            get => field;
            set => field = value;
        }

        public BGEntity Entity
        {
            get => entity;
            set => entity = value;
        }

        public bool Ok => field != null && entity != null;

        public BGCalcCell(BGField field, BGEntity entity)
        {
            this.field = field ?? throw new Exception("Can not construct a cell object because the field is null");
            this.entity = entity ?? throw new Exception("Can not construct a cell object because the entity is null");
            if (entity.MetaId != field.MetaId)
                throw new Exception($"Can not construct a cell object because the provided entity and field are from different tables! MetaId mismatch {entity.MetaId} != {field.MetaId}");
        }

        public void Set(object value)
        {
            CheckFields();
            if (field.ReadOnly) throw new Exception($"Can not set a cell value because the field {field.FullName} is readonly!");
            field.SetValue(entity.Index, value);
        }

        public object Get()
        {
            CheckFields();
            if (field is BGFieldCalcI) throw new Exception("Can not get a value because the field is a calculated field. To get a calculated field value from the graph, use 'Call calculated cell' unit!");
            return field.GetValue(entity.Index);
        }

        private void CheckFields()
        {
            if (field == null) throw new Exception("Can not get a value because the field is null");
            if (entity == null) throw new Exception("Can not get a value because the entity is null");
        }


        public override string ToString()
        {
            return $"[" + (field == null ? "" : field.FullName) + "].[" + (entity == null ? "" : entity.Name) + "]";
        }
    }
}