/*
<copyright file="BGCalcDefinitionContext.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// IS IT USED???
    /// </summary>
    public struct BGCalcDefinitionContext
    {
        public readonly BGCalcGraph graph;

        public BGCalcDefinitionContext(BGCalcGraph graph)
        {
            this.graph = graph;
        }
    }
}