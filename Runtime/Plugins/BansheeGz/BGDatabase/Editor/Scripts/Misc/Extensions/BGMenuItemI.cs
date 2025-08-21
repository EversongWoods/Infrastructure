/*
<copyright file="BGMenuItemI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGMenuItemI<T>
    {
        string GetMenuName(T @object);
        bool IsOn(T @object);
        bool IsDisabled(T @object);
        bool IsSupported(T @object);
        void Run(T @object);
    }
}