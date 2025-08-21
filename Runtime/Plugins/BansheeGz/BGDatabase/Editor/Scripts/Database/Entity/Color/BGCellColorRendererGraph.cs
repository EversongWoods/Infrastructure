/*
<copyright file="BGCellColorRendererGraph.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererGraph : BGCellColorRenderer
    {
        private readonly Dictionary<Color32, Texture2D> color2Texture = new Dictionary<Color32,  Texture2D>();
        protected readonly BGCalcGraph graph; 
        public BGCellColorRendererGraph(BGColoringModelCell settings) : base(settings)
        {
            if (settings?.GraphModel != null && !string.IsNullOrWhiteSpace(settings.GraphModel.Graph))
            {
                graph = BGCalcGraph.ExistingGraph();
                graph.FromJsonString(settings.GraphModel.Graph);
            }
        }
        public override Texture2D GetTexture(BGEntityCellRendererContext context)
        {
            if (graph == null) return null;

            var cont = BGCalcFlowContext.Get();
            Color color;
            try
            {
                cont.CurrentEntity = context.Entity;
                cont.Graph = graph;
                cont.GraphType = BGCalcGraphTypeEnum.CalculatedField;
                color = graph.Execute<Color>(cont);
            }
            finally
            {
                BGCalcFlowContext.Return(cont);
            }

            if (color.a <0.0001f) return null;
            if (color2Texture.TryGetValue((Color32)color, out var tuple)) return tuple != null ? tuple : Set(color);
            return Set(color);
        }

        private Texture2D Set(Color color)
        {
            var texture = BGEditorUtility.Texture1X1(color);
            color2Texture[color] = texture;
            return texture;
        }
    }
}