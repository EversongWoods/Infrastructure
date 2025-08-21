/*
<copyright file="BGFlowCanvasViewAV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasViewAV1 : BGCodeGenClass
    {
        protected static string entityFieldName = "__entity";
        protected readonly BGMetaView view;

        protected BGFlowCanvasViewAV1(BuildContext context, string entityPortName)
        {
            view = context.View;
            
            Extends = "FlowNode";
            
            Add(new Property()
            {
                Type = "ValueInput<BGEntity>",
                VariableName = entityFieldName,
            });
            
            Add(new Method("RegisterPorts", "void", b =>
            {
                b.AppendLine("$ = AddValueInput<BGEntity>(\"$\");", entityFieldName, entityPortName);
                DefinitionMethod(b);
            })
            {
                IsOverride = true,
                AccessLevel = AccessLevel.Protected,
                DoNotUseExpressionBody = true,
            });
            
            Add(new BGCodeGenClass.Attribute("Category", '\"' + context.Category + '\"'));
        }

        protected abstract void DefinitionMethod(BGCodeGenBuilder.BuilderI b);
        
        public class BuildContext
        {
            public readonly BGMetaView View;
            public readonly Func<BGField, string> FieldNameProvider;
            public readonly Func<string, string> ClassNameProvider;
            public readonly string Category;

            public BuildContext(int version, BGMetaView view, Func<BGField, string> fieldNameProvider, Func<string, string> classNameProvider, string category)
            {
                View = view;
                FieldNameProvider = fieldNameProvider;
                ClassNameProvider = classNameProvider;
                Category = category;
            }
        }

    }
}