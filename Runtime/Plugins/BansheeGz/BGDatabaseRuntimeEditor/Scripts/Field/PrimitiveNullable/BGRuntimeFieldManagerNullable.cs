/*
<copyright file="BGRuntimeFieldManagerNullable.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeFieldManagerNullable<T> : BGRuntimeFieldManager where T : struct
    {
        public override void Edit(BGFieldCellContext context)
        {
            var value = (T?)GetValue(context);
            if (!value.HasValue)
            {
                context.styles[0] = context.DefaultButtonCellStyle;
                if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(context))
                {
                    var clicked = GUILayout.Button("create", context.styles[0], BGRuntimeUtility.GetOptions(context.width,  BGRuntimeUtility.MinHeight));
                    BGRuntimeEntitiesTableCustomProcessor.PostProcess(context);
                    if (clicked)
                    {
                        context.field.SetValue(context.entity.Index, default(T));
                        GUIUtility.ExitGUI();
                    }
                }
            }
            else
            {
                context.styles[0] = context.context.guiCustomization.GetCellStyle(context.last ? BGRuntimeStyle.ButtonBackground : BGRuntimeStyle.ButtonBackgroundLB);
                if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(context))
                {
                    var buttonPressed = GUILayout.Button(
                        "",
                        context.styles[0],
                        BGRuntimeUtility.GetOptions(BGRuntimeUtility.MinHeight, BGRuntimeUtility.MinHeight)
                    );
                    if (BGRuntimeUtility.EventIsRepaint)
                    {
                        var lastRect = GUILayoutUtility.GetLastRect();
                        GUI.DrawTexture(new Rect(lastRect.x + 6, lastRect.y + 4, 10, 10), BGBinaryRuntimeResources.BGRemoveIcon.Texture);
                    }
                    BGRuntimeEntitiesTableCustomProcessor.PostProcess(context);

                    if (buttonPressed)
                    {
                        context.field.SetValue(context.entity.Index, null);
                        GUIUtility.ExitGUI();
                    }

                    EditValue(context, BGRuntimeUtility.GetOptions(context.width -  BGRuntimeUtility.MinHeight,  BGRuntimeUtility.MinHeight));
                }
            }
        }

        protected abstract void EditValue(BGFieldCellContext context, GUILayoutOption[] getOptions);

    }
}