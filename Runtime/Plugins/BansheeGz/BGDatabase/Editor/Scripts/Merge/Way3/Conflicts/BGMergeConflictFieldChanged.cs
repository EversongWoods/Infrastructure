/*
<copyright file="BGMergeConflictFieldChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictFieldChanged : BGMergeConflictA
    {
        private readonly BGField field0;
        private readonly BGField field1;
        private readonly BGField field2;
        private readonly BGMerge3FieldChanged.TypeEnum type;

        public override string Object => "Field." + type;

        public override string Value0 => GetValue(field0);
        public override string Value1 => GetValue(field1);
        public override string Value2 => GetValue(field2);

        public BGMergeConflictFieldChanged(BGField field0, BGField field1, BGField field2, BGMerge3FieldChanged.TypeEnum type) : base(BGMergeModelA.SourceEnum.Field)
        {
            this.field0 = field0;
            this.field1 = field1;
            this.field2 = field2;
            this.type = type;
        }

        public override string CanApply()
        {
            switch (type)
            {
                case BGMerge3FieldChanged.TypeEnum.Name:
                    try
                    {
                        field1.Meta.CheckFieldName(field2.Name);
                    }
                    catch (Exception e)
                    {
                        return e.Message;
                    }
                    break;
            }

            return null;
        }

        public override void ApplyInternal()
        {
            switch (type)
            {
                case BGMerge3FieldChanged.TypeEnum.Name:
                    field1.Name = field2.Name;
                    break;
                case BGMerge3FieldChanged.TypeEnum.ControllerType:
                    field1.ControllerType = field2.ControllerType;
                    break;
                case BGMerge3FieldChanged.TypeEnum.Comment:
                    field1.Comment = field2.Comment;
                    break;
                case BGMerge3FieldChanged.TypeEnum.DefaultValue:
                    field1.DefaultValue = field2.DefaultValue;
                    break;
                case BGMerge3FieldChanged.TypeEnum.UserDefinedReadonly:
                    field1.UserDefinedReadonly = field2.UserDefinedReadonly;
                    break;
                case BGMerge3FieldChanged.TypeEnum.CustomStringFormatter:
                    field1.CustomStringFormatterTypeAsString = field2.CustomStringFormatterTypeAsString;
                    break;
                case BGMerge3FieldChanged.TypeEnum.Config:
                    field1.ConfigFromString(field2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetValue(BGField m)
        {
            if (m == null) return "N/A";
            string result;
            switch (type)
            {
                case BGMerge3FieldChanged.TypeEnum.Name:
                    result = m.Name;
                    break;
                case BGMerge3FieldChanged.TypeEnum.ControllerType:
                    result = m.ControllerType;
                    break;
                case BGMerge3FieldChanged.TypeEnum.Comment:
                    result = m.Comment;
                    break;
                case BGMerge3FieldChanged.TypeEnum.DefaultValue:
                    result = m.DefaultValue;
                    break;
                case BGMerge3FieldChanged.TypeEnum.UserDefinedReadonly:
                    result = ""+m.UserDefinedReadonly;
                    break;
                case BGMerge3FieldChanged.TypeEnum.CustomStringFormatter:
                    result = m.CustomStringFormatterTypeAsString;
                    break;
                case BGMerge3FieldChanged.TypeEnum.Config:
                    result = m.ConfigToString();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}