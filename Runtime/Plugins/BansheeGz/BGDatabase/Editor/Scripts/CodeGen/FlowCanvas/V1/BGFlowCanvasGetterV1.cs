/*
<copyright file="BGFlowCanvasGetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasGetterV1 : BGFlowCanvasMetaAV1
    {
        protected const string EntityName = "_Entity";
        protected const string EntityGetMethod = "__getEntity";
        protected const string ExistsName = "_Exists";
        protected const string ExistsGetMethod = "__getExists";
        protected const string GetIdMethod = "GetId";

        protected BGFlowCanvasGetterV1(BuildContext context, string postfix) : base(context, postfix)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen));

            // ForEachField(processor => processor.AddOutput(builder));

            ForEachField(processor => processor.AddGetterMethod( Locator));

            // AddOutput(builder, EntityName);
            // AddOutput(builder, ExistsName);
            Locator.AddMethodWithKeyParameter(this, EntityGetMethod, typeof(BGEntity).FullName, b =>
            {
                b.AppendLine("return $.GetEntity($);", BGExtensionClassesMeta.MetaPropertyName, Locator.KeyParameterToIndex());
            });
            Locator.AddMethodWithKeyParameter(this, ExistsGetMethod, typeof(bool).FullName, b =>
            {
                Locator.ExistMethod(b);
            });

        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);

            AdditionalDefinitionMethod(b);

            var locator = Locator;
            NewOutputWithRequirement(b, EntityName, typeof(BGEntity).FullName, Locator.FunctionWithKeyParameter(EntityGetMethod));
            NewOutputWithRequirement(b, ExistsName, typeof(bool).FullName, Locator.FunctionWithKeyParameter(ExistsGetMethod));
            ForEachField(processor =>
            {
                processor.NewOutput(b, locator);
                // Requirement(b, locator.FieldName,processor.FieldName);
            });
        }

        protected abstract void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b);

        protected void AddGetIdMethod()
        {
            Locator.AddMethodWithKeyParameter(this, GetIdMethod, "string", b =>
            {
                b.AppendLine("return $.GetEntity($).Id.ToString();", BGExtensionClassesMeta.MetaPropertyName, Locator.KeyParameterToIndex());
            });
        }

        protected static void NewOutputWithRequirement(BGCodeGenBuilder.BuilderI b, string name, string type, string methodName)
        {
            NewOutput(b, name, type, methodName);
            // Requirement(b, dependsOn,name);
        }
    }
}