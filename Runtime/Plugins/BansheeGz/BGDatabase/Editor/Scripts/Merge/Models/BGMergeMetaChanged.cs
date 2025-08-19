/*
<copyright file="BGMergeMetaChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeMetaChanged : BGMergeMetaA
    {
        private readonly BGMetaEntity meta2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeMetaChanged(BGMetaEntity meta, BGMetaEntity meta2) : base(meta.Repo, meta2.Repo, meta)
        {
            this.meta2 = meta2;
        }

        public override void Apply()
        {
            Check(Meta, "meta");
            Check(meta2, "meta");
            //this can throw an exception 
            if (!string.Equals(Meta.Name, meta2.Name)) Meta.Name = meta2.Name;

            if (Meta.EmptyName != meta2.EmptyName) Meta.EmptyName = meta2.EmptyName;
            if (Meta.UniqueName != meta2.UniqueName) Meta.UniqueName = meta2.UniqueName;
            if (Meta.Singleton != meta2.Singleton) Meta.Singleton = meta2.Singleton;
            if (Meta.UserDefinedReadonly != meta2.UserDefinedReadonly) Meta.UserDefinedReadonly = meta2.UserDefinedReadonly;
            if (!string.Equals(Meta.Comment, meta2.Comment)) Meta.Comment = meta2.Comment;
        }
    }
}