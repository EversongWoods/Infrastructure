/*
<copyright file="BGEventsDelegatesHolder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Helper class for internal usage
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BGEventsDelegatesHolder<T> where T : EventArgs
    {
        public EventHandler<T> Handler;
    }
}