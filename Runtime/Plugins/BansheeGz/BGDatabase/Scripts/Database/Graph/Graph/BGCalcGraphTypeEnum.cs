/*
<copyright file="BGCalcGraphTypeEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// all possible graph owners
    /// </summary>
    public enum BGCalcGraphTypeEnum
    {
        CalculatedField,
        GraphBinder,
        Action,
        LiveUpdateHttpParameterValue,
    }
}