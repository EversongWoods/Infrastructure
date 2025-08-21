/*
<copyright file="BGFlowCanvasGetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasGetByIdV1 : BGFlowCanvasGetterV1
    {
        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateById();

        public BGFlowCanvasGetByIdV1(BuildContext context) : base(context, "GetById")
        {
            // AddOutput(builder, IndexFieldName);
        }

        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b) => NewOutputWithRequirement(b, IndexFieldName, "int", Locator.FunctionWithKeyParameter(BGFlowCanvasLocatorV1.GetIndexMethod));
    }
}