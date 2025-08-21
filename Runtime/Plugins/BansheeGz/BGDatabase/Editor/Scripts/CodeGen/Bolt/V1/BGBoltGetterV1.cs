/*
<copyright file="BGBoltGetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBoltGetterV1 : BGBoltMetaAV1
    {
        protected const string EntityName = "_Entity";
        protected const string EntityGetMethod = "__getEntity";
        protected const string ExistsName = "_Exists";
        protected const string ExistsGetMethod = "__getExists";
        protected const string GetIdMethod = "GetId";

        protected BGBoltGetterV1(BuildContext context, string postfix) : base(context, postfix)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen));

            ForEachField(processor => processor.AddOutput());

            ForEachField(processor => processor.AddGetterMethod());

            AddOutput(EntityName);
            AddOutput(ExistsName);
            AddFlowMethod(EntityGetMethod, typeof(BGEntity).FullName, b => b.AppendLine("return $.GetEntity(GetIndex(flow));", BGExtensionClassesMeta.MetaPropertyName));
            AddFlowMethod(ExistsGetMethod, typeof(bool).FullName, b => Locator.ExistMethod(b));
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);

            AdditionalDefinitionMethod(b);
            
            var locator = Locator;
            NewOutputWithRequirement(b, EntityName, typeof(BGEntity).FullName, EntityGetMethod, locator.FieldName);
            NewOutputWithRequirement(b, ExistsName, typeof(bool).FullName, ExistsGetMethod, locator.FieldName);
            ForEachField(processor =>
            {
                processor.NewOutput(b);
                Requirement(b, locator.FieldName, processor.FieldName);
            });
        }

        protected abstract void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b);

        protected void AddGetIdMethod() => AddFlowMethod( GetIdMethod, "string", b => b.AppendLine("return $.GetEntity(GetIndex(flow)).Id.ToString();", BGExtensionClassesMeta.MetaPropertyName));
    }
}