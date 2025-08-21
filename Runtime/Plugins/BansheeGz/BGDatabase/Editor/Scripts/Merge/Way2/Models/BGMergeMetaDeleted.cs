/*
<copyright file="BGMergeMetaDeleted.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeMetaDeleted : BGMergeMetaA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeMetaDeleted(BGRepo repo2, BGMetaEntity meta) : base(meta.Repo, repo2, meta)
        {
        }

        public override void Apply()
        {
            Check(Meta, "meta");
            BGEditorUtility.Throw(Meta is BGMetaNestedContract, "Can not add meta: nested meta do not support add/remove- merge corresponding nested field instead");
            CheckNotSystem(Meta);
            Meta.Delete();
        }
    }
}