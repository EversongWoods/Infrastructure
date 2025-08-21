/*
<copyright file="BGMergeKeyChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeKeyChanged : BGMergeKeyA
    {
        private readonly BGKey key2;

        public override OperationEnum Operation => OperationEnum.Changed;

        public BGMergeKeyChanged(BGKey key, BGKey key2) : base(key.Meta.Repo, key2.Meta.Repo, key) => this.key2 = key2;

        public override void Apply()
        {
            //rearrange fields
            var rearrange = false;
            if(Key.CountFields != key2.CountFields) rearrange = true;
            else
            {
                for (var i = 0; i < Key.CountFields; i++)
                {
                    if(Equals(Key.GetField(i), key2.GetField(i))) continue;
                    rearrange = true;
                    break;
                }
            }

            if (rearrange)
            {
                var fields = new List<BGField>();
                var fields2 = key2.FindFields();
                for (var i = 0; i < fields2.Count; i++)
                {
                    var field2 = fields2[i];    
                    var newField = Key.Meta.GetField(field2.Id, false);
                    BGEditorUtility.Throw(newField == null, "Can not change index: meta [$]  does not have required field with id=$, field name is [$] ",
                        Key.Meta.Name, field2.Id, field2.Name);
                    fields.Add(newField);
                }
                Key.SetFields(fields);
            }
            
            if (!string.Equals(Key.Name, key2.Name)) Key.Name = key2.Name;
            if (!string.Equals(Key.Comment, key2.Comment)) Key.Comment = key2.Comment;
            if (!string.Equals(Key.ControllerType, key2.ControllerType)) Key.ControllerType = key2.ControllerType;
            if (Key.IsUnique != key2.IsUnique) Key.IsUnique = key2.IsUnique;
            if (!string.Equals(Key.ConfigToString(), key2.ConfigToString())) Key.ConfigFromString(key2.ConfigToString());
        }
    }
}