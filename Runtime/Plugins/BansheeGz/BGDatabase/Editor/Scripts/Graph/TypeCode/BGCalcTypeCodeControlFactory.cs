/*
<copyright file="BGCalcTypeCodeControlFactory.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using System.Reflection;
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
                    var bValue = value != null && (bool)value;
                    defaultValueControl = CreateButton<bool>(bValue.ToString(), new Toggle() { value = bValue },  i => setter(i));
                    break;
                }
                case BGCalcTypeCodeString stringType:
                {
                    var bValue = value == null ? "" : (string)value;
                    var button = CreateButton<string>(bValue.ToString(), new TextField() { value = bValue},  i => setter(i));
                    button.style.minWidth = 16;
                    button.style.minHeight = 18;
                    defaultValueControl = button;
                    break;
                }
                case BGCalcTypeCodeInt intType:
                {
                    var bValue = value == null ? 0 : (int)value;
                    defaultValueControl = CreateButton<int>(bValue.ToString(), new IntegerField() { value = bValue },  i => setter(i));
                    break;
                }
                case BGCalcTypeCodeFloat floatType:
                {
                    var bValue = value == null ? 0f : (float)value;
                    defaultValueControl = CreateButton<float>(bValue.ToString(CultureInfo.InvariantCulture), new FloatField() { value = bValue },  i => setter(i));
                    break;
                }
                case BGCalcTypeCodeBGId idType:
                {
                    var bValue = value == null ? "" : value.ToString();
                    var button = CreateButton<string>(bValue.ToString(), new TextField() { value = bValue },  i => setter(i), f => BGId.TryParse(f, out _));
                    button.style.minWidth = 16;
                    button.style.minHeight = 18;
                    defaultValueControl = button;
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
                    var bValue = value == null ? (byte) 0 : (byte)value;
                    defaultValueControl = CreateButton<int>(bValue.ToString(), new IntegerField() { value = bValue, isDelayed=delayed },  i => setter((byte)i));
                    break;
                }
                case BGCalcTypeCodeShort shortType:
                {
                    var bValue = value == null ? (short) 0 : (short)value;
                    defaultValueControl = CreateButton<int>(bValue.ToString(), new IntegerField() { value = bValue },  i => setter((short)i));
                    break;
                }
                case BGCalcTypeCodeSByte sbyteType:
                {
                    var bValue = value == null ? (sbyte) 0 : (sbyte)value;
                    defaultValueControl = CreateButton<int>(bValue.ToString(), new IntegerField() { value = bValue },  i => setter((sbyte)i));
                    break;
                }
                case BGCalcTypeCodeUShort ushortType:
                {
                    var bValue = value == null ? (ushort) 0 : (ushort)value;
                    defaultValueControl = CreateButton<int>(bValue.ToString(), new IntegerField() { value = bValue },  i => setter((ushort)i));
                    break;
                }
                case BGCalcTypeCodeVector2 vector2Type:
                {
                    var button = new Button() { text = value == null ? "[0,0]" : value.ToString()};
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
                    var button = new Button() { text = value == null ? "[0,0,0]" : value.ToString()};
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
                    var button = new Button() { text = value == null ? "[0,0,0,0]" : value.ToString()};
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
                case BGCalcTypeCodeColor colorType:
                {
                    var colorField = new ColorField
                    {
                        value = value == null ? Color.clear : (Color)value,
                        style =
                        {
                            width = 60
                        }
                    };
                    colorField.RegisterCallback<ChangeEvent<Color>>(evt => setter(evt.newValue));
                    defaultValueControl = colorField; 
                    break;
                }

                case BGCalcTypeCodeLong longType:
                {
                    var bValue = value == null ? 0L : (long)value;
                    defaultValueControl = CreateButton<long>(bValue.ToString(), new LongField{ value = bValue },  i => setter(i));
                    break;
                }

                default: throw new Exception("Unsupported type code " + typeCode.GetType().FullName);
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

        private static Button CreateButton<T>(string buttonText, CallbackEventHandler handler, Action<T> setter, Func<T, bool> canBeSet=null)
        {
            var button = new Button() { text = buttonText };
            handler.RegisterCallback<ChangeEvent<T>>(evt =>
            {
                if (canBeSet != null && !canBeSet(evt.newValue)) return; 
                button.text = "" + evt.newValue;
                setter(evt.newValue);
            });
            var rootProvider = (VisualElement)handler;
            button.clickable = new Clickable(() => PopupEditor.Show(rootProvider));
            return button;
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        internal class PopupEditor : EditorWindow
        {
            internal static void Show(VisualElement element)
            {
                var window = GetWindow<PopupEditor>(true, "", true);
                window.titleContent = GUIContent.none;
                window.rootVisualElement.Clear();
                window.rootVisualElement.Add(element);
                element.Focus();
                window.rootVisualElement.MarkDirtyRepaint();
                var pos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                window.ShowAsDropDown(new Rect(pos.x, pos.y, 2, 2), new Vector2(180, 26));
            }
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