/*
<copyright file="BGEntityCellRendererI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGEntityCellRendererI
    {
        int Priority { get; }
        BGEntityCellRendererFilter Filter { get; }
        void RenderCell(BGEntityCellRendererContext context);
        void Reset();
    }
}