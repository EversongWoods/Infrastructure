/*
<copyright file="BGCalcVarsProvider.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for variables provider
    /// </summary>
    public interface BGCalcVarsProvider
    {
        /// <summary>
        /// Try to get a value for variable with provided ID
        /// </summary>
        bool TryGet(BGId variableId, out object value);
    }
}