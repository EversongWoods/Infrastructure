/*
<copyright file="BGBoltViewAV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBoltViewAV1 : BGBoltV1
    {
        protected static string entityFieldName = "__entity";
        protected readonly BGMetaView view;
        protected string GetEntity => $"flow.GetValue<BGEntity>({entityFieldName})";

        protected readonly BuildContext context;

        protected BGBoltViewAV1(BuildContext context) : base(context)
        {
            this.context = context;
            view = context.View;

            Extends = "Unit";

            AddInput(entityFieldName);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b) => NewInput(b, entityFieldName, "BGEntity");

        public class BuildContext : BGBoltV1.BuildContext
        {
            public readonly BGMetaView View;
            public readonly Func<BGField, string> FieldNameProvider;
            public readonly Func<string, string> ClassNameProvider;

            public BuildContext(int version, BGMetaView view, Func<BGField, string> fieldNameProvider, Func<string, string> classNameProvider, string category) :base(category)
            {
                View = view;
                FieldNameProvider = fieldNameProvider;
                ClassNameProvider = classNameProvider;
            }
        }
    }
}