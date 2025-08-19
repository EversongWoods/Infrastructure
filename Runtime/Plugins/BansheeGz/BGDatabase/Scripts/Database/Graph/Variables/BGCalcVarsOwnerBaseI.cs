/*
<copyright file="BGCalcVarsOwnerBaseI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for variables owner
    /// </summary>
    public interface BGCalcVarsOwnerBaseI
    {
        /// <summary>
        /// on variables  change
        /// </summary>
        void OnVarsChange();
    }
}