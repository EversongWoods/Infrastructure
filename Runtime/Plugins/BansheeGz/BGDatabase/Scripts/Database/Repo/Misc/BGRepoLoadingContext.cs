/*
<copyright file="BGRepoLoadingContext.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// context for repo loading
    /// </summary>
    public class BGRepoLoadingContext
    {
        /// <summary>
        /// Called before onload event
        /// </summary>
        public Action OnBeforeFiringOnLoad;
    }
}