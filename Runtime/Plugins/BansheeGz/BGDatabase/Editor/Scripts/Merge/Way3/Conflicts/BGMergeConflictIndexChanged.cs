/*
<copyright file="BGMergeConflictIndexChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictIndexChanged : BGMergeConflictA
    {
        private readonly BGIndex index0;
        private readonly BGIndex index1;
        private readonly BGIndex index2;
        private readonly BGMerge3IndexChanged.TypeEnum type;

        public override string Object => "Index." + type;

        public override string Value0 => GetValue(index0);
        public override string Value1 => GetValue(index1);
        public override string Value2 => GetValue(index2);

        public BGMergeConflictIndexChanged(BGIndex index0, BGIndex index1, BGIndex index2, BGMerge3IndexChanged.TypeEnum type) : base(BGMergeModelA.SourceEnum.Index)
        {
            this.index0 = index0;
            this.index1 = index1;
            this.index2 = index2;
            this.type = type;
        }

        public override string CanApply()
        {
            switch (type)
            {
                case BGMerge3IndexChanged.TypeEnum.Name:
                    try
                    {
                        index1.Meta.CheckFieldName(index2.Name);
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
                case BGMerge3IndexChanged.TypeEnum.Name:
                    index1.Name = index2.Name;
                    break;
                case BGMerge3IndexChanged.TypeEnum.ControllerType:
                    index1.ControllerType = index2.ControllerType;
                    break;
                case BGMerge3IndexChanged.TypeEnum.Comment:
                    index1.Comment = index2.Comment;
                    break;
                case BGMerge3IndexChanged.TypeEnum.Config:
                    index1.ConfigFromString(index2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetValue(BGIndex m)
        {
            if (m == null) return "N/A";
            string result;
            switch (type)
            {
                case BGMerge3IndexChanged.TypeEnum.Name:
                    result = m.Name;
                    break;
                case BGMerge3IndexChanged.TypeEnum.ControllerType:
                    result = m.ControllerType;
                    break;
                case BGMerge3IndexChanged.TypeEnum.Comment:
                    result = m.Comment;
                    break;
                case BGMerge3IndexChanged.TypeEnum.Config:
                    result = m.ConfigToString();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}