/*
<copyright file="BGBehaviorCountV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorCountV1 : BGBehaviorMetaAV1
    {
        public const string ResultFieldName = "Result";

        public BGBehaviorCountV1(BuildContext context) : base(context) => AddVariable(ResultFieldName, "int");

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b) 
        {
            base.OnStartMethodInternal(b);
            b.AppendLine("$.Value = $.CountEntities;", ResultFieldName, BGExtensionClassesMeta.MetaPropertyName);
        }
    }
}