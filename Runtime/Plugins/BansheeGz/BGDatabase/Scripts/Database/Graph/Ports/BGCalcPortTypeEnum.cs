/*
<copyright file="BGCalcPortTypeEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// all possible port types
    /// </summary>
    public enum BGCalcPortTypeEnum : byte
    {
        ControlIn,
        ControlOut,
        ValueIn,
        ValueOut
    }
}