/*
<copyright file="BGButtonTextProviderGraph.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGButtonTextProviderGraph : BGButtonTextProviderI
    {
        private readonly BGCalcGraph graph;

        public BGButtonTextProviderGraph(BGCalcGraph graph) => this.graph = graph;

        public BGButtonTextResponse GetButtonText(BGButtonTextRequest request)
        {
            var context = BGCalcFlowContext.Get();
            try
            {
                context.CurrentEntity = request.Entity;
                context.Graph = graph;
                context.GraphType = BGCalcGraphTypeEnum.CalculatedField;
                return new BGButtonTextResponse
                {
                    Text = graph.Execute<string>(context)
                };
            }
            finally
            {
                BGCalcFlowContext.Return(context);
            }
        }
    }
}