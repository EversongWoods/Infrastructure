/*
<copyright file="BGFilterOperatorNumericA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFilterOperatorNumericA : BGFilterOperatorWithSingleValueA
    {
        private static readonly Dictionary<Type, Func<string, object>> Type2Provider = new Dictionary<Type, Func<string, object>>()
        {
            { typeof(int), value => int.Parse(value) },
            { typeof(double), value => double.Parse(value) },
            { typeof(short), value => short.Parse(value) },
            { typeof(decimal), value => decimal.Parse(value) },
            { typeof(sbyte), value => sbyte.Parse(value) },
            { typeof(long), value => long.Parse(value) },
            { typeof(byte), value => byte.Parse(value) },
            { typeof(ulong), value => ulong.Parse(value) },
            { typeof(ushort), value => ushort.Parse(value) },
            { typeof(uint), value => uint.Parse(value) },
            { typeof(float), value => float.Parse(value) }
        };

        public override bool Support(BGField field)
        {
            var fieldValueType = GetFieldType(field);

            if (!Type2Provider.ContainsKey(fieldValueType)) return false;
            return true;
        }

        public override string GetError(BGFilterFunction function)
        {
            var fieldValueType = GetFieldType(function.Field);
            if (!Type2Provider.ContainsKey(fieldValueType)) return "Field type " + fieldValueType.FullName + " is not supported";
            try
            {
                Type2Provider[fieldValueType].Invoke(value);
                return null;
            }
            catch
            {
                return "Not valid value " + value;
            }
        }


        private static Type GetFieldType(BGField field)
        {
            var fieldValueType = field.ValueType;
            if (fieldValueType.IsGenericType && fieldValueType.GetGenericTypeDefinition() == typeof(Nullable<>)) fieldValueType = fieldValueType.GetGenericArguments()[0];

            return fieldValueType;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            var field = function.Field;
            var fieldValueType = field.ValueType;
            var nullable = false;
            var typeConst = -1;
            if (fieldValueType.IsGenericType && fieldValueType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                fieldValueType = fieldValueType.GetGenericArguments()[0];
                nullable = true;
                if (typeof(int) == fieldValueType) typeConst = 0;
                else if (typeof(float) == fieldValueType) typeConst = 1;
                else if (typeof(long) == fieldValueType) typeConst = 2;
                else if (typeof(double) == fieldValueType) typeConst = 3;
            }

            if (nullable && typeConst == -1) return entities; //this should never happen 

            var parsedValue = Type2Provider[fieldValueType].Invoke(value);
            if (nullable)
                return entities.FindAll(entity =>
                {
                    var o = field.GetValue(entity.Id);
                    if (o == null) return false;
                    var result = -1;
                    switch (typeConst)
                    {
                        case 0:
                        {
                            result = Comparer<int>.Default.Compare(((int?)o).Value, (int)parsedValue);
                            break;
                        }
                        case 1:
                        {
                            result = Comparer<float>.Default.Compare(((float?)o).Value, (float)parsedValue);
                            break;
                        }
                        case 2:
                        {
                            result = Comparer<long>.Default.Compare(((long?)o).Value, (long)parsedValue);
                            break;
                        }
                        case 3:
                        {
                            result = Comparer<double>.Default.Compare(((double?)o).Value, (double)parsedValue);
                            break;
                        }
                    }

                    return Compare(result);
                });

            return entities.FindAll(entity => Compare(((IComparable)field.GetValue(entity.Id)).CompareTo(parsedValue)));
        }

        protected abstract bool Compare(int compareResult);
    }
}