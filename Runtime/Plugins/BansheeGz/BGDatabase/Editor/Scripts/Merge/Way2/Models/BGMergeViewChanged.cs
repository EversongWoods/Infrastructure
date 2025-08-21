/*
<copyright file="BGMergeViewChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeViewChanged : BGMergeViewA
    {
        private readonly BGMetaView view2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeViewChanged(BGMetaView view, BGMetaView view2) : base(view.Repo, view2.Repo, view) => this.view2 = view2;

        public override string Details
        {
            get
            {
                var stringBuilder = new StringBuilder();
                AddDetail(stringBuilder, "Name", View.Name, view2.Name);
                AddDetail(stringBuilder, "Comment", View.Comment, view2.Comment);
                AddDetail(stringBuilder, "ControllerType", View.ControllerType, view2.ControllerType);

                var included = IdToString(View.Mappings.IncludedMetas);
                var included2 = IdToString(view2.Mappings.IncludedMetas);
                AddDetail(stringBuilder, "IncludedMetas", included, included2);
                return stringBuilder.ToString();
            }
        }

        private static string IdToString(BGId[] ids)
        {
            var list = ids.Select(id => id.ToString()).ToList();
            list.Sort();
            var builder = new StringBuilder();
            foreach (var id in list)
            {
                if (builder.Length != 0)builder.Append(", "); 
                builder.Append(id);
            }

            return builder.ToString();
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(View, "view");
            BGMergeMetaA.Check(view2, "view");
            //this can throw an exception 
            if (!string.Equals(View.Name, view2.Name)) View.Name = view2.Name;
            if (!string.Equals(View.Comment, view2.Comment)) View.Comment = view2.Comment;
            if (!string.Equals(View.ControllerType, view2.ControllerType)) View.ControllerType = view2.ControllerType;

            View.Mappings.TransferFrom(view2.Mappings);
            View.ComplyFields(view2);

        }
    }
}