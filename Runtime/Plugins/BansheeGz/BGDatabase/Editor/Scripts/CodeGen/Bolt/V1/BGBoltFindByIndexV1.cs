/*
<copyright file="BGBoltFindByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGBoltFindByIndexV1 : BGBoltMetaAV1
    {
        private const string EntitiesOutput = "_Entities";
        private const string GetEntitiesMethod = "__getEntities";
        private readonly BGIndex index;

        private static Dictionary<Type, string> Type2Default = new Dictionary<Type, string>()
        {
            //     Bool,
            //     Byte,
            //     Decimal,
            //     Int,
            //     Long,
            //     Short,
            //     String,
            //     Float,
            //     Double,
            {typeof(bool), "false"},
            {typeof(byte), "(byte)0"},
            {typeof(decimal), "0m"},
            {typeof(int), "0"},
            {typeof(long), "0L"},
            {typeof(short), "(short)0"},
            {typeof(string), "\"\""},
            {typeof(float), "0f"},
            {typeof(double), "0d"},
        };
        
        public BGBoltFindByIndexV1(BuildContext context, BGIndex index) : base(context, "FindByIndex" + index.Name)
        {
            this.index = index;
            AddInput( "From");
            AddInput( "To");
            AddInput( "FromInclusive");
            AddInput( "ToInclusive");
            AddOutput(EntitiesOutput);

            //key property
            Add(new BGExtensionClassesIndex(index, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));
            var keyPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(index.Name);

            AddFlowMethod(GetEntitiesMethod, "List<" + typeof(BGEntity).FullName + ">", b =>
            {
                var fieldType = index.Field.ValueType.FullName;
                b.AppendLine("return $.FindEntitiesByIndex(new BGIndexOperatorBetween<$>(flow.GetValue<$>(From), flow.GetValue<$>(To),flow.GetValue<bool>(FromInclusive),flow.GetValue<bool>(ToInclusive)));", 
                    keyPropertyName, fieldType, fieldType, fieldType);
            });

        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            NewInput(b, "From", index.Field.ValueType.FullName, GetDefault());
            NewInput(b, "To", index.Field.ValueType.FullName, GetDefault());
            NewInput(b, "FromInclusive", typeof(bool).FullName, "false");
            NewInput(b, "ToInclusive", typeof(bool).FullName, "false");
            NewOutput(b, EntitiesOutput, "List<" + typeof(BGEntity).FullName + ">", GetEntitiesMethod);

            Requirement(b, "From", EntitiesOutput);
            Requirement(b, "To", EntitiesOutput);
        }
        
        private string GetDefault() => Type2Default.TryGetValue(index.Field.ValueType, out var result ) ? result : null;
    }
}