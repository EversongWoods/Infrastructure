/*
<copyright file="BGBindersTableGraph.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGBindersTableGraph : BGBindersTable<BGDBGraph>
    {
        private BGDataBinderBatchGo batchBinder;
        private static BGCalcGraph CurrentGraph;
        private static BGDataBinderBatchGo CurrentBatchBinder;
        private static BGDBGraph CurrentBinder;
        private static int CurrentBinderIndex;

        public BGBindersTableGraph(BGDataBinderBatchGo binder) : base("Graph binders", binder, () =>
            {
                if (binder.GraphBinders != null)
                    foreach (var graphBinder in binder.GraphBinders)
                        graphBinder.SetContext(binder.gameObject, false);

                return binder.GraphBinders ?? new List<BGDBGraph>();
            }, .4f)
        {
            batchBinder = binder;
        }

        protected override Type GetValueType(BGDBGraph binder) => typeof(string);

        protected override void ShowResult(BGDBGraph item, float totalWidth)
        {
            string text;
            try
            {
                item.SetContext(batchBinder.gameObject);
                var valueToBind = item.ValueToBind;
                text = valueToBind == null ? "null" : valueToBind.ToString();
            }
            catch (Exception e)
            {
                text = "ERROR: " + e.Message;
            }

            GUILayout.TextArea(text, BGStyle.Editor_textArea, GUILayout.Width(totalWidth));
        }

        protected override void AddColumnsInternal(float availableSpace)
        {
            columns.Add(new Column(availableSpace / 2, "Type", "Result type", (i, binder, options) =>
            {
                var myBinder = (BGDBGraph)binder;
                var typeCode = BGCalcTypeCodeRegistry.Get(myBinder.TypeCode);
                if (!GUILayout.Button(typeCode.Name, BGStyle.CellButtonLB, options)) return;
                var typeCodes = BGEditorDataBinderGraphGo.TypeOptions;
                var menu = new GenericMenu();
                foreach (var code in typeCodes)
                    menu.AddItem(new GUIContent(code.Name), Equals(typeCode, code), c =>
                    {
                        var selectedCode = (BGCalcTypeCode)c;
                        if (myBinder.TypeCode == selectedCode.TypeCode) return;
                        myBinder.EnsureGraph();
                        if (!BGEditorDataBinderGraphGo.ConfirmSetResultRemoval(myBinder.Graph, batchBinder)) return;
                        myBinder.TypeCode = selectedCode.TypeCode;
                    }, code);

                menu.ShowAsContext();
            }));

            columns.Add(new Column(availableSpace / 2, "Graph", "Calculation graph", (i, binder, options) =>
            {
                var myBinder = (BGDBGraph)binder;
                if (GUILayout.Button("Edit", BGStyle.CellButtonLB, options))
                {
                    myBinder.EnsureGraph();
                    OpenGraph(i, batchBinder, myBinder, BGCalcTypeCodeRegistry.Get(myBinder.TypeCode));
                }
            }));
        }

        private static void OpenGraph(int index, BGDataBinderBatchGo batchGo, BGDBGraph binder, BGCalcTypeCode typeCode)
        {
            // if (CurrentGraph != null) CurrentGraph.OnAnyChange -= Save;
            CurrentBatchBinder = batchGo;
            CurrentBinder = binder;
            CurrentBinderIndex = index;
            CurrentGraph = binder.EnsureGraph();
            // CurrentGraph.OnAnyChange -= Save;
            // CurrentGraph.OnAnyChange += Save;
            BGCalcWindow.OpenWindow(
                new BGCalcGraphViewContext(() => CurrentGraph == binder.Graph ? CurrentGraph : null,
                    typeCode,
                    BGCalcGraphTypeEnum.GraphBinder)
                , Save);
        }

        private static void Save()
        {
            if (CurrentGraph == null || CurrentBinder == null || CurrentBatchBinder == null) return;
            //this does not work!
            /*
            Undo.RecordObject(CurrentBatchBinder, "changing graph");
            var graphContent = CurrentGraph.ToBytes();
            CurrentBinder.GraphContent = Convert.ToBase64String(graphContent);
        */
            var serializedObject = new SerializedObject(CurrentBatchBinder);
            var bindersProp = serializedObject.FindProperty("graphBinders");
            var graphBinderProp = bindersProp.GetArrayElementAtIndex(CurrentBinderIndex);
            var prop = graphBinderProp.FindPropertyRelative("graphContent");
            var graphContent = CurrentGraph.ToBytes();
            prop.stringValue = Convert.ToBase64String(graphContent);

            serializedObject.ApplyModifiedProperties();
        }

        protected override void ClearAll(BGDBGraph binder)
        {
            base.ClearAll(binder);
            binder.GraphContent = null;
        }
        protected override BGDBGraph Add()
        {
            var graph = new BGDBGraph();
            batchBinder.EnsureGraphBinders().Add(graph);
            return graph;
        }
        protected override void Delete(BGDBGraph binder) => batchBinder.GraphBinders.Remove(binder);

    }
}