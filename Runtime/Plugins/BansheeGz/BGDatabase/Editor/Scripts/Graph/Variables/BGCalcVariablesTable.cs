/*
<copyright file="BGCalcVariablesTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVariablesTable : BGTableView<BGCalcVar>
    {
        public const string PublicColumnName = "Public";
        public const string ValueColumnName = "Value";

        protected readonly BGCalcGraph graph;
        private float nameWidth = 80;
        private float typeWidth = 60;
        private float systemWidth = 60;
        private float publicWidth = 60;
        private float valueWidth = 140;
        public Action OnHeaderDrawDelegate;
        public Action MarkDirtyRepaint;

        public Action<BGCalcVar> OnBeforeVarDelete;

        public BGCalcVariablesTable(BGCalcGraph graph) : base("Public variables", null)
        {
            this.graph = graph;
            Provider = () => graph.GetVars(true).Variables.Where(v => v.IsPublic).ToList();
            UseScrollView = true;

            AddColumns();
        }

        protected virtual void AddColumns()
        {
            AddColumnName();
            AddColumnType();
            AddColumnValue();
        }

        protected void AddColumnValue()
        {
            Add(new Column(ValueColumnName)
            {
                GetWidth = () => valueWidth,
                SetWidth = w => valueWidth = w,
                Gui = (v, viewContext) =>
                {
                    BGCalcVarEditorA.Get(v.TypeCode.TypeCode).Edit(v, viewContext);
                }
            });
        }

        protected void AddColumnPublic()
        {
            Add(new ColumnBool(PublicColumnName, v => v.IsPublic, (var, b) => var.IsPublic = b)
            {
                GetWidth = () => publicWidth,
                SetWidth = w => publicWidth = w
            });
        }

        protected void AddColumnType()
        {
            Add(new ColumnString("Type", v => v.TypeCode.TypeTitle)
            {
                GetWidth = () => typeWidth,
                SetWidth = w => typeWidth = w
            });
        }

        protected void AddColumnName()
        {
            Add(new ColumnString("Name", v => v.Name)
            {
                IsDelayed = true,
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = w
            });
        }

        protected override void OnHeaderDraw()
        {
            OnHeaderDrawDelegate?.Invoke();
        }

        /*
        public class BGCalcVariablesTableContext
        {
            public readonly BGCalcGraph graph;
            public string TableName;
            public bool AllowDelete;
            public bool AllowRename;
            public bool AllowAdd;
            public bool ShowPrivateVars;

            public BGCalcVariablesTableContext(BGCalcGraph graph)
            {
                this.graph = graph;
            }
        }
    */
    }
}