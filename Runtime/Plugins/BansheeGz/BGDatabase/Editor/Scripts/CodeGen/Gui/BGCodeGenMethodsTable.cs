/*
<copyright file="BGCodeGenMethodsTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCodeGenMethodsTable<T> : BGTableView<T> where T : BGCodeGenMethodModel
    {
        public BGCodeGenMethodsTable(Func<List<T>> provider) : base(null, provider)
        {
            Add(new MethodNameColumn());
            Add(new ColumnBool("Include", m => m.IsEnabled(), (m, v) => m.SetEnabled(v))
            {
                GetWidth = () => 60
            });
        }

        private class MethodNameColumn : Column
        {
            public MethodNameColumn() : base("Method")
            {
                IsDisabled = m => true;
                GetWidth = () => 140;
                Gui = (m, context) =>
                {
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB;
                    GUILayout.Label(new GUIContent(m.name, m.tooltip), style, context.Options);
                };
            }
        }
    }
}