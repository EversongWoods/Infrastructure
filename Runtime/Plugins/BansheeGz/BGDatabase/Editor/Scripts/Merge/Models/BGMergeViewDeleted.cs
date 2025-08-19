/*
<copyright file="BGMergeViewDeleted.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    public class BGMergeViewDeleted : BGMergeViewA
    {
        public override OperationEnum Operation => OperationEnum.Deleted;

        public BGMergeViewDeleted(BGRepo repo2, BGMetaView view) : base(view.Repo, repo2, view)
        {
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(View, "view");
            CheckNotSystem(View);
            View.Delete();
        }
    }
}