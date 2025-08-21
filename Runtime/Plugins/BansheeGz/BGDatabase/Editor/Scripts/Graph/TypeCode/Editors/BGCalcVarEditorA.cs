/*
<copyright file="BGCalcVarEditorA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGCalcVarEditorA
    {
        private static readonly Dictionary<int, BGCalcVarEditorA> Code2Editor = new Dictionary<int, BGCalcVarEditorA>();
        public abstract void Edit(BGCalcVar variable, BGFieldViewContext options);

        public abstract int TypeCode { get; }

        public virtual bool CustomAddHandler => false;

        public static BGCalcVarEditorA Get(int typeCode)
        {
            if (Code2Editor.Count == 0)
            {
                var subtypes = BGUtil.GetAllSubTypes(typeof(BGCalcVarEditorA));
                foreach (var subtype in subtypes)
                {
                    var editor = (BGCalcVarEditorA)Activator.CreateInstance(subtype);
                    Code2Editor.Add(editor.TypeCode, editor);
                }
            }

            return BGUtil.Get(Code2Editor, typeCode);
        }

        public virtual VarAddHandlerI VarAddHandler => null;


        public interface VarAddHandlerI
        {
            void Gui();
            void Create(BGCalcGraph graph, string newName);
        }
    }
}