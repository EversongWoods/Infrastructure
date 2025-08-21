/*
<copyright file="BGMergeConflictMetaChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictMetaChanged : BGMergeConflictA
    {
        private readonly BGMetaEntity meta0;
        private readonly BGMetaEntity meta1;
        private readonly BGMetaEntity meta2;
        private readonly BGMerge3MetaChanged.TypeEnum type;

        public override string Object => type.ToString();

        public override string Value0 => GetValue(meta0);
        public override string Value1 => GetValue(meta1);
        public override string Value2 => GetValue(meta2);

        public BGMergeConflictMetaChanged(BGMetaEntity meta0, BGMetaEntity meta1, BGMetaEntity meta2, BGMerge3MetaChanged.TypeEnum type) : base(BGMergeModelA.SourceEnum.Meta)
        {
            this.meta0 = meta0;
            this.meta1 = meta1;
            this.meta2 = meta2;
            this.type = type;
        }

        public override string CanApply()
        {
            switch (type)
            {
                case BGMerge3MetaChanged.TypeEnum.Name:
                    try
                    {
                        BGRepo.I.ErrorIfMetaNameIsNotUnique(meta2.Name);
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
                case BGMerge3MetaChanged.TypeEnum.Name:
                    meta1.Name = meta2.Name;
                    break;
                case BGMerge3MetaChanged.TypeEnum.ControllerType:
                    meta1.ControllerType = meta2.ControllerType;
                    break;
                case BGMerge3MetaChanged.TypeEnum.Comment:
                    meta1.Comment = meta2.Comment;
                    break;
                case BGMerge3MetaChanged.TypeEnum.UserDefinedReadonly:
                    meta1.UserDefinedReadonly = meta2.UserDefinedReadonly;
                    break;
                case BGMerge3MetaChanged.TypeEnum.EmptyName:
                    meta1.EmptyName = meta2.EmptyName;
                    break;
                case BGMerge3MetaChanged.TypeEnum.UniqueName:
                    meta1.UniqueName = meta2.UniqueName;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetValue(BGMetaEntity m)
        {
            if (m == null) return "N/A";
            string result;
            switch (type)
            {
                case BGMerge3MetaChanged.TypeEnum.Name:
                    result = m.Name;
                    break;
                case BGMerge3MetaChanged.TypeEnum.ControllerType:
                    result = m.ControllerType;
                    break;
                case BGMerge3MetaChanged.TypeEnum.Comment:
                    result = m.Comment;
                    break;
                case BGMerge3MetaChanged.TypeEnum.UserDefinedReadonly:
                    result = "" + m.UserDefinedReadonly;
                    break;
                case BGMerge3MetaChanged.TypeEnum.EmptyName:
                    result = "" + m.EmptyName;
                    break;
                case BGMerge3MetaChanged.TypeEnum.UniqueName:
                    result = "" + m.UniqueName;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}