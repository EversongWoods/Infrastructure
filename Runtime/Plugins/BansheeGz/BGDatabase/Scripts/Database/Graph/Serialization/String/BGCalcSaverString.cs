/*
<copyright file="BGCalcSaverString.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// graph JSON writer
    /// </summary>
    public class BGCalcSaverString
    {
        private readonly BGCalcGraph graph;

        public BGCalcSaverString(BGCalcGraph graph) => this.graph = graph;

        /// <summary>
        /// convert graph to JSON string
        /// </summary>
        public string Save() => JsonUtility.ToJson(new BGCalcGraphModel(graph));
    }
}