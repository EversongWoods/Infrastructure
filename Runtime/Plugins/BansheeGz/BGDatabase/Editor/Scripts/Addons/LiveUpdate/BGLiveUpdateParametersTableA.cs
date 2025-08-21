/*
<copyright file="BGLiveUpdateParametersTableA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGLiveUpdateParametersTableA<T> : BGTableView<T> where T : BGLiveUpdateUrl.ParameterWithGraph
    {
        private float nameWidth = 100;
        private float valueWidth = 100;
        private float graphWidth = 100;

        protected readonly BGLiveUpdateUrl url;

        public BGLiveUpdateParametersTableA(string name, BGLiveUpdateUrl url) : base(name, null)
        {
            this.url = url;
            UseScrollView = true;

            Add(new ColumnString("Name", parameter => parameter.Name, (parameter, s) => parameter.Name = s)
            {
                GetWidth = () => nameWidth,
                SetWidth = w => nameWidth = w
            });
            Add(new ColumnString("Value", parameter =>
            {
                if (parameter.Graph == null) return parameter.Value;
                var context = BGCalcFlowContext.Get();
                try
                {
                    context.Graph = parameter.Graph;
                    context.GraphType = BGCalcGraphTypeEnum.LiveUpdateHttpParameterValue;
                    return parameter.Graph.Execute<string>(context);
                }
                finally
                {
                    BGCalcFlowContext.Return(context);
                }
            }, (parameter, s) => parameter.Value = s)
            {
                GetWidth = () => valueWidth,
                SetWidth = w => valueWidth = w,
                IsDisabled = parameter => parameter.Graph != null
            });

            Add(new Column("Graph")
            {
                Gui = (parameter, context) =>
                {
                    if (parameter.Graph == null)
                    {
                        if (!GUILayout.Button("Create", BGStyle.CellButtonLB, context.Options)) return;
                        parameter.Graph = BGCalcGraph.NewGraph(BGCalcTypeCodeRegistry.String);
                    }
                    else
                    {
                        context.WithWidthHeight(context.Width * .5f, context.Height, () =>
                        {
                            if (GUILayout.Button("Edit [" + parameter.Graph.UnitsCount + "]", BGStyle.CellButtonLB, context.Options))
                            {
                                BGCalcWindow.OpenWindow(new BGCalcGraphViewContext(parameter.Graph, BGCalcTypeCodeRegistry.String, BGCalcGraphTypeEnum.LiveUpdateHttpParameterValue),
                                    () => BGRepo.I.Events.FireAnyChange());
                            }

                            if (GUILayout.Button("Delete", BGStyle.CellButtonLB, context.Options))
                            {
                                parameter.Graph = null;
                            }
                        });
                    }
                },
                GetWidth = () => graphWidth,
                SetWidth = w => graphWidth = w,
            });

            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, parameter => "", OnDelete)
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
            });
        }

        protected abstract void OnDelete(T obj);
    }
}