/*
<copyright file="BGFlowCanvasViewSetV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasViewSetV1 : BGFlowCanvasViewAV1
    {
        public BGFlowCanvasViewSetV1(BuildContext context) : base(context, "_Entity")
        {
            ClassName = context.ClassNameProvider(context.View.Name)  + "_Set";
        }

        protected override void DefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            IterateFields(field => b.AppendLine("var __$ = AddValueInput<$>(\"$\");", field.Name, field.ValueType.FullName, field.Name));

            
            b.AppendLine("var $ = AddFlowOutput(\"$\");", BGFlowCanvasV1.ControlOut, BGFlowCanvasV1.ControlOut);
            b.AppendLine("FlowHandler _enter = flow =>");
            using (b.Braces)
            {
                b.AppendLine("var entity = $.value;", entityFieldName);
                IterateFields(field => b.AppendLine("if(__$.isConnected) entity.Set<$>(\"$\", __$.value);", field.Name, field.ValueType.FullName, field.Name, field.Name));
                BGFlowCanvasV1.CallOut(b);
            }
            b.AppendLine(";");
            
            b.AppendLine("var $ = AddFlowInput(\"$\", _enter);", BGFlowCanvasV1.ControlIn, BGFlowCanvasV1.ControlIn);
        }

        private void IterateFields(Action<BGField> action) => view.DelegateMeta.ForEachField(action, field => !field.ReadonlyFinal);
    }
}