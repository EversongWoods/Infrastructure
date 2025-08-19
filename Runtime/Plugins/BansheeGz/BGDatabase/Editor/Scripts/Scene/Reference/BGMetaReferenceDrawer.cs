/*
<copyright file="BGMetaReferenceDrawer.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGMetaReference))]
    public class BGMetaReferenceDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            ShowMeta(position, property, label, null);
        }

        protected BGMetaEntity ShowMeta(Rect metaRect, SerializedProperty property, GUIContent label, Action onChange)
        {
            BGMetaEntity meta = null;
            var metaProp = property.FindPropertyRelative("metaId");
            var metaId = GetId(metaProp.stringValue);
            if (!metaId.IsEmpty) meta = BGRepo.I.GetMeta(metaId);

            metaRect = EditorGUI.PrefixLabel(metaRect, label);
            if (GUI.Button(metaRect, meta == null ? "[None]" : meta.Name, meta == null ? BGStyle.ButtonError : BGStyle.Button))
            {
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent("[None]"), meta == null, () =>
                {
                    Undo.RecordObject(property.serializedObject.targetObject, "");
                    metaProp.stringValue = null;
                    onChange?.Invoke();
                    property.serializedObject.ApplyModifiedProperties();
                });
                BGRepo.I.ForEachMeta(m =>
                {
                    menu.AddItem(new GUIContent(m.Name), Equals(m, meta), () =>
                    {
                        Undo.RecordObject(property.serializedObject.targetObject, "");
                        metaProp.stringValue = m.Id.ToString();
                        onChange?.Invoke();
                        property.serializedObject.ApplyModifiedProperties();
                    });
                });
                menu.ShowAsContext();
            }

            return meta;
        }

        protected static BGId GetId(string idStr)
        {
            return BGId.Parse(idStr);
        }

        protected static bool ExtractMeta(Rect position, SerializedProperty property, ref BGMetaEntity meta)
        {
            MemberInfo field = null;
            var eRef = GetTargetObjectOfProperty(property, ref field) as BGMetaReference;
            var metaId = eRef.MetaIdConstraint;
            if (metaId.IsEmpty)
            {
                GUI.Label(position, "MetaIdConstraint is not provided", BGStyle.Attention);
                return false;
            }

            meta = BGRepo.I.GetMeta(metaId);
            if (meta == null)
            {
                GUI.Label(position, "Meta with id=" + metaId + " is not found", BGStyle.Attention);
                return false;
            }

            return true;
        }

        //============================================================
        // https://forum.unity.com/threads/get-a-general-object-value-from-serializedproperty.327098/
        // https://github.com/lordofduct/spacepuppy-unity-framework-3.0/blob/18ce7778875037ea72c1a5df1e5ee79f02688411/SpacepuppyUnityFrameworkEditor/EditorHelper.cs#L319
        //============================================================
        public static object GetTargetObjectOfProperty(SerializedProperty prop, ref MemberInfo field)
        {
            if (prop == null) return null;

            var path = prop.propertyPath.Replace(".Array.data[", "[");
            object obj = prop.serializedObject.targetObject;
            var elements = path.Split('.');
            foreach (var element in elements)
                if (element.Contains("["))
                {
                    var elementName = element.Substring(0, element.IndexOf("["));
                    var index = Convert.ToInt32(element.Substring(element.IndexOf("[")).Replace("[", "").Replace("]", ""));
                    obj = GetValue_Imp(obj, elementName, index, ref field);
                }
                else obj = GetValue_Imp(obj, element, ref field);

            return obj;
        }

        private static object GetValue_Imp(object source, string name, ref MemberInfo field)
        {
            field = null;
            if (source == null) return null;
            var type = source.GetType();

            while (type != null)
            {
                var f = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                if (f != null)
                {
                    field = f;
                    return f.GetValue(source);
                }

                var p = type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null)
                {
                    field = p;
                    return p.GetValue(source, null);
                }

                type = type.BaseType;
            }

            return null;
        }

        private static object GetValue_Imp(object source, string name, int index, ref MemberInfo field)
        {
            field = null;
            var enumerable = GetValue_Imp(source, name, ref field) as System.Collections.IEnumerable;
            if (enumerable == null) return null;
            var enm = enumerable.GetEnumerator();
            //while (index-- >= 0)
            //    enm.MoveNext();
            //return enm.Current;

            for (var i = 0; i <= index; i++)
                if (!enm.MoveNext())
                    return null;

            return enm.Current;
        }

        //============================================================
        // END
        //============================================================
    }
}