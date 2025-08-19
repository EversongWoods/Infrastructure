/*
<copyright file="BGFlowCanvasDeleteV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasDeleteV1 : BGFlowCanvasMetaAV1
    {
        public BGFlowCanvasDeleteV1(BuildContext context) : base(context,"Delete")
        {
        }

        public override Action<BGCodeGenBuilder.BuilderI> EnterMethod => Enter;

        private void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("var index = $($);", BGFlowCanvasLocatorV1.GetIndexMethod, IndexFieldName);
            b.AppendLine("$.GetEntity(index).Delete();", BGExtensionClassesMeta.MetaPropertyName);
        }

        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateByIndex();
    }
}