/*
<copyright file="BGMergeIndexChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeIndexChanged : BGMergeIndexA
    {
        private readonly BGIndex index2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeIndexChanged(BGIndex index, BGIndex index2) : base(index.Meta.Repo, index2.Meta.Repo, index) => this.index2 = index2;

        public override string Details
        {
            get
            {
                var stringBuilder = new StringBuilder();
                AddDetail(stringBuilder, "Name", Index.Name, index2.Name);
                AddDetail(stringBuilder, "Comment", Index.Comment, index2.Comment);
                AddDetail(stringBuilder, "ControllerType", Index.ControllerType, index2.ControllerType);
                AddDetail(stringBuilder, "Config", Index.ConfigToString(), index2.ConfigToString());
                return stringBuilder.ToString();
            }
        }
        
        public override void Apply()
        {
            /*
            var field2 = index2.Field;
            var field = Index.Field;
            if (!Equals(field, field2))
            {
                BGEditorUtility.Throw(field == null, "Can not add index: target index field is null");
                BGEditorUtility.Throw(field2 == null, "Can not add index: source index field is null");
                if (field.Id != field2.Id)
                {
                    var targetField = Index.Meta.GetField(field2.Id);
                    Index.Delete();
                    Index = BGIndex.Create(index2.Id, index2.Name, targetField);
                }
            }
            */
            
            if (!string.Equals(Index.Name, index2.Name)) Index.Name = index2.Name;
            if (!string.Equals(Index.Comment, index2.Comment)) Index.Comment = index2.Comment;
            if (!string.Equals(Index.ControllerType, index2.ControllerType)) Index.ControllerType = index2.ControllerType;
            if (!string.Equals(Index.ConfigToString(), index2.ConfigToString())) Index.ConfigFromString(index2.ConfigToString());
        }
    }
}