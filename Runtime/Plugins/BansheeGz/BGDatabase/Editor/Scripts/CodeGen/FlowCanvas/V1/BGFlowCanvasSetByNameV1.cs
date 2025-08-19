/*
<copyright file="BGFlowCanvasSetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasSetByNameV1 : BGFlowCanvasSetterV1
    {
        public override BGFlowCanvasLocatorV1 Locator => new BGFlowCanvasLocatorV1.LocateByName();


        public BGFlowCanvasSetByNameV1(BuildContext context) : base(context,"SetByName")
        {
        }
    }
}