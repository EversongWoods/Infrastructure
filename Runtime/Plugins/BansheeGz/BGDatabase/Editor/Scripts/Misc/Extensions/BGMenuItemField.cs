/*
<copyright file="BGMenuItemField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGMenuItemField : BGMenuItemI<BGField>
    {
    }
    
    public abstract class BGMenuItemFieldDefault : BGMenuItemField
    {
        public virtual bool IsOn(BGField field) => false;
        public virtual bool IsDisabled(BGField field) => false;
        public bool IsSupported(BGField @object) => true;
        public abstract string GetMenuName(BGField field);
        public abstract void Run(BGField field);
    }
}