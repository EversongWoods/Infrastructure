/*
<copyright file="BGFlowCanvasViewGetV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasViewGetV1 : BGFlowCanvasViewAV1
    {
        public BGFlowCanvasViewGetV1(BuildContext context) : base(context, "Entity")
        {
            ClassName = context.ClassNameProvider(context.View.Name) + "_Get";

            var getter = new Method("Get", "T", b =>
            {
                b.AppendLine("$.value.Get<T>(name);", entityFieldName);
            }, new MethodArg("name", "string"));
            getter.Add(new GenericParameter("T"));
            Add(getter);
        }

        protected override void DefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("AddValueOutput<string>(\"_metaName\", () => $.value.MetaName);", entityFieldName);
            b.AppendLine("AddValueOutput<int>(\"_index\", () => $.value.Index);", entityFieldName);
            b.AppendLine("AddValueOutput<string>(\"_ID\", () => $.value.Id.ToString());", entityFieldName);

            
            view.DelegateMeta.ForEachField(field =>
            {
                b.AppendLine("AddValueOutput<$>(\"$\", ()=> Get<$>(\"$\"));", field.ValueType.FullName, field.Name, field.ValueType.FullName, field.Name);
            });
        }
    }
}