/*
<copyright file="BGMerge3ViewChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3ViewChanged : BGMergeViewA
    {
        public enum TypeEnum
        {
            Name,
            ControllerType,
            Comment,
            Config,
            Mappings,
        }

        private readonly BGMetaView view2;
        public override OperationEnum Operation => OperationEnum.Changed;

        private readonly TypeEnum type;

        public override string Details
        {
            get
            {
                switch (type)
                {
                    case TypeEnum.Name:
                        return GetChange("Name", View.Name, view2.Name);
                    case TypeEnum.ControllerType:
                        return GetChange("ControllerType", View.ControllerType, view2.ControllerType);
                    case TypeEnum.Comment:
                        return GetChange("Comment", View.Comment, view2.Comment);
                    case TypeEnum.Config:
                        return GetChange("Config", View.ConfigToString(), view2.ConfigToString());
                    case TypeEnum.Mappings:
                        return GetChange("Mappings", View.Mappings.MappingsToString(), view2.Mappings.MappingsToString());
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public BGMerge3ViewChanged(BGMetaView view1, BGMetaView view2, TypeEnum type) : base(view1.Repo, view2.Repo, view1)
        {
            this.view2 = view2;
            this.type = type;
        }

        public override void Apply()
        {
            switch (type)
            {
                case TypeEnum.Name:
                    View.Name = view2.Name;
                    break;
                case TypeEnum.ControllerType:
                    View.ControllerType = view2.ControllerType;
                    break;
                case TypeEnum.Comment:
                    View.Comment = view2.Comment;
                    break;
                case TypeEnum.Config:
                    View.ConfigFromString(view2.ConfigToString());
                    break;
                case TypeEnum.Mappings:
                    View.Mappings.TransferFrom(view2.Mappings);
                    View.ComplyFields(view2);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}