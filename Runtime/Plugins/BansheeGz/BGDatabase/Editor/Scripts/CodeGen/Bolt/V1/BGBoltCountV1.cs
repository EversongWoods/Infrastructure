/*
<copyright file="BGBoltCountV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltCountV1 : BGBoltMetaAV1
    {
        public const string CountFieldName = "count";
        public const string CountMethodName = "Count";

        public BGBoltCountV1(BuildContext context) : base(context, "Count")
        {
            AddOutput(CountFieldName);
            AddFlowMethod( CountMethodName, "int", b => b.AppendLine("return $.CountEntities;", BGExtensionClassesMeta.MetaPropertyName));
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b) 
        {
            base.DefinitionMethodInternal(b);
            NewOutput(b, CountFieldName, "int", CountMethodName);
        }
    }
}