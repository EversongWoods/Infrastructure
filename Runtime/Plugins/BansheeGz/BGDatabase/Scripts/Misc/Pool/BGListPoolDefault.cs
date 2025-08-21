/*
<copyright file="BGListPoolDefault.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Generic default list pool with static instance  
    /// </summary>
    public class BGListPoolDefault<T> : BGObjectPool<List<T>>
    {
        public static readonly BGListPoolDefault<T> I = new BGListPoolDefault<T>();

        private BGListPoolDefault() : base(() => new List<T>(), list => list.Clear())
        {
        }
    }
}