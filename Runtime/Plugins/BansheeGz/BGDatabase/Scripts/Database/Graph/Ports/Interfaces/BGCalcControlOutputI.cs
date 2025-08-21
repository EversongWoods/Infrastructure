/*
<copyright file="BGCalcControlOutputI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// control flow output port
    /// </summary>
    public interface BGCalcControlOutputI : BGCalcPortI
    {
        /// <summary>
        /// get connected input control port
        /// </summary>
        BGCalcControlInputI ConnectedPort { get; }
    }
}