/*
<copyright file="BGEntitiesServiceColumn.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGEntitiesServiceColumn : BGTableView<BGEntity>.Column, BGEntitiesColumnI
    {
        internal static readonly BGId IdId = new BGId("0j5h6+Lwn0ewQ8jLDSdB5g");
        internal static readonly BGId DeleteId = new BGId("9lphVHAqxUWBt2frnu7DwQ");
        internal static readonly BGId ValidId = new BGId("gF/JHCtLxkSlRuwSLY5shQ");
        internal static readonly BGId IndexId = new BGId("euWR8mIRgkGT8YGvjtG+eA");
        internal static readonly BGId SelectedId = new BGId("ytYyC/RwDEK4LJkx9IFlZw");
        internal static readonly BGId PopupEditorId = new BGId("7mKO5CjaxEqSwNpDbat99A");
        internal static readonly BGId DataProtectionEditId = new BGId("Fj2aEAE+q0e/KEb6nPZiwA");

        public BGEntitiesServiceColumn(BGId columnId, string name) : base(name)
        {
            ColumnId = columnId.ToString();
        }
        public string ColumnId { get; }
    }
}