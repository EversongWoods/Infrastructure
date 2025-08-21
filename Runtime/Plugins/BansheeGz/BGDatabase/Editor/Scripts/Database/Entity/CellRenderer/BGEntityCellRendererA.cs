/*
<copyright file="BGEntityCellRendererA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGEntityCellRendererA : BGEntityCellRendererI
    {
        public abstract BGEntityCellRendererFilter Filter { get; }
        public abstract void RenderCell(BGEntityCellRendererContext context);
        public virtual void Reset()
        {
        }
        public virtual int Priority => 0;
    }
}