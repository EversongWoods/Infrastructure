/*
<copyright file="BGMergeConflictKeyChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictKeyChanged : BGMergeConflictA
    {
        private readonly BGKey key0;
        private readonly BGKey key1;
        private readonly BGKey key2;
        private readonly BGMerge3KeyChanged.TypeEnum type;

        public override string Object => "Key." + type;

        public override string Value0 => GetValue(key0);
        public override string Value1 => GetValue(key1);
        public override string Value2 => GetValue(key2);

        public BGMergeConflictKeyChanged(BGKey key0, BGKey key1, BGKey key2, BGMerge3KeyChanged.TypeEnum type) : base(BGMergeModelA.SourceEnum.Key)
        {
            this.key0 = key0;
            this.key1 = key1;
            this.key2 = key2;
            this.type = type;
        }

        public override string CanApply()
        {
            switch (type)
            {
                case BGMerge3KeyChanged.TypeEnum.Name:
                    try
                    {
                        key1.Meta.CheckFieldName(key2.Name);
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
                case BGMerge3KeyChanged.TypeEnum.Name:
                    key1.Name = key2.Name;
                    break;
                case BGMerge3KeyChanged.TypeEnum.ControllerType:
                    key1.ControllerType = key2.ControllerType;
                    break;
                case BGMerge3KeyChanged.TypeEnum.Comment:
                    key1.Comment = key2.Comment;
                    break;
                case BGMerge3KeyChanged.TypeEnum.Config:
                    key1.ConfigFromString(key2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetValue(BGKey m)
        {
            if (m == null) return "N/A";
            string result;
            switch (type)
            {
                case BGMerge3KeyChanged.TypeEnum.Name:
                    result = m.Name;
                    break;
                case BGMerge3KeyChanged.TypeEnum.ControllerType:
                    result = m.ControllerType;
                    break;
                case BGMerge3KeyChanged.TypeEnum.Comment:
                    result = m.Comment;
                    break;
                case BGMerge3KeyChanged.TypeEnum.Config:
                    result = m.ConfigToString();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}