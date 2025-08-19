/*
<copyright file="BGCalcVarsOwnerI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for variables owner
    /// </summary>
    public interface BGCalcVarsOwnerI : BGCalcVarsOwnerBaseI
    {
        /// <summary>
        /// Get variables container
        /// </summary>
        BGCalcVarContainer GetVars(bool createIfMissing = false);
    }
}