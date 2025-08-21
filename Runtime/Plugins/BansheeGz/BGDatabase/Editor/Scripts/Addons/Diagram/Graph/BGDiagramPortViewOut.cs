/*
<copyright file="BGDiagramPortViewOut.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramPortViewOut : BGDiagramPortA
    {
        public BGDiagramPortViewOut(BGMetaView view)
            : base(false, true, typeof(object))
        {
            portName = $"includes";
            name = GetPortName(view);
        }

        public static string GetPortName(BGMetaView view) => "out_" + view.Id;
    }
}