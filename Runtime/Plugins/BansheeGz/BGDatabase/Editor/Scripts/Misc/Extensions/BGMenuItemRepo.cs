/*
<copyright file="BGMenuItemRepo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGMenuItemRepo  : BGMenuItemI<BGRepo>
    {
    }
    public abstract class BGMenuItemRepoDefault : BGMenuItemRepo
    {
        public virtual bool IsOn(BGRepo repo) => false;
        public virtual bool IsDisabled(BGRepo repo) => false;
        public bool IsSupported(BGRepo @object) => true;
        public abstract string GetMenuName(BGRepo repo);
        public abstract void Run(BGRepo repo);
    }
}