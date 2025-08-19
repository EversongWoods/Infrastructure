/*
<copyright file="BGCalcTypeCodeControlFactory.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

using UnityEditor;
using UnityEditor.UIElements;

using UnityEngine;
using UnityEngine.UIElements;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcTypeCodeControlFactory
    {
        public static VisualElement Create(BGCalcTypeCode typeCode, object value, Action<object> setter, bool delayed = false)
        {
            VisualElement defaultValueControl;
            switch (typeCode)
            {
                case BGCalcTypeCodeBool boolType:
                    {
                        defaultValueControl = new Toggle() { value = value != null && (bool)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<bool>>(evt => setter(evt.newValue));
                        break;
                    }
                case BGCalcTypeCodeString stringType:
                    {
                        defaultValueControl = new TextField(64, true, false, '*') { value = value == null ? "" : (string)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<string>>(evt => setter(evt.newValue));
                        break;
                    }
                case BGCalcTypeCodeInt intType:
                    {
                        defaultValueControl = new IntegerField() { value = value == null ? 0 : (int)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<int>>(evt => setter(evt.newValue));
                        break;
                    }
                case BGCalcTypeCodeFloat floatType:
                    {
                        defaultValueControl = new FloatField() { value = value == null ? 0f : (float)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<float>>(evt => setter(evt.newValue));
                        break;
                    }
                case BGCalcTypeCodeBGId idType:
                    {
                        defaultValueControl = new TextField() { value = value == null ? "" : value.ToString() };
                        defaultValueControl.RegisterCallback<ChangeEvent<string>>(evt =>
                        {
                            if (BGId.TryParse(evt.newValue, out var newId)) setter(newId);
                        });
                        break;
                    }
                case BGCalcTypeCodeEnum enumType:
                    {
                        var enumerationType = enumType.EnumType;
                        if (enumerationType == null) defaultValueControl = new Label("ERROR: Can not find enum type!");
                        else
                        {
                            var values = Enum.GetValues(enumerationType);
                            if (values.Length == 0) defaultValueControl = new Label("ERROR: enum does not have any values!");
                            else
                            {
                                var button = GetEnumControl(value, setter, values);
                                defaultValueControl = button;
                            }
                        }

                        break;
                    }
                case BGCalcTypeCodeEntityRuntime entityType:
                    {
                        var meta = entityType.Meta;
                        if (meta == null) defaultValueControl = new Label("ERROR! no meta");
                        else
                        {
                            var button = new Button() { text = value == null ? "[select]" : BGEditorUtility.GetEntityName((BGEntity)value) };
                            button.clickable = new Clickable(() =>
                            {
                                BGMetaManagerA.GetManager(meta.GetType()).ChoseObject(meta, entity =>
                                {
                                    setter(entity);
                                    button.text = entity == null ? "[select]" : BGEditorUtility.GetEntityName(entity);
                                });
                            });
                            defaultValueControl = button;
                        }

                        break;
                    }
                case BGCalcTypeCodeSource entitySource:
                    {
                        var button = GetEnumControl(value, setter, Enum.GetValues(typeof(BGCalcUnitSourceEnum)));
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeMeta metaType:
                    {
                        var button = new Button() { text = value == null ? "[select]" : ((BGMetaEntity)value).Name };
                        button.clickable = new Clickable(() =>
                        {
                            BGCalcVarEditorMeta.SelectMeta(m =>
                            {
                                setter(m);
                                button.text = m == null ? "[select]" : m.Name;
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeField fieldType:
                    {
                        var button = new Button() { text = value == null ? "[select]" : ((BGField)value).FullName };
                        button.clickable = new Clickable(() =>
                        {
                            BGCalcVarEditorField.SelectField(field =>
                            {
                                setter(field);
                                button.text = field == null ? "[select]" : field.FullName;
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeEntity entityType:
                    {
                        var button = new Button() { text = value == null ? "[select]" : ((BGEntity)value).FullName };
                        button.clickable = new Clickable(() =>
                        {
                            BGMetaManagerA.SelectEntity(e =>
                            {
                                setter(e);
                                button.text = e == null ? "[select]" : BGEditorUtility.GetEntityName(e);
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeCell cellType:
                    {
                        var button = new Button() { text = value == null ? "[select]" : ((BGCalcCell)value).ToString() };
                        button.clickable = new Clickable(() =>
                        {
                            BGCalcVarEditorCell.SelectCell(e =>
                            {
                                setter(e);
                                button.text = e == null ? "[select]" : e.ToString();
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeByte byteType:
                    {
                        var intField = new IntegerField() { value = value == null ? 0 : (byte)value };
                        if (delayed) intField.isDelayed = true;
                        defaultValueControl = intField;
                        defaultValueControl.RegisterCallback<ChangeEvent<int>>(evt =>
                        {
                            setter((byte)evt.newValue);
                        });
                        break;
                    }
                case BGCalcTypeCodeShort shortType:
                    {
                        defaultValueControl = new IntegerField() { value = value == null ? 0 : (short)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<int>>(evt =>
                        {
                            setter((short)evt.newValue);
                        });
                        break;
                    }
                case BGCalcTypeCodeSByte sbyteType:
                    {
                        defaultValueControl = new IntegerField() { value = value == null ? 0 : (sbyte)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<int>>(evt =>
                        {
                            setter((sbyte)evt.newValue);
                        });
                        break;
                    }
                case BGCalcTypeCodeUShort ushortType:
                    {
                        defaultValueControl = new IntegerField() { value = value == null ? 0 : (ushort)value };
                        defaultValueControl.RegisterCallback<ChangeEvent<int>>(evt =>
                        {
                            setter((ushort)evt.newValue);
                        });
                        break;
                    }
                case BGCalcTypeCodeVector2 vector2Type:
                    {
                        var button = new Button() { text = value == null ? "[0,0]" : value.ToString() };
                        button.clickable = new Clickable(() =>
                        {
                            BGPopup.Popup("Set value", 250, 100, popup =>
                            {
                                var newValue = EditorGUILayout.Vector2Field("Value", (Vector2)value);
                                if (!newValue.Equals((Vector2)value))
                                {
                                    setter(newValue);
                                    button.text = newValue.ToString();
                                }
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeVector3 vector3Type:
                    {
                        var button = new Button() { text = value == null ? "[0,0,0]" : value.ToString() };
                        button.clickable = new Clickable(() =>
                        {
                            BGPopup.Popup("Set value", 250, 100, popup =>
                            {
                                var newValue = EditorGUILayout.Vector3Field("Value", (Vector3)value);
                                if (!newValue.Equals((Vector3)value))
                                {
                                    setter(newValue);
                                    button.text = newValue.ToString();
                                }
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }
                case BGCalcTypeCodeVector4 vector4Type:
                    {
                        var button = new Button() { text = value == null ? "[0,0,0,0]" : value.ToString() };
                        button.clickable = new Clickable(() =>
                        {
                            BGPopup.Popup("Set value", 250, 100, popup =>
                            {
                                var newValue = EditorGUILayout.Vector4Field("Value", (Vector4)value);
                                if (!newValue.Equals((Vector4)value))
                                {
                                    setter(newValue);
                                    button.text = newValue.ToString();
                                }
                            });
                        });
                        defaultValueControl = button;
                        break;
                    }


                default:
                    {
                        throw new Exception("Unsupported type code " + typeCode.GetType().FullName);
                    }
            }

            return defaultValueControl;
        }

        private static Button GetEnumControl(object defaultValue, Action<object> setter, Array values)
        {
            var button = new Button() { text = ((Enum)defaultValue).ToString() };
            button.clickable = new Clickable(() =>
            {
                var menu = new GenericMenu();
                foreach (var value in values)
                    menu.AddItem(new GUIContent(value.ToString()), button.text == value.ToString(), data =>
                    {
                        setter((Enum)data);
                        button.text = data.ToString();
                        // button.MarkDirtyRepaint();
                    }, value);

                menu.ShowAsContext();
            });
            return button;
        }
    }
}

/*
//enumfield breaks node view
var enumField = new EnumField();
if (defaultValue is int intDefault)
{
if (Enum.IsDefined(enumerationType, intDefault)) enumField.value = (Enum)Enum.ToObject(enumerationType, intDefault);
else enumField.value = (Enum)values.GetValue(0);
}
else enumField.value = (Enum)defaultValue;

enumField.Init((Enum)values.GetValue(0));
enumField.RegisterCallback<ChangeEvent<Enum>>(evt => setter(evt.newValue));

defaultValueControl = enumField;
*/