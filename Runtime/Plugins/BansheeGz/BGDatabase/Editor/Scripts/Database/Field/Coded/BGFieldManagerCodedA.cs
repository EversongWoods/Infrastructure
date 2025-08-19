/*
<copyright file="BGFieldManagerCodedA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerCodedA<T> : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var storable = (BGStorable<BGFieldCodedValue>)field;
            var codedField = (BGFieldCodedI)field;
            var storedValue = storable.GetStoredValue(entity.Index);

            var style =
                storedValue == null
                    ? fieldContext.Last ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB
                    : fieldContext.Last ? BGStyle.CellButton : BGStyle.CellButtonLB;
            object value = null;
            string error = null;
            try
            {
                value = field.GetValue(entity.Index);
            }
            catch (Exception e)
            {
                style = new GUIStyle(style)
                {
                    normal =
                    {
                        textColor = Color.red
                    }
                };
                error = e.Message ?? "unknown error";
            }

            var buttonText = error ?? (value == null ? "[null]" : value.ToString());
            if (!GUILayout.Button(new GUIContent(buttonText, buttonText), style, fieldContext.Options)) return;
            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();

            var customDelegate = storedValue == null ? "" : storedValue.DelegateClass ?? "";
            BGPopup.Popup("Edit", 700, 80, popup =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    string currentDelegate;
                    if (storedValue == null || string.IsNullOrEmpty(storedValue.DelegateClass))
                    {
                        if (codedField.DelegateInstance == null) currentDelegate = "no delegate.";
                        else currentDelegate = "inherited from field [" + codedField.DelegateInstance.GetType().FullName + "]";
                    }
                    else currentDelegate = "custom delegate";

                    BGEditorUtility.TextField("Delegate (read-only)", currentDelegate, s => {});
                });

                BGEditorUtility.TextField("Custom delegate", customDelegate, v =>
                {
                    customDelegate = v;
                    if (string.IsNullOrEmpty(v)) field.ClearValue(entity.Index);
                    else
                    {
                        var stored = storable.GetStoredValue(entity.Index);
                        if (stored == null)
                        {
                            stored = new BGFieldCodedValue(field, entity);
                            storable.SetStoredValue(entity.Index, stored);
                        }
                        stored.DelegateClass = v;
                    }
                });
            });
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldCodedA<T>)field;
                var delegateTypeName = typed.DelegateClass;
                BGPopup.Popup("Edit settings", 500, 80, popup =>
                {
                    BGEditorUtility.TextField("Delegate full type name", delegateTypeName, s =>
                    {
                        delegateTypeName = s;
                        typed.DelegateClass = delegateTypeName;
                    });

                    OnConfigEdit(typed);
                });
            };
        }

        protected virtual void OnConfigEdit(BGFieldCodedA<T> typed)
        {
            
        }

        protected abstract void NewField(BGMetaEntity meta, string name, Type delegateType);

        public override AddHandler GetAddHandler() => new AddHandlerCoded<T>(NewField);

        internal class AddHandlerCoded<T> : AddHandler
        {
            private readonly Action<BGMetaEntity, string, Type> newField;
            private string delegateTypeName;

            public AddHandlerCoded(Action<BGMetaEntity, string, Type> newField)
            {
                this.newField = newField;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                using (BGUsingEditor.LabelWidth(160))
                {
                    BGEditorUtility.TextField(new GUIContent("Full delegate class name", "Full delegate class name (including namespace)"), delegateTypeName, s => delegateTypeName = s);
                }
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                Type delegateType;
                if (string.IsNullOrEmpty(delegateTypeName)) delegateType = null;
                else
                {
                    delegateType = BGUtil.GetType(delegateTypeName.Trim());
                    if (delegateType == null) throw new BGException("Can not find/load delegate type $", delegateTypeName);
                    if (!typeof(BGCodedFieldDelegateI<T>).IsAssignableFrom(delegateType))
                        throw new BGException("Delegate type $ can not be casted to BGCodedFieldDelegateI with $ generic parameter",
                            delegateTypeName, typeof(T).FullName);
                }
                newField(meta, name, delegateType);
            }
        }
    }
}