/*
<copyright file="BGTableMetaRelationsIn.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableMetaRelationsIn : BGTableView<BGObjectWithNameI>
    {
        private int relatedTypeIndex;

        public BGTableMetaRelationsIn(Func<List<BGObjectWithNameI>> provider) : base(null, provider)
        {
            Add(new ColumnId("Id", o => o.Id)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthRelationInId,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthRelationInId = width;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnString("Name", o => o.Name)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthRelationInName,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthRelationInName = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "The name of relation"
            });

            //from
            Add(new ColumnString("From", relation => ((BGField)relation).Meta.Name)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthRelationInFrom,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthRelationInFrom = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "The tables relation belong to"
            });
            //multi
            Add(new ColumnString("Multi?", relation => relation is BGManyTablesRelationI ? "yes" : "no")
            {
                GetWidth = () => 40,
                Tooltip = () => "Is relation to one single table or multiple tables"
            });
        }
    }
}