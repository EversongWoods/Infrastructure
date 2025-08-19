/*
<copyright file="BGMergeModeEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Merge modes.
    /// 1) Merge- merge 2 repos together
    /// 2) Transfer - moves data from one repo to another
    /// </summary>
    public enum BGMergeModeEnum : byte
    {
        Merge,
        Transfer
    }
}