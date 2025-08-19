/*
<copyright file="BGObjectPoolDefault.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Generic default object pool with static instance  
    /// </summary>
    public class BGObjectPoolDefault<T> : BGObjectPool<T> where T : new()
    {
        private static readonly BGObjectPoolDefault<T> I = new BGObjectPoolDefault<T>(); 
            
        private BGObjectPoolDefault() : base(() => new T())
        {
        }
        
        /// <summary>
        /// To be used with using operator
        /// </summary>
        public static BGSharedObjectValue<T> SharedObject => new BGSharedObjectValue<T>(I);
    }
}