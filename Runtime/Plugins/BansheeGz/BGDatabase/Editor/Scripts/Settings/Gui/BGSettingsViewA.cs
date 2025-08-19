/*
<copyright file="BGSettingsViewA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGSettingsViewA : BGView, BGSettingsViewI
    {
        public abstract int Order { get; }
        public abstract string Name { get; }
    }

    public interface BGSettingsViewI
    {
        int Order { get; }
        string Name { get; }
    }
}