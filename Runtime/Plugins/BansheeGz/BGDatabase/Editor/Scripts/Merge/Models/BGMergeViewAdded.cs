/*
<copyright file="BGMergeViewAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeViewAdded : BGMergeViewA
    {
        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeViewAdded(BGRepo repo, BGMetaView view) : base(repo, view.Repo, view)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(View, "view");
            Repo.ErrorIfMetaNameIsNotUnique(View.Name);
            BGEditorUtility.Throw(Repo.HasView(View.Id), "Can not add a view: view with id $ already exists", View.Id);
            CheckNotSystem(View);
            View.CloneTo(Repo);
        }
    }
}