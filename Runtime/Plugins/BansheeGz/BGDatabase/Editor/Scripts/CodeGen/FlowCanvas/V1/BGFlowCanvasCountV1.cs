/*
<copyright file="BGFlowCanvasCountV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasCountV1 : BGFlowCanvasMetaAV1
    {
        public const string CountFieldName = "count";
        public const string CountMethodName = "Count";

        protected override bool RegisterMethodDoNotUseExpressionBody => true;

        public BGFlowCanvasCountV1(BuildContext context) : base(context, "Count")
        {
            // AddOutput(builder, CountFieldName);
            Add(new BGCodeGenClass.Method(CountMethodName, "int", b =>
            {
                b.AppendLine("return $.CountEntities;", BGExtensionClassesMeta.MetaPropertyName);
            }));
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            NewOutput(b, CountFieldName, "int", CountMethodName);
        }
    }
}