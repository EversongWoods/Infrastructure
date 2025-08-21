/*
<copyright file="BGMergeConflictA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeConflictA
    {

        protected BGMergeConflictA(BGMergeModelA.SourceEnum source)
        {
            this.source = source;
        }

        public readonly BGMergeModelA.SourceEnum source;

        public BGMergeModelA.SourceEnum Source => source;
        public abstract string Value0 { get; }
        public abstract string Value1 { get; }
        public abstract string Value2 { get; }
        public abstract string Object { get; }

        public virtual string Details => "";
        public Action<BGMergeTableContext> Gui;

        private bool? resolveWithValue2;

        public bool? ResolvingValue => resolveWithValue2;

        public virtual void Resolve(bool useValue2) => this.resolveWithValue2 = useValue2;
        public virtual bool IsResolved => resolveWithValue2 != null;

        public virtual int UnresolvedCount => resolveWithValue2 == null ? 1 : 0;

        public bool PriorityConflict;
        public virtual string CanApply() => null;

        public virtual void Apply()
        {
            if (resolveWithValue2 == null || !resolveWithValue2.Value) return;
            var error = CanApply();
            if(!string.IsNullOrEmpty(error)) throw new Exception(error);
            ApplyInternal();
        }

        public  abstract void ApplyInternal();
    }
}