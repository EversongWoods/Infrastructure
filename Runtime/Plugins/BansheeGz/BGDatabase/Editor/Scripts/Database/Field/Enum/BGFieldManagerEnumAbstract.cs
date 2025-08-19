/*
<copyright file="BGFieldManagerEnumAbstract.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerEnumAbstract<T> : BGFieldManagerA where T : struct, IComparable, IConvertible, IFormattable
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var enumField = (BGFieldEnumA<T>)field;

            var flagged = BGUtil.HasAttribute<FlagsAttribute>(enumField.EnumType, true);
            if (flagged) ShowFlagged(enumField, entity, fieldContext);
            else
            {
                var val = enumField[entity.Index];
                var newValue = EditorGUILayout.EnumPopup(val, fieldContext.Last ? BGStyle.CellPopup : BGStyle.CellPopupLB, fieldContext.Options);
                if (!Equals(val, newValue))
                {
                    context.SetLastUpdatedFieldId(field.Id);
                    enumField[entity.Index] = newValue;
                }
            }
        }

        private void ShowFlagged(BGFieldEnumA<T> enumField, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var defaultEnum = (Enum)Enum.Parse(enumField.EnumType, "0");
            var array = Enum.GetValues(enumField.EnumType);
            var text = "";
            var val = enumField[entity.Index];
            foreach (var @enumObj in array)
            {
                var @enum = (Enum)@enumObj;
                if (Equals(@enum, defaultEnum)) continue;
                if (!val.HasFlag(@enum)) continue;
                if (text.Length != 0) text += " | ";
                text += Enum.GetName(enumField.EnumType, @enum);
            }

            var hasValue = true;
            if (text.Length == 0)
            {
                text = Enum.GetName(enumField.EnumType, @defaultEnum) ?? "[N/A]";
                hasValue = false;
            }

            if (!GUILayout.Button(text, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, hasValue), fieldContext.Options)) return;

            var table = new BGEnumTable(enumField.EnumType, () =>
            {
                var @enum = enumField[entity.Index];
                var result = new List<Enum>();
                foreach (var enumObj in array)
                {
                    var enumConstant = (Enum)enumObj;
                    if (@enum.HasFlag(enumConstant)) result.Add(enumConstant);
                }

                if (result.Count > 1) result.Remove(defaultEnum);

                return result;
            }, enums =>
            {
                var newValue = defaultEnum;
                if (enums != null)
                {
                    switch (enumField)
                    {
                        case BGFieldEnumA<int> enumInt:
                        {
                            foreach (var @enum in enums)
                            {
                                var myValue = Convert.ToInt32(newValue);
                                var intValue = Convert.ToInt32(@enum);
                                myValue |= intValue;
                                newValue = (Enum)Enum.Parse(enumField.EnumType, myValue.ToString());
                            }

                            break;
                        }
                        case BGFieldEnumA<short> enumShort:
                        {
                            foreach (var @enum in enums)
                            {
                                var myValue = Convert.ToInt16(newValue);
                                var intValue = Convert.ToInt16(@enum);
                                myValue |= intValue;
                                newValue = (Enum)Enum.Parse(enumField.EnumType, myValue.ToString());
                            }

                            break;
                        }
                        case BGFieldEnumA<byte> enumShort:
                        {
                            foreach (var @enum in enums)
                            {
                                var myValue = Convert.ToByte(newValue);
                                var intValue = Convert.ToByte(@enum);
                                myValue |= intValue;
                                newValue = (Enum)Enum.Parse(enumField.EnumType, myValue.ToString());
                            }

                            break;
                        }
                        default:
                            throw new ArgumentOutOfRangeException(nameof(enumField));
                    }
                }

                enumField[entity.Index] = newValue;
            }, @enumToCheck =>
            {
                var @equals = Equals(defaultEnum, @enumToCheck);
                return @equals;
            });
            BGPopup.Popup("Select enum values", 270, 400, popup =>
            {
                if (BGEditorUtility.Button("Clear value"))
                {
                    enumField[entity.Index] = defaultEnum;
                    BGEditorUtility.ExitGui();
                }

                table.Gui(popup);
            });
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldEnumA<T>)field;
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

        protected abstract void NewField(BGMetaEntity meta, string name, Type enumType);

        public override AddHandler GetAddHandler()
        {
            return new AddHandlerEnum(NewField, typeof(T));
        }

        internal class AddHandlerEnum : AddHandler
        {
            private readonly Action<BGMetaEntity, string, Type> newField;
            private readonly Type underlyingType;

            private string enumTypeName;

            public AddHandlerEnum(Action<BGMetaEntity, string, Type> newField, Type underlyingType)
            {
                this.newField = newField;
                this.underlyingType = underlyingType;
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                using (BGUsingEditor.LabelWidth(130))
                {
                    BGEditorUtility.TextField(new GUIContent("Full Enum type name", "Full enum type name (including namespace)"), enumTypeName, s => enumTypeName = s);
                }
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                if (string.IsNullOrEmpty(enumTypeName)) throw new BGException("Enum type name is empty!");

                var enumType = BGUtil.GetType(enumTypeName.Trim());
                if (enumType == null) throw new BGException("Can not find/load type $", enumTypeName);
                var error = BGFieldEnum.GetErrorForEnumType(enumType, underlyingType);
                if (!string.IsNullOrEmpty(error)) throw new BGException(error);
                newField(meta, name, enumType);
            }
        }
    }
}