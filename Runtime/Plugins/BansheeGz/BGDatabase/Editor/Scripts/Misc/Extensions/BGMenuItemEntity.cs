/*
<copyright file="BGMenuItemEntity.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGMenuItemEntity : BGMenuItemI<BGEntity>
    {
    }
    public abstract class BGMenuItemEntityDefault : BGMenuItemEntity
    {
        public virtual bool IsOn(BGEntity entity) => false;
        public virtual bool IsDisabled(BGEntity entity) => false;
        public virtual bool IsSupported(BGEntity @object) => true;
        public abstract string GetMenuName(BGEntity entity);
        public abstract void Run(BGEntity entity);
    }
}