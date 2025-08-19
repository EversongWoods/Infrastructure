/*
<copyright file="BGMergeKeyAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeKeyAdded : BGMergeKeyA
    {
        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeKeyAdded(BGRepo repo, BGKey key) : base(repo, key.Meta.Repo, key)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Key, "key");
            var meta = Repo.GetMeta(Key.Meta.Id);
            BGEditorUtility.Throw(meta == null, "Can not add key: meta $ is not found", Key.Meta.Name);
            meta.CheckFieldName(Key.Name);
            BGEditorUtility.Throw(meta.HasKey(Key.Id), "Can not add key: key with id $ already exists", Key.Id);
            CheckNotSystem(Key);

            Key.CloneTo(meta);
        }
    }
}