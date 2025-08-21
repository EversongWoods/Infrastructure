/*
<copyright file="BGFieldCalcI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// interface for calculated field 
    /// </summary>
    public interface BGFieldCalcI
    {
        /// <summary>
        /// Default field graph to be used for each row
        /// </summary>
        BGCalcGraph Graph { get; set; }

        /// <summary>
        /// result type of graph calculations
        /// </summary>
        BGCalcTypeCode ResultCode { get; }
    }
}