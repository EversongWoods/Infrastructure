/*
<copyright file="BGPartitionSaveContext.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Saving context
    /// </summary>
    public class BGPartitionSaveContext
    {
        public readonly string basicPath;
        public readonly BGRepo repo;

        public readonly BGPartitionsModel partitions;

        // public Predicate<BGPartitionModelDefault> partitionFilter;
        public readonly BGMetaPartitionModelProvider provider;
        public readonly BGAddonPartition partitionAddon;

        public BGPartitionSaveContext(string basicPath, BGRepo repo, BGAddonPartition partitionAddon, BGPartitionsModel partitions, BGMetaPartitionModelProvider provider)
        {
            if (string.IsNullOrEmpty(basicPath)) throw new Exception("basicPath can not be null");
            this.basicPath = basicPath;
            this.repo = repo;
            this.partitionAddon = partitionAddon;
            this.partitions = partitions;
            this.provider = provider;
        }
    }
}