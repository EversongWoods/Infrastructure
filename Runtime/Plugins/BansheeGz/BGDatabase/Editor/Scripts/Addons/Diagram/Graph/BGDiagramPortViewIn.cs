/*
<copyright file="BGDiagramPortViewIn.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramPortViewIn : BGDiagramPortA
    {
        public BGDiagramPortViewIn(BGMetaView view, BGMetaEntity meta)
            : base(true, false, typeof(object))
        {
            portName = $"{view.Name} (view)";
            name = GetPortName(view, meta);
        }

        public static string GetPortName(BGMetaView view, BGMetaEntity meta) => "" + view.Id + meta.Id;
    }
}