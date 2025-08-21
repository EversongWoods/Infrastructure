/*
<copyright file="BGMerge3KeyChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3KeyChanged : BGMergeKeyA
    {
        public enum TypeEnum
        {
            Name,
            ControllerType,
            Comment,
            Config,
        }

        private readonly BGKey key2;
        public override OperationEnum Operation => OperationEnum.Changed;

        private readonly TypeEnum type;

        public override string Details
        {
            get
            {
                switch (type)
                {
                    case TypeEnum.Name:
                        return GetChange("Name", Key.Name, key2.Name);
                    case TypeEnum.ControllerType:
                        return GetChange("ControllerType", Key.ControllerType, key2.ControllerType);
                    case TypeEnum.Comment:
                        return GetChange("Comment", Key.Comment, key2.Comment);
                    case TypeEnum.Config:
                        return GetChange("Config", Key.ConfigToString(), key2.ConfigToString());
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public BGMerge3KeyChanged(BGKey key1, BGKey key2, TypeEnum type) : base(key1.Repo, key2.Repo, key1)
        {
            this.key2 = key2;
            this.type = type;
        }

        public override void Apply()
        {
            switch (type)
            {
                case TypeEnum.Name:
                    Key.Name = key2.Name;
                    break;
                case TypeEnum.ControllerType:
                    Key.ControllerType = key2.ControllerType;
                    break;
                case TypeEnum.Comment:
                    Key.Comment = key2.Comment;
                    break;
                case TypeEnum.Config:
                    Key.ConfigFromString(key2.ConfigToString());
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}