/*
<copyright file="BGFieldManagerEnumListA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerEnumListA<T> : BGFieldManagerA where T : struct, IComparable, IConvertible, IFormattable
    {
        private const int Spacer = 18;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var enumField = (BGFieldEnumListA<T>)field;
            if (!Button(enumField, entity, fieldContext)) return;

            context.SetLastUpdatedFieldId(field.Id);

            if (enumField.Mode == BGFieldEnumListModeEnum.Flags)
            {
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
            else
            {
                //included
                const int height = 300;
                var table = new BGEnumTableIncluded<T>(enumField, entity) { HeightProvider = () => height };

                //not included
                var notIncludedTable = new BGEnumTableNotIncluded<T>(enumField, entity) { HeightProvider = () => height };

                BGSplitPane<BGEnumTableIncluded<T>, BGEnumTableNotIncluded<T>> splitPane = null;

                BGPopup.Popup("Select values for [" + entity.Name + "." + enumField.Name + "]", 540, height, popup =>
                {
                    //init
                    if (splitPane == null)
                    {
                        table.OnClear = () =>
                        {
                            field.ClearValue(entity.Index);
                            context.SetLastUpdatedFieldId(field.Id);
                            popup.Close();
                        };
                        splitPane = new BGSplitPane<BGEnumTableIncluded<T>, BGEnumTableNotIncluded<T>>(table, notIncludedTable)
                        {
                            HeightGetter = () => height
                        };
                        splitPane.SetLeftWidth(280);
                        table.getWidth = () => (int)splitPane.GetLeftWidth() - Spacer;
                    }

                    splitPane.Gui();
                });
            }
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

            result = "";
            hasValue = true;
            var count = 0;
            foreach (var @enum in list)
            {
                if (!Enum.IsDefined(field.EnumType, @enum)) continue;

                if (count > 0) result += " | ";

                count++;
                result += Enum.GetName(field.EnumType, @enum);
            }

            if (count > 0) result = $"[{count}] " + result;
            else
            {
                hasValue = false;
                result = "None";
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
                    BGEditorUtility.Horizontal(() =>
                    {
                        typed.Mode = ShowEditMode(typed.Mode);
                        if (BGEditorUtility.Button("Tools >", 100)) ShowTools(typed);
                    });
                    if (!BGEditorUtility.Button("Change enum type", 120)) return;

                    popup.CloseIf(string.IsNullOrEmpty(enumTypeName), "Please enter new enum type");
                    popup.CloseIf(string.Equals(enumTypeName, typed.EnumType.FullName), "Enum type already set to $", enumTypeName);
                    var newType = BGUtil.GetType(enumTypeName);
                    var error = BGFieldEnumA<T>.GetErrorForEnumType(newType, typed.UnderlyingType);
                    popup.CloseIf(!string.IsNullOrEmpty(error), error);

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

        private static BGFieldEnumListModeEnum ShowEditMode(BGFieldEnumListModeEnum mode)
        {
            return (BGFieldEnumListModeEnum)EditorGUILayout.EnumPopup(
                new GUIContent("Edit mode", "Edit mode affects how field editor looks like" + Environment.NewLine +
                                            "1) Flags - editor only allow you to turn constants on and off without reordering" + Environment.NewLine +
                                            "2) List - editor allow you to reorder constants, no duplicates allowed" + Environment.NewLine +
                                            "3) ListWithDuplicates - editor allow you to reorder and add duplicate constants"),
                mode, BGStyle.Editor_MiniPopup);
        }

        private void ShowTools(BGFieldEnumListA<T> field)
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Delete all duplicate values"), false, () =>
            {
                if (!BGEditorUtility.Confirm($"This tool will iterate all table rows, read field [{field.Name}] value and remove all duplicate constants if any. Are you sure?"))
                    return;
                var rowsCount = 0;
                var removedDuplicates = 0;
                for (var i = 0; i < field.Meta.CountEntities; i++)
                {
                    var value = field[i];
                    if (value == null || value.Count < 2) continue;
                    var distinctList = value.Distinct().ToList();
                    if (value.Count == distinctList.Count) continue;
                    field[i] = distinctList;
                    rowsCount++;
                    removedDuplicates += value.Count - distinctList.Count;
                }

                if (rowsCount == 0) BGEditorUtility.ShowInfo("Finished ok! No duplicates found");
                else BGEditorUtility.ShowInfo($"Finished ok! {removedDuplicates} duplicates removed, {rowsCount} rows affected.");
            });
            menu.ShowAsContext();
        }

        public override AddHandler GetAddHandler() => new AddHandlerEnum(typeof(T));

        internal class AddHandlerEnum : BGFieldManagerEnumAbstract<T>.AddHandlerEnum
        {
            private bool allowReordering;
            private bool allowDuplicates;
            private BGFieldEnumListModeEnum mode;

            public AddHandlerEnum(Type underlyingType) : base(null, underlyingType)
            {
                newField = (meta, name, enumType) => new BGFieldEnumList(meta, name, enumType)
                {
                    Mode = mode,
                };
            }

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                base.OnGui(meta, fieldType);
                mode = ShowEditMode(mode);
            }
        }
    }
}