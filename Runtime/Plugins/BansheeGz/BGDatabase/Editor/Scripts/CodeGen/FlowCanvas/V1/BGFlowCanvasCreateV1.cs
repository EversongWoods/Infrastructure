/*
<copyright file="BGFlowCanvasCreateV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasCreateV1 : BGFlowCanvasSetterV1
    {
        public const string IndexFieldName = "__234_index";
        public const string IndexValueName = "_Index";
        public const string IndexMethodName = "__234_getindex";

        public BGFlowCanvasCreateV1(BuildContext context) : base(context, "Create")
        {
            var f = AddNonSerializableProperty(IndexFieldName, "int");
            f.VariableValue = "-1";
            // AddOutput(builder, IndexValueName);

            Add(new BGCodeGenClass.Method(IndexMethodName, "int", b =>
            {
                b.AppendLine("return $;", IndexFieldName);
            }));
        }


        protected override void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("$.NewEntity(new BGMetaEntity.NewEntityContext(___e => {", BGExtensionClassesMeta.MetaPropertyName);
            b.Indent += 1;
            b.AppendLine("var index = ___e.Index;");
            b.AppendLine("$=index;", IndexFieldName);
            ForEachField(processor => processor.AddSetterMethod(b, false), true);
            b.Indent -= 1;
            b.AppendLine("}));");

            // b.AppendLine("var index=$.NewEntity().Index;", BGExtensionClassesMeta.MetaPropertyName);
            // b.AppendLine("$=index;", IndexFieldName);
            // ForEachField(processor => processor.AddSetterMethod(b, false), true);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            NewOutput(b, IndexValueName, "int", IndexMethodName);
            // Assignment(b, ControlIn, IndexValueName);
        }
    }
}