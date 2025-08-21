/*
<copyright file="BGCalcGraphViewContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcGraphViewContext
    {
        public readonly BGCalcTypeCode ResultCode;
        public readonly BGCalcGraphTypeEnum ContextType;

        private readonly BGCalcGraph graph;
        private readonly Func<BGCalcGraph> graphProvider;

        public BGCalcGraph Graph => graph ?? graphProvider();

        public BGCalcGraphViewContext(BGCalcGraph graph, BGCalcTypeCode resultCode, BGCalcGraphTypeEnum contextType)
        {
            this.graph = graph;
            ResultCode = resultCode;
            ContextType = contextType;
        }

        public BGCalcGraphViewContext(Func<BGCalcGraph> graphProvider, BGCalcTypeCode resultCode, BGCalcGraphTypeEnum contextType)
        {
            this.graphProvider = graphProvider;
            ResultCode = resultCode;
            ContextType = contextType;
        }
    }
}