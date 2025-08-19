/*
<copyright file="BGMergeViewChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


namespace Origine.BGDatabase.Editor
{
    public class BGMergeViewChanged : BGMergeViewA
    {
        private readonly BGMetaView view2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeViewChanged(BGMetaView view, BGMetaView view2) : base(view.Repo, view2.Repo, view) => this.view2 = view2;

        public override void Apply()
        {
            BGMergeMetaA.Check(View, "view");
            BGMergeMetaA.Check(view2, "view");
            //this can throw an exception 
            if (!string.Equals(View.Name, view2.Name)) View.Name = view2.Name;
            if (!string.Equals(View.Comment, view2.Comment)) View.Comment = view2.Comment;

            View.Mappings.TransferFrom(view2.Mappings);

            View.ComplyFields(view2);

        }
    }
}