/*
<copyright file="BGEntityColumnsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGEntityColumnsTable : BGTableView<BGEntityColumnReference>
    {
        private readonly List<BGEntityColumnReference> columns = new List<BGEntityColumnReference>();

        protected BGEntityColumnsTable(string name, BGMetaEntity meta, bool includeServiceColumns) : base(name, null)
        {
            Provider = () =>
            {
                columns.Clear();
                if (includeServiceColumns)
                {
                    columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IdId, "_id"));
                    columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.SelectedId, "_selected"));
                    columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.ValidId, "_isValid (may be hidden)"));
                    columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.IndexId, "_index"));
                    columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.PopupEditorId, "_popupEditor (may be hidden)"));
                }
                meta.ForEachField(field => columns.Add(new BGEntityColumnReference(field)));
                foreach (var relation in BGReverseRelationColumn.GetReverseRelations(meta)) 
                    columns.Add(new BGEntityColumnReference(BGReverseRelationColumn.GetColumnId(relation), relation.FullName));
                
                if (includeServiceColumns)columns.Add(new BGEntityColumnReference(BGEntitiesServiceColumn.DeleteId, "_deleteButton"));
                
                Provide(columns);
                return columns;
            };
        }
        protected virtual void Provide(List<BGEntityColumnReference> columns){}
    }
}