/*
<copyright file="BGMergeIndexDeleted.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeIndexDeleted : BGMergeIndexA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeIndexDeleted(BGRepo repo2, BGIndex index) : base(index.Meta.Repo, repo2, index)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Index, "index");
            CheckNotSystem(Index);
            Index.Delete();
        }
    }
}