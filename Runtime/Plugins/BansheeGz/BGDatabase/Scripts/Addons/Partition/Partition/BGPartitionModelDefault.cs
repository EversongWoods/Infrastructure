/*
<copyright file="BGPartitionModelDefault.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.IO;
using System.Linq;

namespace Origine.BGDatabase
{
    /// <summary>
    /// model for partition
    /// </summary>
    public class BGPartitionModelDefault : BGPartitionModelA
    {
        private readonly BGEntity entity;

        public BGEntity Entity => entity;

        public BGPartitionModelDefault(BGEntity entity)
        {
            this.entity = entity;
        }
    }
}