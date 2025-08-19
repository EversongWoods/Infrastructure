/*
<copyright file="BGMergeIndexAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeIndexAdded: BGMergeIndexA
    {
        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeIndexAdded(BGRepo repo, BGIndex index) : base(repo, index.Meta.Repo, index)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Index, "index");
            var meta = Repo.GetMeta(Index.Meta.Id);
            BGEditorUtility.Throw(meta == null, "Can not add index: meta $ is not found", Index.Meta.Name);
            meta.CheckFieldName(Index.Name);
            BGEditorUtility.Throw(meta.HasIndex(Index.Id), "Can not add index: index with id $ already exists", Index.Id);
            CheckNotSystem(Index);

            var field = Index.Field;
            BGEditorUtility.Throw(!meta.HasField(field.Id), "Can not add index: index field id $ is not found. Field name is $", field.Id, field.Name);

            Index.CloneTo(meta);
        }
    }
}