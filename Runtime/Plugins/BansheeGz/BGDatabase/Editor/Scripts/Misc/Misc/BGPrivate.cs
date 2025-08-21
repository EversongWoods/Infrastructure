/*
<copyright file="BGPrivate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    // access private members
    public static partial class BGPrivateField
    {
        public static T Get<T>(object obj, string name)
        {
            return (T)GetField(obj, name).GetValue(obj);
        }

        public static void Set<T>(object obj, string name, T value)
        {
            GetField(obj, name).SetValue(obj, value);
        }

        private static FieldInfo GetField(object obj, string name)
        {
            var isStatic = obj is Type;
            var type = isStatic ? (Type)obj : obj.GetType();

            var bindingFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            if (isStatic) bindingFlags |= BindingFlags.Static;

            var targetField = type.GetField(name, bindingFlags);

            if (targetField != null) return targetField;


            var basetype = type.BaseType;
            while (targetField == null && basetype != null && basetype != typeof(object))
            {
                targetField = basetype.GetField(name, bindingFlags);
                basetype = basetype.BaseType;
            }

            return targetField;
        }

        public static object Invoke(object obj, string methodName, params object[] parameters)
        {
            return obj.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(obj, parameters);
        }

        public static object Invoke(object obj, string methodName, Type[] types, params object[] parameters)
        {
            return obj.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance, null, types, null).Invoke(obj, parameters);
        }
    }
}