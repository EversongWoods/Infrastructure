/*
<copyright file="BGObjectWithNameI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// basic interface for object with unique id and name
    /// </summary>
    public partial interface BGObjectWithNameI : BGObjectI
    {
        /// <summary>
        /// Object's name
        /// </summary>
        string Name { get; }
    }
}