/*
<copyright file="BGFieldUnityAssetI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// field storing unity assets
    /// </summary>
    public interface BGFieldUnityAssetI
    {
        /// <summary>
        /// get asset key/path by row index
        /// </summary>
        string GetAssetPath(int entityIndex);
        /// <summary>
        /// set asset key/path for row with provided index
        /// </summary>
        void SetAssetPath(int entityIndex, string path);
    }
    /// <summary>
    /// field storing unity assets
    /// </summary>
    public interface BGFieldUnityAssetListI
    {
        /// <summary>
        /// get asset key/path by row index
        /// </summary>
        List<string> GetAssetPaths(int entityIndex);
        /// <summary>
        /// set asset key/path for row with provided index
        /// </summary>
        void SetAssetPaths(int entityIndex, List<string> paths);
    }
}