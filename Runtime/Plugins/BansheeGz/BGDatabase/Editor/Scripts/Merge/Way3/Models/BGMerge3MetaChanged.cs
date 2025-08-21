/*
<copyright file="BGMerge3MetaChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3MetaChanged : BGMergeMetaA
    {
        public enum TypeEnum
        {
            Name,
            ControllerType,
            Comment,
            UserDefinedReadonly,
            EmptyName,
            UniqueName
        }
        private readonly BGMetaEntity meta2;
        public override OperationEnum Operation => OperationEnum.Changed;
        
        private readonly TypeEnum type;


        public override string Details 
        {
            get
            {
                switch (type)
                {
                    case TypeEnum.Name:
                        return GetChange("Name", Meta.Name, meta2.Name);
                    case TypeEnum.ControllerType:
                        return GetChange("ControllerType", Meta.ControllerType, meta2.ControllerType);
                    case TypeEnum.Comment:
                        return GetChange("Comment", Meta.Comment, meta2.Comment);
                    case TypeEnum.UserDefinedReadonly:
                        return GetChange("UserDefinedReadonly", Meta.UserDefinedReadonly, meta2.UserDefinedReadonly);
                    case TypeEnum.EmptyName:
                        return GetChange("EmptyName", Meta.EmptyName, meta2.EmptyName);
                    case TypeEnum.UniqueName:
                        return GetChange("UniqueName", Meta.UniqueName, meta2.UniqueName);
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public BGMerge3MetaChanged(BGMetaEntity meta, BGMetaEntity meta2, TypeEnum type) : base(meta.Repo, meta2.Repo, meta)
        {
            this.meta2 = meta2;
            this.type = type;
        }

        public override void Apply()
        {
            switch (type)
            {
                case TypeEnum.Name:
                    Meta.Name = meta2.Name;
                    break;
                case TypeEnum.ControllerType:
                    Meta.ControllerType = meta2.ControllerType;
                    break;
                case TypeEnum.Comment:
                    Meta.Comment = meta2.Comment;
                    break;
                case TypeEnum.UserDefinedReadonly:
                    Meta.UserDefinedReadonly = meta2.UserDefinedReadonly;
                    break;
                case TypeEnum.EmptyName:
                    Meta.EmptyName = meta2.EmptyName;
                    break;
                case TypeEnum.UniqueName:
                    Meta.UniqueName = meta2.UniqueName;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}