/*
<copyright file="BGMenuItemMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGMenuItemMeta  : BGMenuItemI<BGMetaEntity>
    {
    }

    public abstract class BGMenuItemMetaDefault : BGMenuItemMeta
    {
        public virtual bool IsOn(BGMetaEntity meta) => false;
        public virtual bool IsDisabled(BGMetaEntity meta) => false;
        public bool IsSupported(BGMetaEntity @object) => true;
        public abstract string GetMenuName(BGMetaEntity meta);
        public abstract void Run(BGMetaEntity meta);
    }
}