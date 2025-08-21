/*
<copyright file="BGMonitorPage.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public abstract class BGMonitorPage
    {
        public abstract string Name { get; }
        public abstract void Gui();
    }
}