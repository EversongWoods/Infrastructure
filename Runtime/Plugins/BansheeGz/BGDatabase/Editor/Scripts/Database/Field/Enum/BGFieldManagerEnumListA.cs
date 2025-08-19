/*
<copyright file="BGFieldManagerEnumListA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEnumListA<T> : BGFieldManagerA where T : struct, IComparable, IConvertible, IFormattable
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var enumField = (BGFieldEnumListA<T>)field;
            if (!Button(enumField, entity, fieldContext)) return;

            context.SetLastUpdatedFieldId(field.Id);

            var table = new BGEnumTable(enumField.EnumType, () => enumField[entity.Index], enums => enumField[entity.Index] = enums);
            BGPopup.Popup("Select enum values", 270, 400, popup =>
            {
                if (BGEditorUtility.Button("Clear value"))
                {
                    enumField[entity.Index] = null;
                    BGEditorUtility.ExitGui();
                }
                table.Gui(popup);
            });
        }

        protected virtual bool Button(BGFieldEnumListA<T> field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var text = GetButtonText(field, entity, out var hasValue);
            return GUILayout.Button(text, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, hasValue), fieldContext.Options);
        }

        private string GetButtonText(BGFieldEnumListA<T> field, BGEntity entity, out bool hasValue)
        {
            hasValue = false;
            var result = "None";
            var list = field[entity.Index];
            if (list == null || list.Count == 0) return result;

            hasValue = true;
            var found = false;
            foreach (var @enum in list)
            {
                if (!Enum.IsDefined(field.EnumType, @enum)) continue;

                var val = Enum.GetName(field.EnumType, @enum);
                if (found) result += ", ";
                else result = "";
                found = true;
                result += val;
            }

            return result;
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldEnumListA<T>)field;
                var enumTypeName = typed.EnumType.FullName;
                BGPopup.Popup("Edit settings", 500, 200, popup =>
                {
                    BGEditorUtility.TextField("Enum full type name", enumTypeName, s => enumTypeName = s);

                    if (!BGEditorUtility.Button("Change enum type", 120)) return;

                    BGEditorUtility.ExitIf(string.IsNullOrEmpty(enumTypeName), "Please, enter new enum type");
                    BGEditorUtility.ExitIf(string.Equals(enumTypeName, typed.EnumType.FullName), "Enum type already set to $", enumTypeName);
                    var newType = BGUtil.GetType(enumTypeName);
                    var error = BGFieldEnumA<T>.GetErrorForEnumType(newType, typed.UnderlyingType);
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(error), error);

                    try
                    {
                        typed.EnumType = newType;
                    }
                    catch (Exception e)
                    {
                        BGEditorUtility.Exit(e.Message);
                    }

                    popup.Close();
                });
            };
        }

        public override AddHandler GetAddHandler()
        {
            return new BGFieldManagerEnumAbstract<T>.AddHandlerEnum((meta, name, enumType) => new BGFieldEnumList(meta, name, enumType), typeof(T));
        }


    }
}