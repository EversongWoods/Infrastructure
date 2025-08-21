/*
<copyright file="BGFlowCanvasFindByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasFindByIndexV1 : BGFlowCanvasMetaAV1
    {
        private const string EntitiesOutput = "_Entities";
        private const string GetEntitiesMethod = "__getEntities";
        private readonly BGIndex index;

        public BGFlowCanvasFindByIndexV1(BuildContext context, BGIndex index) : base(context, "FindByIndex" + index.Name)
        {
            this.index = index;
            Add(new BGExtensionClassesIndex(index, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);

            var fieldType = index.Field.ValueType.FullName;
            NewInput(b, "From", fieldType);
            NewInput(b, "To", fieldType);
            NewInput(b, "FromInclusive", "bool");
            NewInput(b, "ToInclusive", "bool");

            var keyPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(index.Name);

            b.AppendLine("ValueHandler<List<BGEntity>> $ = () =>", GetEntitiesMethod);
            using (b.Braces)
            {
                b.AppendLine("return $.FindEntitiesByIndex(new BGIndexOperatorBetween<$>(From.value, To.value, FromInclusive.value,ToInclusive.value));", 
                    keyPropertyName, fieldType);
            }
            b.AppendLine(";");

            NewOutput(b, EntitiesOutput, "List<" + typeof(BGEntity).FullName + ">", GetEntitiesMethod);
        }
    }
}