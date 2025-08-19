/*
<copyright file="BGFlowCanvasGetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasGetByIndexV1 : BGFlowCanvasGetterV1
    {

        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateByIndex();

        public BGFlowCanvasGetByIndexV1(BuildContext context) : base(context, "GetByIndex") => AddGetIdMethod();
        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b) => NewOutputWithRequirement(b, IdFieldName, "string", Locator.FunctionWithKeyParameter(GetIdMethod));
    }
}