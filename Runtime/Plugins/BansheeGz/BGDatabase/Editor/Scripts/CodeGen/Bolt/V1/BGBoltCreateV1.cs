/*
<copyright file="BGBoltCreateV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltCreateV1 : BGBoltSetterV1
    {
        public const string IndexFieldName = "__234_index";
        public const string IndexValueName = "_Index";
        public const string IndexMethodName = "__234_getindex";

        public BGBoltCreateV1(BuildContext context) : base(context, "Create")
        {
            var f = AddNonSerializableProperty( IndexFieldName, "int");
            f.VariableValue = "-1";
            AddOutput(IndexValueName);

            AddFlowMethod(IndexMethodName, "int", b =>
            {
                b.AppendLine("return $;", IndexFieldName);
            });
        }

        protected override void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("$=$.NewEntity(new BGMetaEntity.NewEntityContext(___e => {", IndexFieldName, BGExtensionClassesMeta.MetaPropertyName);
            b.Indent += 1;
            b.AppendLine("var index = ___e.Index;");
            ForEachField(processor => processor.AddSetterMethod(b), true);
            b.Indent -= 1;
            b.AppendLine("})).Index;");
            
            // b.AppendLine("var index=$.NewEntity().Index;", BGExtensionClassesMeta.MetaPropertyName);
            // b.AppendLine("$=index;", IndexFieldName);
            // ForEachField(processor => processor.AddSetterMethod(b), true);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            NewOutput(b, IndexValueName, "int", IndexMethodName);
            Assignment(b, ControlIn, IndexValueName);
        }
    }
}