/*
<copyright file="BGFlowCanvasGetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasGetByNameV1 : BGFlowCanvasGetterV1
    {
        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateByName();

        public BGFlowCanvasGetByNameV1(BuildContext context) : base(context, "GetByName") => AddGetIdMethod();

        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            NewOutputWithRequirement(b, IndexFieldName, "int", Locator.FunctionWithKeyParameter(BGFlowCanvasLocatorV1.GetIndexMethod));
            NewOutputWithRequirement(b, IdFieldName, "string", Locator.FunctionWithKeyParameter(GetIdMethod));
        }
    }
}