/*
<copyright file="BGCalcControlInputI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// control flow input port
    /// </summary>
    public interface BGCalcControlInputI : BGCalcPortI
    {
        /// <summary>
        /// execute
        /// </summary>
        Func<BGCalcFlowI, BGCalcControlOutputI> Action { get; }
    }
}