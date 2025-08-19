/*
<copyright file="BGCalcVarEditorEntityRuntime.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorEntityRuntime : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeEntityRuntime.Code;
        public override VarAddHandlerI VarAddHandler => new AddHandler();

        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            var message = "[None]";
            var meta = ((BGCalcTypeCodeEntityRuntime)variable.TypeCode).Meta;
            if (meta == null)
            {
                GUILayout.Label("ERROR: Meta not found", BGStyle.CellLB, ctx.Options);
                return;
            }

            if (variable.Value != null) message = BGEditorUtility.GetEntityName((BGEntity)variable.Value);
            if (!GUILayout.Button(message, BGStyle.CellButton, ctx.Options)) return;

            BGMetaManagerA.GetManager(meta.GetType()).ChoseObject(meta, entity =>
            {
                variable.Value = entity;
            });
        }


        private class AddHandler : VarAddHandlerI
        {
            private string[] metaNames;
            private int metaIndex;

            public AddHandler()
            {
                var metList = BGRepo.I.FindMetas().ConvertAll(m => m.Name);
                metList.Insert(0, "[None]");
                metaNames = metList.ToArray();
            }

            public void Gui()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Meta", BGStyle.Editor_label);
                    metaIndex = EditorGUILayout.Popup(metaIndex, metaNames, BGStyle.Editor_MiniPopup);
                });
            }

            public void Create(BGCalcGraph graph, string newName)
            {
                if (metaIndex == 0) throw new Exception($"Meta is not chosen");
                var meta = BGRepo.I.GetMeta(metaNames[metaIndex]);
                if (meta == null) throw new Exception($"Meta is null");

                BGEditorUtility.CatchException(() =>
                {
                    BGCalcVar.Create(graph, newName, new BGCalcTypeCodeEntityRuntime(meta));
                });
            }
        }
    }
}