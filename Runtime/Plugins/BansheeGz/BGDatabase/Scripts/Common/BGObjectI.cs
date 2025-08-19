/*
<copyright file="BGObjectI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// basic interface for object with unique id
    /// </summary>
    public partial interface BGObjectI
    {
        /// <summary>
        /// object's ID
        /// </summary>
        BGId Id { get; }
    }
}