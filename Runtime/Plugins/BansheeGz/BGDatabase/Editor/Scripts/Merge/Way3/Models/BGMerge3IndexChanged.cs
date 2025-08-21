/*
<copyright file="BGMerge3IndexChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3IndexChanged : BGMergeIndexA
    {
        public enum TypeEnum
        {
            Name,
            ControllerType,
            Comment,
            Config,
        }

        private readonly BGIndex index2;
        public override OperationEnum Operation => OperationEnum.Changed;

        private readonly TypeEnum type;

        public override string Details
        {
            get
            {
                switch (type)
                {
                    case TypeEnum.Name:
                        return GetChange("Name", Index.Name, index2.Name);
                    case TypeEnum.ControllerType:
                        return GetChange("ControllerType", Index.ControllerType, index2.ControllerType);
                    case TypeEnum.Comment:
                        return GetChange("Comment", Index.Comment, index2.Comment);
                    case TypeEnum.Config:
                        return GetChange("Config", Index.ConfigToString(), index2.ConfigToString());
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public BGMerge3IndexChanged(BGIndex index1, BGIndex index2, TypeEnum type) : base(index1.Repo, index2.Repo, index1)
        {
            this.index2 = index2;
            this.type = type;
        }

        public override void Apply()
        {
            switch (type)
            {
                case TypeEnum.Name:
                    Index.Name = index2.Name;
                    break;
                case TypeEnum.ControllerType:
                    Index.ControllerType = index2.ControllerType;
                    break;
                case TypeEnum.Comment:
                    Index.Comment = index2.Comment;
                    break;
                case TypeEnum.Config:
                    Index.ConfigFromString(index2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}