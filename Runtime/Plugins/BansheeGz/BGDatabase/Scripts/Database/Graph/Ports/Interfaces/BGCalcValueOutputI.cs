/*
<copyright file="BGCalcValueOutputI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for value output port
    /// </summary>
    public interface BGCalcValueOutputI : BGCalcPortI //, BGCalcVarOwnerI
    {
        /// <summary>
        /// Get port value
        /// </summary>
        Func<BGCalcFlowI, object> GetValue { get; }
    }
}