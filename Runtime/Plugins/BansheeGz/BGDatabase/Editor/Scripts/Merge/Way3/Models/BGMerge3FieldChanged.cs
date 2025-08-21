/*
<copyright file="BGMerge3FieldChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3FieldChanged : BGMergeFieldA
    {
        public enum TypeEnum
        {
            Name,
            ControllerType,
            Comment,
            DefaultValue,
            UserDefinedReadonly,
            CustomStringFormatter,
            Config,
        }
        private readonly BGField field2;
        public override OperationEnum Operation => OperationEnum.Changed;
        
        private readonly TypeEnum type;

        public override string Details 
        {
            get
            {
                switch (type)
                {
                    case TypeEnum.Name:
                        return GetChange("Name", Field.Name, field2.Name);
                    case TypeEnum.ControllerType:
                        return GetChange("ControllerType", Field.ControllerType, field2.ControllerType);
                    case TypeEnum.Comment:
                        return GetChange("Comment", Field.Comment, field2.Comment);
                    case TypeEnum.DefaultValue:
                        return GetChange("DefaultValue", Field.DefaultValue, field2.DefaultValue);
                    case TypeEnum.UserDefinedReadonly:
                        return GetChange("UserDefinedReadonly", Field.UserDefinedReadonly, field2.UserDefinedReadonly);
                    case TypeEnum.CustomStringFormatter:
                        return GetChange("CustomStringFormatter", Field.CustomStringFormatterTypeAsString, field2.CustomStringFormatterTypeAsString);
                    case TypeEnum.Config:
                        return GetChange("Config", Field.ConfigToString(), field2.ConfigToString());
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
        public BGMerge3FieldChanged(BGField field1, BGField field2, TypeEnum type) : base(field1.Repo, field2.Repo, field1)
        {
            this.field2 = field2;
            this.type = type;
        }

        public override void Apply()
        {
            switch (type)
            {
                case TypeEnum.Name:
                    Field.Name = field2.Name;
                    break;
                case TypeEnum.ControllerType:
                    Field.ControllerType = field2.ControllerType;
                    break;
                case TypeEnum.Comment:
                    Field.Comment = field2.Comment;
                    break;
                case TypeEnum.DefaultValue:
                    Field.DefaultValue = field2.DefaultValue;
                    break;
                case TypeEnum.UserDefinedReadonly:
                Field.UserDefinedReadonly = field2.UserDefinedReadonly;
                    break;
                case TypeEnum.CustomStringFormatter:
                    Field.CustomEditorTypeAsString = field2.CustomEditorTypeAsString;
                    break;
                case TypeEnum.Config:
                    Field.ConfigFromString(field2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}