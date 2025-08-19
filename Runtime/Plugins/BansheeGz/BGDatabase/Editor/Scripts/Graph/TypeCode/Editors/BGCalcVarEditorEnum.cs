/*
<copyright file="BGCalcVarEditorEnum.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVarEditorEnum : BGCalcVarEditorA
    {
        public override int TypeCode => BGCalcTypeCodeEnum.Code;
        public override bool CustomAddHandler => true;

        public override VarAddHandlerI VarAddHandler => new AddHandler();


        public override void Edit(BGCalcVar variable, BGFieldViewContext ctx)
        {
            // var enumType = ((BGCalcVarTypeCodeEnum)variable.Code).EnumType;

            variable.Value = EditorGUILayout.EnumPopup((Enum)variable.Value, BGStyle.CellPopup, ctx.Options);
        }

        private class AddHandler : VarAddHandlerI
        {
            private string enumTypeAsString;

            public void Gui()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label("Enum type", BGStyle.Editor_label);
                    enumTypeAsString = EditorGUILayout.TextField(enumTypeAsString, BGStyle.Editor_textField);
                });
            }

            public void Create(BGCalcGraph graph, string newName)
            {
                if (string.IsNullOrEmpty(enumTypeAsString)) throw new Exception($"enum type can not be empty");
                var enumType = BGUtil.GetType(enumTypeAsString);
                if (enumType == null) throw new Exception($"can not load type with name {enumTypeAsString}");
                if (!enumType.IsEnum) throw new Exception($"type with name {enumTypeAsString} is not enum!");
                var typeCode = new BGCalcTypeCodeEnum(enumType);

                BGEditorUtility.CatchException(() =>
                {
                    BGCalcVar.Create(graph, newName, typeCode);
                });
            }
        }
    }
}