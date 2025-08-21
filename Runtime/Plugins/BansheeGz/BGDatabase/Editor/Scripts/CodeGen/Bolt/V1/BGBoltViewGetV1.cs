/*
<copyright file="BGBoltViewGetV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltViewGetV1: BGBoltViewAV1
    {
        private const string metaNameOutput = "_metaName";
        private const string metaNameMethod = "_getMetaName";

        private const string indexNameOutput = "_index";
        private const string indexNameMethod = "_getIndex";
        
        private const string idNameOutput = "_id";
        private const string idNameMethod = "_getId";

        
        public BGBoltViewGetV1(BuildContext context) : base(context)
        {
            ClassName = context.ClassNameProvider(context.View.Name) + "_Get";

            var getter = new Method("_Get", "T", b => b.AppendLine("entity.Get<T>(name);", entityFieldName), 
                new MethodArg("name", "string"), new MethodArg("entity", "BGEntity"));
            getter.Add(new GenericParameter("T"));
            Add(getter);
            
            AddOutput(metaNameOutput);
            AddFlowMethod(metaNameMethod, "string", builder => builder.AppendLine($"return {GetEntity}.MetaName;"));

            AddOutput(indexNameOutput);
            AddFlowMethod(indexNameMethod, "int", builder => builder.AppendLine($"return {GetEntity}.Index;"));
            
            AddOutput(idNameOutput);
            AddFlowMethod(idNameMethod, "string", builder => builder.AppendLine($"return {GetEntity}.Id.ToString();"));
            
            view.DelegateMeta.ForEachField(field =>
            {
                AddOutput(field.Name);
                AddFlowMethod(GetMethodName(field), field.ValueType.FullName, b => b.AppendLine($"_Get<{field.ValueType.FullName}>(\"{field.Name}\", {GetEntity});"));
            });

        }

        private static string GetMethodName(BGField field) => $"_get_{field.Name}";

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            
            NewOutputWithRequirement(b, metaNameOutput, "string", metaNameMethod, entityFieldName);
            NewOutputWithRequirement(b, indexNameOutput, "int", indexNameMethod, entityFieldName);
            NewOutputWithRequirement(b, idNameOutput, "string", idNameMethod, entityFieldName);

            view.DelegateMeta.ForEachField(field => NewOutputWithRequirement(b, field.Name, field.ValueType.FullName, GetMethodName(field), entityFieldName));
        }

    }
}