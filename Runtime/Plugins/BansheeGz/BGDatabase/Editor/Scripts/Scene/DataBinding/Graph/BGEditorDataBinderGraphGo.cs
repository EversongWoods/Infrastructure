/*
<copyright file="BGEditorDataBinderGraphGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Diagnostics;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderGraphGo))]
    public class BGEditorDataBinderGraphGo : BGEditorDataBinderSingleGoA<BGDBGraph>
    {
        public static readonly BGCalcTypeCode[] TypeOptions =
        {
            BGCalcTypeCodeRegistry.String,
            BGCalcTypeCodeRegistry.Bool,
            BGCalcTypeCodeRegistry.Int,
            BGCalcTypeCodeRegistry.Float,
            BGCalcTypeCodeRegistry.Object,
            BGCalcTypeCodeRegistry.Long,
        };

        private int targetTypeIndex;
        private BGDataBinderGraphGo dataBinderGraphGo;
        protected override Type TargetType => dataBinderGraphGo.TargetType;

        /*
        private BGCalcGraph graph;

        public BGCalcGraph Graph
        {
            get
            {
                /*
                if (graph != null)
                {
                    if (graph != dataBinderGraphGo.Graph)
                    {
                        graph.OnAnyChange -= Save;
                        graph = dataBinderGraphGo.Graph;
                        graph.OnAnyChange += Save;
                    }
                }
                else
                {
                    graph = dataBinderGraphGo.Graph;
                    graph.OnAnyChange += Save;
                }
                #1#

                return graph;
            }
        }
        */

        private void Save()
        {
            if (dataBinderGraphGo == null) return;
            Undo.RecordObject(dataBinderGraphGo, "Before changing graph");
            dataBinderGraphGo.GraphContent = dataBinderGraphGo.Graph.ToBytes();
        }

        protected override void OnEnableInternal()
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();

            base.OnEnableInternal();
            dataBinderGraphGo = (BGDataBinderGraphGo)target;
            dataBinderGraphGo.Graph.OnAnyChange += Save;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            if (dataBinderGraphGo != null && dataBinderGraphGo.Graph != null) dataBinderGraphGo.Graph.OnAnyChange -= Save;
        }


        protected override void InspectorResult()
        {
            /*
            var error = dataBinderGraphGo.Error;
            if (error != null)
            {
                BGEditorUtility.HelpBox(error, MessageType.Error);
            }
            else 
            */
            if (dataBinderGraphGo.Graph == null)
                //this is not possible
                BGEditorUtility.HelpBox("No graph", MessageType.Error);
            else
            {
                var result = GetResult(out var error, out var benchmark);
                EditorGUILayout.LabelField("Result", result == null ? "null" : result.ToString());
                if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
                else BGEditorUtility.HelpBox($"Executed ok in [{benchmark}] ms.", MessageType.Info);
            }
        }

        private object GetResult(out string error, out long benchmark)
        {
            // BGUtil.Measure("graph updated", () =>
            // {
            error = null;
            benchmark = 0;
            try
            {
                var watch = Stopwatch.StartNew();
                object result;
                var context = BGCalcFlowContext.Get();
                try
                {
                    context.CurrentGameObject = dataBinderGraphGo.gameObject;
                    context.GraphType = BGCalcGraphTypeEnum.GraphBinder;
                    result = dataBinderGraphGo.Graph.Execute(context);
                }
                finally
                {
                    BGCalcFlowContext.Return(context);
                }
                watch.Stop();
                benchmark = watch.ElapsedMilliseconds;
                return result;
            }
            catch (Exception e)
            {
                var unitData = e.Data[BGCalcFlow.UnitExceptionKey] as string;
                error = "Graph throws exception" + (unitData == null ? ":" : " at [" + unitData + "] unit: ") + e.Message;
                return null;
            }
            // });
        }

        protected override void InspectorSource()
        {
            //Live update
            BGEditorUtility.EditorToggle("Live Update", dataBinderGraphGo.LiveUpdate, value =>
            {
                Undo.RecordObject(dataBinderGraphGo, "liveUpdate change");
                dataBinderGraphGo.LiveUpdate = value;
            });

            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Graph result type", BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));
                var index = 4;
                switch (dataBinderGraphGo.TypeCode)
                {
                    case BGCalcTypeCodeString.Code:
                        index = 0;
                        break;
                    case BGCalcTypeCodeBool.Code:
                        index = 1;
                        break;
                    case BGCalcTypeCodeInt.Code:
                        index = 2;
                        break;
                    case BGCalcTypeCodeFloat.Code:
                        index = 3;
                        break;
                    case BGCalcTypeCodeLong.Code:
                        index = 5;
                        break;
                }

                var newIndex = EditorGUILayout.Popup(index, Array.ConvertAll(TypeOptions, t => t.Name).ToArray(), BGStyle.Editor_MiniPopup);
                if (index != newIndex)
                {
                    var graph = dataBinderGraphGo.Graph;
                    if (graph != null)
                    {
                        if (!ConfirmSetResultRemoval(graph, dataBinderGraphGo)) return;

                        Undo.RecordObject(dataBinderGraphGo, "type change");
                        dataBinderGraphGo.TypeCode = TypeOptions[newIndex].TypeCode;
                        ClearTarget();
                    }
                }
            });
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Graph", BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));
                if (!GUILayout.Button("Edit", BGStyle.Button)) return;
                BGCalcWindow.OpenWindow(new BGCalcGraphViewContext(() => dataBinderGraphGo == null ? null : dataBinderGraphGo.Graph,
                    BGCalcTypeCodeRegistry.Get(dataBinderGraphGo.TypeCode),
                    BGCalcGraphTypeEnum.GraphBinder)
                );
            });
        }

        public static bool ConfirmSetResultRemoval(BGCalcGraph graph, UnityEngine.Object binderToSave)
        {
            var setResultUnits = graph.FindUnits(u => u is BGCalcUnitSetResult);
            if (setResultUnits.Count > 0)
                if (!BGEditorUtility.Confirm("If you change graph type, all 'SetResult' units will be removed. You will need to add 'SetResult' unit manually. Do you confirm the action?"))
                    return false;

            Undo.RecordObject(binderToSave, "Change graph type");

            graph.RemoveUnits(setResultUnits);

            return true;
        }

        protected override void InspectorTarget()
        {
            //------------------------- Type
        }
    }
}