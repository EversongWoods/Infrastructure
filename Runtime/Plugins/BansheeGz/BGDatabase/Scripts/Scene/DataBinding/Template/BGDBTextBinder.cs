/*
<copyright file="BGDBTextBinder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Abstract base binder implementation for template data binders
    /// </summary>
    public abstract class BGDBTextBinder
    {
        /// <summary>
        /// Bind the value using provided context
        /// </summary>
        public abstract void Bind(BGDBTextBinderContext context);
    }
}