/*
<copyright file="BGMergeKeyDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeKeyDeleted : BGMergeKeyA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeKeyDeleted(BGRepo repo2, BGKey key) : base(key.Meta.Repo, repo2, key)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Key, "key");
            CheckNotSystem(Key);
            Key.Delete();
        }
    }
}