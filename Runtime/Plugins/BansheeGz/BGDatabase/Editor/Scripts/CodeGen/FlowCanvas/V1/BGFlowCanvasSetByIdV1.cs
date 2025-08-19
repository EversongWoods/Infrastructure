/*
<copyright file="BGFlowCanvasSetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasSetByIdV1 : BGFlowCanvasSetterV1
    {
        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateById();


        public BGFlowCanvasSetByIdV1(BuildContext context) : base(context, "SetById")
        {
        }
    }
}