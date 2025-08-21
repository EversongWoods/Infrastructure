/*
<copyright file="BGFlowCanvasSetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasSetterV1 : BGFlowCanvasMetaAV1
    {
        protected BGFlowCanvasSetterV1(BuildContext context, string postfix) : base(context, postfix)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen), true);

            // ForEachField(processor => processor.AddInput(builder), true);
        }

        public override Action<BGCodeGenBuilder.BuilderI> EnterMethod => Enter;

        protected virtual void Enter(BGCodeGenBuilder.BuilderI b)
        {
            //var index=GetIndex(_Id);
            b.AppendLine("var index=$($);", BGFlowCanvasLocatorV1.GetIndexMethod, Locator.FieldName);
            ForEachField(processor =>
            {
                // Locator.FieldName
                processor.AddSetterMethod(b, true);
            }, true);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);

            ForEachField(processor =>
            {
                b.AppendLine("var $ = AddValueInput<$>(\"$\");", processor.FieldName, processor.FieldType, processor.FieldName);
            }, true);
        }

    }
}