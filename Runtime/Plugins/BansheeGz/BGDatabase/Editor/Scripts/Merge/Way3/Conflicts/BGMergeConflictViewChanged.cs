/*
<copyright file="BGMergeConflictViewChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeConflictViewChanged: BGMergeConflictA
    {
        private readonly BGMetaView view0;
        private readonly BGMetaView view1;
        private readonly BGMetaView view2;
        private readonly BGMerge3ViewChanged.TypeEnum type;

        public override string Object => "View." + type;

        public override string Value0 => GetValue(view0);
        public override string Value1 => GetValue(view1);
        public override string Value2 => GetValue(view2);

        public BGMergeConflictViewChanged(BGMetaView view0, BGMetaView view1, BGMetaView view2, BGMerge3ViewChanged.TypeEnum type) : base(BGMergeModelA.SourceEnum.View)
        {
            this.view0 = view0;
            this.view1 = view1;
            this.view2 = view2;
            this.type = type;
        }

        public override string CanApply()
        {
            switch (type)
            {
                case BGMerge3ViewChanged.TypeEnum.Name:
                    try
                    {
                        view1.Repo.ErrorIfMetaNameIsNotUnique(view2.Name);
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
                case BGMerge3ViewChanged.TypeEnum.Name:
                    view1.Name = view2.Name;
                    break;
                case BGMerge3ViewChanged.TypeEnum.ControllerType:
                    view1.ControllerType = view2.ControllerType;
                    break;
                case BGMerge3ViewChanged.TypeEnum.Comment:
                    view1.Comment = view2.Comment;
                    break;
                case BGMerge3ViewChanged.TypeEnum.Config:
                    view1.ConfigFromString(view2.ConfigToString());
                    break;
                case BGMerge3ViewChanged.TypeEnum.Mappings:
                    view1.Mappings.TransferFrom(view2.Mappings);
                    view1.ComplyFields(view2);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetValue(BGMetaView m)
        {
            if (m == null) return "N/A";
            string result;
            switch (type)
            {
                case BGMerge3ViewChanged.TypeEnum.Name:
                    result = m.Name;
                    break;
                case BGMerge3ViewChanged.TypeEnum.ControllerType:
                    result = m.ControllerType;
                    break;
                case BGMerge3ViewChanged.TypeEnum.Comment:
                    result = m.Comment;
                    break;
                case BGMerge3ViewChanged.TypeEnum.Config:
                    result = m.ConfigToString();
                    break;
                case BGMerge3ViewChanged.TypeEnum.Mappings:
                    result = m.Mappings.MappingsToString();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}