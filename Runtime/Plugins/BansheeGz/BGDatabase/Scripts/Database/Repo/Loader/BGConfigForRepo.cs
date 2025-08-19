/*
<copyright file="BGConfigForRepo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// IS IT USED ??
    /// </summary>
    public class BGConfigForRepo
    {
        private readonly string assetPath;
        private readonly int assetId;

        public string AssetPath => assetPath;

        public int AssetId => assetId;

        public BGConfigForRepo(string assetPath, int assetId)
        {
            this.assetPath = assetPath;
            this.assetId = assetId;
        }
    }
}