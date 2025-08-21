/*
<copyright file="BGFieldManagerDateTime.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerDateTime : BGFieldManagerWithButtonA
    {
        protected override Vector2 PopupSize => new Vector2(550, 110);

        protected override string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (field.CustomStringFormatSupported) return BGUtil.ToString(field, entity.Index);

            var fieldTyped = (BGFieldDateTimeContract)field;
            if (!string.IsNullOrEmpty(fieldTyped.CustomFormat))
            {
                try
                {
                    return fieldTyped[entity.Index].ToString(fieldTyped.CustomFormat, CultureInfo.InvariantCulture);
                }
                catch
                { 
                    //ignore                    
                }
            }

            return fieldTyped.ToString(entity.Index);
        }

        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldDateTimeContract)field;
            var value = fieldTyped[entity.Index];
            try
            {
                BGEditorUtility.TabPanel($"Date [{value.ToString("MM/dd/yyyy")}]", () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        IntField(field, "Year (1-9999)", value.Year, 50, newValue => fieldTyped[entity.Index] =
                            new DateTime(newValue, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Millisecond));
                        IntField(field, "Month (1-12)", value.Month, 30, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, newValue, value.Day, value.Hour, value.Minute, value.Second, value.Millisecond));
                        IntField(field, $"Day (1-{DateTime.DaysInMonth(value.Year, value.Month)})", value.Day, 30, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, value.Month, newValue, value.Hour, value.Minute, value.Second, value.Millisecond));
                        GUILayout.FlexibleSpace();

                        if (BGEditorUtility.Button(new GUIContent("Current", "Set date value to the current date"), 60))
                        {
                            var now = DateTime.Now;
                            fieldTyped[entity.Index] = new DateTime(now.Year, now.Month, now.Day, value.Hour, value.Minute, value.Second, value.Millisecond);
                            entityContext.SetLastUpdatedFieldId(field.Id);
                        }
                    });
                });
                GUILayout.Space(4);
                BGEditorUtility.TabPanel($"Time [{value.ToString("HH:mm:ss.fff")}]", () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        IntField(field, "Hour (0-23)", value.Hour, 30, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, value.Month, value.Day, newValue, value.Minute, value.Second, value.Millisecond));
                        IntField(field, "Minute (0-59)", value.Minute, 30, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, value.Month, value.Day, value.Hour, newValue, value.Second, value.Millisecond));
                        IntField(field, "Second (0-59)", value.Second, 30, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, newValue, value.Millisecond));
                        IntField(field, "Millis (0-999)", value.Millisecond, 40, newValue => fieldTyped[entity.Index] =
                            new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, newValue));
                        GUILayout.FlexibleSpace();
                        
                        if (BGEditorUtility.Button(new GUIContent("Current", "Set time value to the current time"), 60))
                        {
                            var now = DateTime.Now;
                            fieldTyped[entity.Index] = new DateTime(value.Year, value.Month, value.Day, now.Hour, now.Minute, now.Second, now.Millisecond);
                            entityContext.SetLastUpdatedFieldId(field.Id);
                        }

                    });
                });
            }
            catch (Exception e)
            {
                BGEditorUtility.ShowInfo(e.Message ?? "unknown error");
            }
        }

        private void IntField(BGField field, string message, int value, int width, Action<int> setter)
        {
            BGEditorUtility.Label(message);
            var newValue = EditorGUILayout.DelayedIntField(value, BGStyle.Editor_textField, new GUILayoutOption[] { GUILayout.Width(width) });
            if (newValue == value) return;
            setter(newValue);
            entityContext.SetLastUpdatedFieldId(field.Id);
        }
        
        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldDateTimeContract)field;
                BGPopup.Popup("Edit settings", 400, 80, popup =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.TextField(new GUIContent("Custom format", "Custom format for datetime value (for example yyyy/MM/dd HH:mm:ss fff). " +
                                                                                  "Custom format MAY affect which data is saved, so use it carefully." +
                                                                                  "Search for 'C# Custom date and time format strings' for more information"), 
                            typed.CustomFormat, s => typed.CustomFormat = s);
                        if (BGEditorUtility.Button("Select", 80))
                        {
                            var menu = new GenericMenu();
                            menu.AddItem(new GUIContent("Date & time (no millis)"), false, () => typed.CustomFormat = "dd/MM/yyyy HH:mm:ss");
                            menu.AddItem(new GUIContent("Date only"), false, () => typed.CustomFormat = "dd/MM/yyyy");
                            menu.ShowAsContext();
                        }
                    });
                });
            };
        }
    }
}