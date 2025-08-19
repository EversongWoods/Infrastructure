/*
<copyright file="BGCalcVarsLiteOwnerI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// container with lite variables
    /// </summary>
    public interface BGCalcVarsLiteOwnerI : BGCalcVarsOwnerBaseI
    {
        /// <summary>
        /// Get variables container
        /// </summary>
        BGCalcVarLiteContainer GetVars(bool createIfMissing = false);
    }
}