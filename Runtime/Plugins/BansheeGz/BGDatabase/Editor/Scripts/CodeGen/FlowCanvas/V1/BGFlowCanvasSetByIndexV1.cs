/*
<copyright file="BGFlowCanvasSetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasSetByIndexV1 : BGFlowCanvasSetterV1
    {
        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateByIndex();


        public BGFlowCanvasSetByIndexV1(BuildContext context) : base(context, "SetByIndex")
        {
        }
    }
}