/*
<copyright file="BGBehaviorCreateV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorCreateV1 : BGBehaviorSetterV1
    {
        public BGBehaviorCreateV1(BuildContext context) : base(context)
        {
            AddVariable(IndexFieldName, "int", 0);
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("$.Value = $.NewEntity(new BGMetaEntity.NewEntityContext(___e => {", IndexFieldName, BGExtensionClassesMeta.MetaPropertyName);
            b.Indent += 1;
            b.AppendLine("var $ = ___e.Index;", IndexVarName);
            ForEachField(processor => CheckInclude(b, processor.FieldName, () => processor.AddSetValue(b)), true);
            b.Indent -= 1;
            b.AppendLine("})).Index;");
        }
    }
}