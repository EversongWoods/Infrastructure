/*
<copyright file="BGFieldManagerInlinedA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerInlinedA<T> : BGFieldManagerA, BGFieldManagerInlinedI
    {
//        protected BGField<T> field;
//        protected BGEntity entity;
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
//            this.entity = entity;

            BGField<T> myField;
            try
            {
                myField = (BGField<T>)field;
            }
            catch (InvalidCastException e)
            {
                Debug.LogError(BGUtil.Format("Can not cast field ($) of type ($) to typed field with value of type ($)", field.FullName, field.GetType().FullName, typeof(T).FullName));
                Debug.LogException(e);
                throw;
            }

            //!!! obsolete
            //Editor(() => myField[entity.Index], b => myField[entity.Index] = b, value => ShowEditor(value, fieldContext));

            //new version
            var val = myField[entity.Index];
            var newValue = ShowEditor(val, fieldContext);
            if (!Equals(val, newValue)) myField[entity.Index] = newValue;
        }

        [Obsolete("This method is super slow - Use  ShowEditor/Set methods instead ")]
        protected void Editor(Func<T> getter, Action<T> setter, Func<T, T> editor)
        {
            var val = getter();
            var newValue = editor(val);
            if (!Equals(val, newValue)) setter(newValue);
        }

        protected abstract T ShowEditor(T value, BGFieldViewContext fieldContext);

        protected static GUIStyle GetStyle(BGFieldViewContext fieldContext)
        {
            return fieldContext.Last ? BGStyle.Cell : BGStyle.CellLB;
        }
    }

    public interface BGFieldManagerInlinedI
    {
    }
}