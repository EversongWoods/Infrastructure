/*
<copyright file="BGHashtableFieldEditorA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGHashtableFieldEditorA : IDisposable
    {
        protected readonly BGEntityViewContext entityContext = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null);

        protected BGField field;
        protected readonly BGFieldManagerA manager;
        protected bool modified;
        protected Func<BGFieldHashtableValuesTable.Entry, object> getter;
        protected Action<BGFieldHashtableValuesTable.Entry, object> setter;

        public bool Modified => modified;

        public BGFieldManagerA Manager => manager;


        protected BGHashtableFieldEditorA(BGField field, BGFieldManagerA manager, Func<BGFieldHashtableValuesTable.Entry, object> getter, Action<BGFieldHashtableValuesTable.Entry, object> setter)
        {
            this.field = field;
            this.manager = manager;
            this.getter = getter;
            this.setter = setter;
        }

        public virtual void Dispose()
        {
        }

        public abstract void Gui(BGFieldViewContext context, BGFieldHashtableValuesTable.Entry val);
    }
}