/*
<copyright file="BGEditorDataBinderTargets.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorDataBinderTargets
    {
        protected const int MaxRecursion = 1;

        private static readonly List<Exclusion> Exclusions = new List<Exclusion>
        {
            new Exclusion(typeof(Transform), "transform"),
            new Exclusion(typeof(Component), "rigidbody2D"),
            new Exclusion(typeof(Component), "rigidbody"),
            new Exclusion(typeof(Component), "camera"),
            new Exclusion(typeof(Component), "light"),
            new Exclusion(typeof(Component), "renderer"),
            new Exclusion(typeof(Component), "guiText"),
            new Exclusion(typeof(Component), "networkView"),
            new Exclusion(typeof(Component), "guiElement"),
            new Exclusion(typeof(Component), "constantForce"),
            new Exclusion(typeof(Component), "particleEmitter"),
            new Exclusion(typeof(Component), "particleSystem"),
            new Exclusion(typeof(Component), "collider"),
            new Exclusion(typeof(Component), "collider2D"),
            new Exclusion(typeof(Component), "animation"),
            new Exclusion(typeof(Component), "audio"),
            new Exclusion(typeof(Component), "guiTexture"),
            new Exclusion(typeof(Component), "hingeJoint"),
            new Exclusion(typeof(GameObject), "gameObject"),
            new Exclusion(typeof(string), "tag"),
            new Exclusion(typeof(string), "name")
            //            new Exclusion(typeof(int), "m_value"),
        };

        private static readonly HashSet<string> TransformIncluded = new HashSet<string>
        {
            "tag",
            "position", "localPosition",
            "rotation", "eulerAngles", "localEulerAngles", "right", "up", "forward", "localRotation",
            "localScale", "lossyScale",
            "parent", "root",
            "worldToLocalMatrix", "localToWorldMatrix"
        };

        private static readonly List<string> WellKnownTargetList = new List<string>
        {
            "UnityEngine.SpriteRenderer.sprite",
            "UnityEngine.Material.mainTexture",
            "UnityEngine.MeshRenderer.sharedMaterial",
            "UnityEngine.MeshRenderer.sharedMaterial.mainTexture",
            "UnityEngine.UI.Text.text",
            "UnityEngine.TextMesh.text",
            "UnityEngine.UI.Image.sprite",
            "UnityEngine.AudioSource.clip"
        };

        private readonly List<TargetOption> targetOptions = new List<TargetOption>();
        private Type targetType;
        private int targetIndex;
        private bool includePrivate = true;
        private GameObject go;

        public int TargetIndex
        {
            get => targetIndex;
            set => targetIndex = value;
        }

        public List<TargetOption> TargetOptions => targetOptions;

        public TargetOption CurrentOption => targetIndex >= 0 && targetIndex < targetOptions.Count ? targetOptions[targetIndex] : null;

        public int Count => targetOptions.Count;

        public TargetOption this[int index] => targetOptions[index];

        private Component currentComponent;
        private string currentField;
        private List<BGDataBinderGoA.PathItem> currentPath;

        public void Update(GameObject go, Type targetType, bool includePrivate, Component currentComponent, string currentField, List<BGDataBinderGoA.PathItem> currentPath)
        {
            this.go = go;
            this.targetType = targetType;
            this.includePrivate = includePrivate;

            this.currentComponent = currentComponent;
            this.currentField = currentField;
            this.currentPath = currentPath;

            targetOptions.Clear();
            targetIndex = 0;
            targetOptions.Add(null);

            if (this.targetType == null || this.go == null) return;

            var count = 0;
            var components = this.go.GetComponents<Component>();
            foreach (var c in components)
            {
                if (c == null || c is BGDataBinderGoA) continue;
                InitTarget(ref count, 0, c, c.GetType(), null);
            }
        }

        private void InitTarget(ref int count, int level, Component component, Type objType, List<BGDataBinderGoA.PathItem> path)
        {
            count++;
            level++;

            var bindingFlags = includePrivate ? BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance : BindingFlags.Public | BindingFlags.Instance;
            var typeFields = objType.GetFields(bindingFlags);
            foreach (var typeField in typeFields)
            {
                var fieldType = typeField.FieldType;
                if (IsException(component, objType, typeField.Name, fieldType)) continue;
                if (IsAssignable(fieldType)) AddTargetOption(component, typeField.Name, path, typeField.IsPublic, false);
                else /*if (!IsBasic(fieldType))*/
                {
                    if (level > MaxRecursion) continue;

                    var newPath = path == null ? new List<BGDataBinderGoA.PathItem>() : new List<BGDataBinderGoA.PathItem>(path);
                    newPath.Add(new BGDataBinderGoA.PathItem { Field = typeField.Name });
                    InitTarget(ref count, level, component, fieldType, newPath);
                }
            }

            var typeProperties = objType.GetProperties(bindingFlags);
            foreach (var typeProperty in typeProperties)
            {
                var propertyType = typeProperty.PropertyType;
                if (IsException(component, objType, typeProperty.Name, propertyType)) continue;
                var isAssignable = IsAssignable(propertyType);
                var setter = typeProperty.GetSetMethod(includePrivate);
                if (isAssignable && setter != null) AddTargetOption(component, typeProperty.Name, path, setter.IsPublic, true);
                else
                {
//                    if (IsBasic(propertyType)) continue;
                    if (typeProperty.GetGetMethod() == null) continue;
                    if (level > MaxRecursion) continue;

                    var newPath = path == null ? new List<BGDataBinderGoA.PathItem>() : new List<BGDataBinderGoA.PathItem>(path);
                    newPath.Add(new BGDataBinderGoA.PathItem { Field = typeProperty.Name, IsProperty = true });
                    InitTarget(ref count, level, component, propertyType, newPath);
                }
            }
        }

        private void AddTargetOption(Component component, string targetField, List<BGDataBinderGoA.PathItem> path, bool isPublic, bool isProperty)
        {
            var newTarget = new TargetOption
            {
                Component = component,
                Field = targetField,
                Path = path,
                IsPublic = isPublic,
                IsProperty = isProperty
            };
            targetOptions.Add(newTarget);
            if (IsTarget(newTarget.Component, newTarget.Field, newTarget.Path)) targetIndex = targetOptions.Count - 1;
        }


        private bool IsTarget(Component componentToCompare, string fieldToCompare, List<BGDataBinderGoA.PathItem> pathToCompare)
        {
            if (!Equals(currentComponent, componentToCompare) || !string.Equals(currentField, fieldToCompare)) return false;

            var myPathEmpty = currentPath == null || currentPath.Count == 0;
            var otherPathEmpty = pathToCompare == null || pathToCompare.Count == 0;

            if (myPathEmpty && otherPathEmpty) return true;
            if (myPathEmpty || otherPathEmpty) return false;
            if (currentPath.Count != pathToCompare.Count) return false;

            for (var i = 0; i < currentPath.Count; i++)
            {
                var myPath = currentPath[i];
                var otherPath = pathToCompare[i];
                if (!Equals(myPath, otherPath)) return true;
            }

            return true;
        }

        protected static bool IsException(Component component, Type type, string name, Type propertyType)
        {
            if (component is Transform) return !TransformIncluded.Contains(name);

            if (type == typeof(GameObject)) return !"name".Equals(name);

            if ("name".Equals(name) && typeof(UnityEngine.Object).IsAssignableFrom(type)) return true;


            return typeof(Component).IsAssignableFrom(type) && Exclusions.Contains(new Exclusion(propertyType, name));
        }

        protected bool IsAssignable(Type fieldType)
        {
            return BGUtil.IsAssignable(fieldType, targetType);
        }


        public class TargetOption
        {
            public Component Component;
            public string Field;
            public bool IsProperty;
            public bool IsPublic;
            public List<BGDataBinderGoA.PathItem> Path;

            protected bool Equals(TargetOption other)
            {
                var result = Equals(Component, other.Component) && string.Equals(Field, other.Field) && IsProperty == other.IsProperty;
                if (!result) return false;

                var myListIsEmpty = Path == null || Path.Count == 0;
                var otherListIsEmpty = other.Path == null || other.Path.Count == 0;
                if (myListIsEmpty && otherListIsEmpty) return true;
                if (myListIsEmpty || otherListIsEmpty) return false;
                if (Path.Count != other.Path.Count) return false;

                for (var i = 0; i < Path.Count; i++)
                    if (!Path[i].Equals(other.Path[i]))
                        return false;

                return true;
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((TargetOption)obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    var hashCode = Component != null ? Component.GetHashCode() : 0;
                    hashCode = (hashCode * 397) ^ (Field != null ? Field.GetHashCode() : 0);
                    hashCode = (hashCode * 397) ^ IsProperty.GetHashCode();
//                    hashCode = (hashCode * 397) ^ (Path != null ? Path.GetHashCode() : 0);
                    return hashCode;
                }
            }

            public static bool operator ==(TargetOption left, TargetOption right)
            {
                return Equals(left, right);
            }

            public static bool operator !=(TargetOption left, TargetOption right)
            {
                return !Equals(left, right);
            }


            public override string ToString()
            {
                return ToString(true);
            }

            public string ToString(bool includeDetails)
            {
                var pathString = FullPath;

                var details = "";
                if (includeDetails)
                {
                    AddDetails(ref details, IsProperty, "property");
                    AddDetails(ref details, !IsPublic, "private");
                }

                AddDetails(ref details, IsRecommended, "RECOMMENDED");
                if (!string.IsNullOrEmpty(details)) pathString = details + "] " + pathString;

                return pathString;
            }

            public bool IsRecommended => WellKnownTargetList.Contains(FullName);

            public string FullName
            {
                get
                {
                    if (Component == null || string.IsNullOrEmpty(Field)) return "None";
                    var componentType = Component.GetType();
                    var fullName = componentType.FullName;
                    if (Path != null && Path.Count > 0)
                        foreach (var path in Path)
                            fullName += "." + path.Field;

                    fullName += "." + Field;
                    return fullName;
                }
            }

            public string FullPath
            {
                get
                {
                    if (Component == null || string.IsNullOrEmpty(Field)) return "None";
                    var componentType = Component.GetType();
                    var message = componentType.Name;
                    if (Path != null && Path.Count > 0)
                        foreach (var path in Path)
                            message += "." + path.Field;

                    var pathString = message + "." + Field;
                    return pathString;
                }
            }

            private void AddDetails(ref string details, bool condition, string detail)
            {
                if (!condition) return;

                if (details.Length == 0) details = "[";
                else details += ',';
                details += detail;
            }
        }

        private class Exclusion
        {
            private readonly Type propertyType;
            private readonly string name;

            public Exclusion(Type propertyType, string name)
            {
                this.propertyType = propertyType;
                this.name = name;
            }

            protected bool Equals(Exclusion other)
            {
                return Equals(propertyType, other.propertyType) && string.Equals(name, other.name);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((Exclusion)obj);
            }

            public override int GetHashCode()
            {
                unchecked { return ((propertyType != null ? propertyType.GetHashCode() : 0) * 397) ^ (name != null ? name.GetHashCode() : 0); }
            }

            public static bool operator ==(Exclusion left, Exclusion right)
            {
                return Equals(left, right);
            }

            public static bool operator !=(Exclusion left, Exclusion right)
            {
                return !Equals(left, right);
            }
        }

        public string[] ToStringArray(bool includeDetails)
        {
            return targetOptions.ConvertAll(i => i == null ? "None" : i.ToString(includeDetails)).ToArray();
        }

        public void ShowAsDropDownMenu(Action<TargetOption> action)
        {
            var menu = new GenericMenu();
            //None & recommended
            for (var i = 0; i < targetOptions.Count; i++)
            {
                var option = targetOptions[i];
                if (option == null)
                {
                    menu.AddItem(new GUIContent("[None]"), targetIndex == i, data => action(null), null);
                    continue;
                }

                if (!option.IsRecommended) continue;
                menu.AddItem(new GUIContent(option.FullPath + " [RECOMMENDED]"), targetIndex == i, data => action((TargetOption)data), option);
            }

            //other
            for (var i = 0; i < targetOptions.Count; i++)
            {
                var option = targetOptions[i];
                var isOn = targetIndex == i;
                if (option == null || option.IsRecommended) continue;
                menu.AddItem(new GUIContent(option.FullPath.Replace('.', '/')), isOn, data => action((TargetOption)data), option);
            }

            menu.ShowAsContext();
        }
    }
}