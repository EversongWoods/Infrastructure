/*
<copyright file="BGMergeModelA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeModelA : BGObjectI
    {
        public enum OperationEnum
        {
            Changed,
            Added,
            Deleted,
            OrderChanged,
            LocaleAdded,
            LocaleDeleted
        }

        public enum SourceEnum
        {
            NotDefined,
            Meta,
            Field,
            Entities,
            Addon,
            Metas,
            Fields,
            Key,
            Index,
            View,
        }

        private readonly BGId id;

        public BGId Id => id;

        public Action Gui;

        public abstract SourceEnum Source { get; }
        public abstract string SourceName { get; }
        public abstract OperationEnum Operation { get; }

        public abstract int Order { get; }

        public virtual string Details => "";

        private readonly BGRepo repo;
        private readonly BGRepo repo2;

        protected BGRepo Repo => repo;

        protected BGRepo Repo2 => repo2;

        public virtual string SourceId => "";

        protected BGMergeModelA(BGRepo repo, BGRepo repo2)
        {
            this.repo = repo;
            this.repo2 = repo2;

            id = BGId.NewId;
        }

        public abstract void Apply();

        protected static void CheckNotSystem(BGMetaObject metaObject)
        {
            BGEditorUtility.Throw(metaObject.System, "Can not apply: $ is system", metaObject.Name);
            BGEditorUtility.Throw(!string.IsNullOrEmpty(metaObject.Addon), "Can not apply: $ belongs to addon $", metaObject.Name, metaObject.Addon);
        }
    }
}