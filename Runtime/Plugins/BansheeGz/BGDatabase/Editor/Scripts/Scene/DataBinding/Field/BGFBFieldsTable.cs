/*
<copyright file="BGFBFieldsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBFieldsTable : BGTableView<BGFBFieldsTable.FieldWithFunction>
    {
        private readonly Action additionalGui;
        private readonly BGFBFilter<FieldWithFunction> filter = new BGFBFilter<FieldWithFunction>((type, s) => type.field.PathAsNames.IndexOf(s, StringComparison.OrdinalIgnoreCase) != -1);
        private bool closeRequested;
        public Action<BGFBFieldsTable.FieldWithFunction> OnSelect;

        public BGFBFieldsTable(BGMetaEntity meta, Type targetType, BGDBField.FieldPath fieldPath, Action additionalGui) : base(null, null)
        {
            this.additionalGui = additionalGui;
            var fieldsList = new List<BGDBField.FieldPath>();
            BGEditorDataBinderFieldGo.FillFields(meta, targetType, fieldsList);
            var list = new List<FieldWithFunction>();
            foreach (var path in fieldsList) list.Add(new FieldWithFunction(path));
            //convertible
            var functionTypes = BGUtil.GetAllSubTypes(typeof(BGFBFuntion));
            var functions = new List<BGFBFuntion>();
            foreach (var functionType in functionTypes)
            {
                try
                {
                    var function = (BGFBFuntion)Activator.CreateInstance(functionType);
                    functions.Add(function);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            FillFields(meta, targetType, list, functions);

            Provider = () => filter.DoFilter(list);

            Add(new ColumnWithButton(
                "Field",
                () => BGStyle.CellButtonLB,
                f => f == null || f.field == null ? "None" : f.field.PathAsNames,
                f => OnSelect?.Invoke(f)
            )
            {
                GetWidth = () => 400
            });
            Add(new ColumnString("Type", f=>f==null?"":f.type)
            {
                GetWidth = () => 100
            });
            Add(new ColumnString("Function", f=>f==null || f.function==null?"":f.function.Name)
            {
                GetWidth = () => 100
            });
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        protected override void AdditionalHeader()
        {
            BGEditorUtility.Horizontal(() =>
            {
                filter.Gui();
                additionalGui?.Invoke();
                if (BGEditorUtility.Button("Clear value")) OnSelect?.Invoke(null);
            });
        }

        public void Close() => closeRequested = true;

        public void Gui(BGPopup window)
        {
            if (closeRequested)
            {
                window.Close();
                return;
            }

            Gui();
        }


        public static void FillFields(BGMetaEntity meta, Type targetType, List<FieldWithFunction> fieldList, List<BGFBFuntion> functions) =>
            GatherFields(meta, targetType, fieldList, 0, new List<BGFieldRelationSingleContract>(), functions);

        private static void GatherFields(BGMetaEntity meta, Type targetType, List<FieldWithFunction> fieldList, int level, List<BGFieldRelationSingleContract> basePath, List<BGFBFuntion> functions)
        {
            if (targetType == null) return;
            if (level >= 3) return;
            meta.ForEachField(field =>
            {
                foreach (var function in functions)
                {
                    if (function.Supports(field))
                    {
                        var type = BGAttribute.GetName(field.GetType()) ?? field.GetType().Name;
                        fieldList.Add(new FieldWithFunction(new BGDBField.FieldPath(field, basePath), type, function));
                    }
                }

                if (field is BGFieldRelationSingleContract relationSingle
                )
                {
                    GatherFields(relationSingle.To, targetType, fieldList, level + 1, new List<BGFieldRelationSingleContract>(basePath) { relationSingle }, functions);
                }
            }, field => !IsAssignableFrom(targetType, field) || field is BGFieldRelationSingleContract);

            // BGLocalizationEditorUglyHacks.DataBinderFillSpecialFields(meta, basePath, fieldList);
        }

        private static bool IsAssignableFrom(Type targetType, BGField field) => field.ValueType.IsAssignableFrom(targetType);


        internal class FieldWithFunction
        {
            public readonly BGDBField.FieldPath field;
            public readonly BGFBFuntion function;
            public readonly string type;

            public FieldWithFunction(BGDBField.FieldPath field)
            {
                this.field = field;
                this.type = "";
            }

            public FieldWithFunction(BGDBField.FieldPath field, string type, BGFBFuntion function)
            {
                this.field = field;
                this.type = type;
                this.function = function;
            }

            protected bool Equals(FieldWithFunction other)
            {
                return Equals(field, other.field) && Equals(function, other.function);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != this.GetType()) return false;
                return Equals((FieldWithFunction)obj);
            }

            public override int GetHashCode()
            {
                unchecked { return ((field != null ? field.GetHashCode() : 0) * 397) ^ (function != null ? function.GetHashCode() : 0); }
            }

            public static bool operator ==(FieldWithFunction left, FieldWithFunction right)
            {
                return Equals(left, right);
            }

            public static bool operator !=(FieldWithFunction left, FieldWithFunction right)
            {
                return !Equals(left, right);
            }
        }
    }
}