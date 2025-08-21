/*
<copyright file="BGFieldManagerNullableA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerNullableA<T> : BGFieldManagerA where T : struct
    {
//        private BGEntity entity;
        private BGFieldCachedStructNullableA<T> field;
        protected BGEntityViewContext entityContext;

        protected virtual bool CustomGui => false;

        public override bool CanReceiveKeyboardFocus => false;

        public override void Edit(BGEntityViewContext entityContext, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            this.entityContext = entityContext;
            try
            {
                this.field = (BGFieldCachedStructNullableA<T>)field;
            }
            catch (InvalidCastException e)
            {
                Debug.LogError(BGUtil.Format("Can not cast field ($) of type ($) to typed field with value of type ($)", field.FullName, field.GetType().FullName, typeof(T).FullName));
                Debug.LogException(e);
                throw;
            }

            var value = this.field[entity.Index];
            if (!value.HasValue)
            {
                //------- No value
                if (GUILayout.Button("Create", fieldContext.Last ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB, fieldContext.Options))
                {
                    this.field[entity.Index] = default(T);
                    BGEditorUtility.ResetHotControl();
                }
            }
            else
            {
                //------- with value
                var oldWidth = fieldContext.Width;
                try
                {
                    fieldContext.Set(BGEditorUtility.MinRowHeight, fieldContext.Height);
                    if (BGEditorUtility.RemoveButton(fieldContext))
                    {
                        this.field[entity.Index] = null;
                        BGEditorUtility.ResetHotControl();
                    }
                    else
                    {
                        fieldContext.Set(oldWidth - BGEditorUtility.MinRowHeight, fieldContext.Height);

                        if (CustomGui) ShowCustomGui(field, entity, value.Value, fieldContext);
                        else this.field[entity.Index] = Edit(value.Value, fieldContext);
                    }
                }
                finally
                {
                    fieldContext.Set(oldWidth, fieldContext.Height);
                }
            }
        }

        protected virtual void ShowCustomGui(BGField field, BGEntity entity, T value, BGFieldViewContext context)
        {
        }

        protected abstract T Edit(T value, BGFieldViewContext fieldContext);
    }
}