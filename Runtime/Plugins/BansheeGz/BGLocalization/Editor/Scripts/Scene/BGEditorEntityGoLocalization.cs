/*
<copyright file="BGEditorEntityGoLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorEntityGoLocalization : BGEditorEntityGoDefault
    {
        private const int MaxRecursion = 3;

        private static readonly List<PropertyExclusion> PropertyExcludeList = new List<PropertyExclusion>
        {
            new PropertyExclusion(typeof(Renderer), "material"),
            new PropertyExclusion(typeof(Object), "name"),
            new PropertyExclusion(typeof(Component), "tag"),
            new PropertyExclusion(typeof(Component), "transform"),
            new PropertyExclusion(typeof(Component), "gameObject"),
            new PropertyExclusion(typeof(Component), "rigidbody"),
            new PropertyExclusion(typeof(Component), "rigidbody2D"),
            new PropertyExclusion(typeof(Component), "camera"),
            new PropertyExclusion(typeof(Component), "light"),
            new PropertyExclusion(typeof(Component), "animation"),
            new PropertyExclusion(typeof(Component), "constantForce"),
            new PropertyExclusion(typeof(Component), "renderer"),
            new PropertyExclusion(typeof(Component), "audio"),
            new PropertyExclusion(typeof(Component), "guiText"),
            new PropertyExclusion(typeof(Component), "networkView"),
            new PropertyExclusion(typeof(Component), "guiElement"),
            new PropertyExclusion(typeof(Component), "guiTexture"),
            new PropertyExclusion(typeof(Component), "collider"),
            new PropertyExclusion(typeof(Component), "collider2D"),
            new PropertyExclusion(typeof(Component), "hingeJoint"),
            new PropertyExclusion(typeof(Component), "particleEmitter"),
            new PropertyExclusion(typeof(Component), "particleSystem"),
            new PropertyExclusion(typeof(GameObject), "tag")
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

        private readonly List<LocalizationTarget> targetOptions = new List<LocalizationTarget>();

        // private BGLocalizationGoA localizationGo;
        private BGEntity lastEntity;
        private int targetIndex;
        private bool includePrivate;

        private BGLocalizationGoA localizationGo => (BGLocalizationGoA)entityGo;

        public override BGTreeViewMeta.TreeConfig MetaTreeConfig
        {
            get { return new BGTreeViewMeta.TreeConfig { metaFilter = meta => meta is BGMetaLocalizationA }; }
        }

        public BGEditorEntityGoLocalization(BGEditorEntityGoContext context) : base(context)
        {
            lastEntity = localizationGo.Entity;
            includePrivate = localizationGo.IncludePrivate;
            InitTargets();
        }

        private void InitTargets()
        {
            lastEntity = localizationGo.Entity;
            includePrivate = localizationGo.IncludePrivate;
            targetIndex = 0;
            targetOptions.Clear();
            targetOptions.Add(new LocalizationTarget());
            if (lastEntity == null || !(localizationGo.Meta is BGMetaLocalizationA)) return;

            var addon = lastEntity.Repo.Addons.Get<BGAddonLocalization>();
            var field = lastEntity.Meta.GetField(addon.CurrentLocale);
            if (field == null) return;

            var valueType = field.ValueType;
            var components = localizationGo.GetComponents<Component>();

            var count = 0;
            foreach (var component in components)
            {
                if (component == localizationGo) continue;
                if (component is Transform) continue;

                Init(ref count, 0, component, valueType, component.GetType(), null);
            }
        }

        private void Init(ref int count, int level, Component component, Type valueType, Type objType, List<BGLocalizationGoA.LocalizationPath> path)
        {
            count++;
            level++;

            var bindingFlags = includePrivate ? BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance : BindingFlags.Public | BindingFlags.Instance;
            var typeFields = objType.GetFields(bindingFlags);
            foreach (var typeField in typeFields)
            {
                var fieldType = typeField.FieldType;
                if (IsAssignable(fieldType, valueType)) AddOption(component, typeField.Name, path, typeField.IsPublic, false, false, 0);
                else if (fieldType.IsArray && IsAssignable(fieldType.GetElementType(), valueType)) AddOption(component, typeField.Name, path, typeField.IsPublic, false, true, 0);
                else if (!IsBasic(fieldType))
                {
                    if (level > MaxRecursion) continue;

                    var newPath = path == null ? new List<BGLocalizationGoA.LocalizationPath>() : new List<BGLocalizationGoA.LocalizationPath>(path);
                    newPath.Add(new BGLocalizationGoA.LocalizationPath { Field = typeField.Name });
                    Init(ref count, level, component, valueType, fieldType, newPath);
                }
            }

            var typeProperties = objType.GetProperties(bindingFlags);
            foreach (var typeProperty in typeProperties)
            {
                var propertyType = typeProperty.PropertyType;
                if (IsException(objType, typeProperty.Name)) continue;
                var setter = typeProperty.GetSetMethod(includePrivate);
                if (setter != null && IsAssignable(propertyType, valueType)) AddOption(component, typeProperty.Name, path, setter.IsPublic, true, false, 0);
                else if (setter != null && propertyType.IsArray && IsAssignable(propertyType.GetElementType(), valueType))
                    AddOption(component, typeProperty.Name, path, setter.IsPublic, true, true, 0);
                else
                {
                    if (IsBasic(propertyType)) continue;
                    if (typeProperty.GetGetMethod() == null) continue;
                    if (level > MaxRecursion) continue;

                    var newPath = path == null ? new List<BGLocalizationGoA.LocalizationPath>() : new List<BGLocalizationGoA.LocalizationPath>(path);
                    newPath.Add(new BGLocalizationGoA.LocalizationPath { Field = typeProperty.Name, IsProperty = true });
                    Init(ref count, level, component, valueType, propertyType, newPath);
                }
            }
        }

        private bool IsAssignable(Type fieldType, Type valueType)
        {
            return valueType == typeof(Object) ? valueType.IsAssignableFrom(fieldType) : fieldType.IsAssignableFrom(valueType);
        }

        private void AddOption(Component component, string targetField, List<BGLocalizationGoA.LocalizationPath> path, bool isPublic, bool isProperty, bool isArray, int arrayIndex)
        {
            var newTarget = new LocalizationTarget
            {
                Component = component,
                Field = targetField,
                Path = path,
                IsPublic = isPublic,
                IsProperty = isProperty,
                IsArray = isArray,
                ArrayIndex = arrayIndex
            };
            targetOptions.Add(newTarget);
            if (localizationGo.IsTarget(newTarget.Component, newTarget.Field, newTarget.Path)) targetIndex = targetOptions.Count - 1;
        }

        private bool IsException(Type type, string property)
        {
            foreach (var exclusion in PropertyExcludeList)
            {
                if (!string.Equals(property, exclusion.Name)) continue;
                if (!exclusion.Type.IsAssignableFrom(type)) continue;
                return true;
            }

            return false;
        }

        private bool IsBasic(Type fieldType)
        {
            if (Type.GetTypeCode(fieldType) != TypeCode.Object) return true;

            return false;
        }

        public override void Gui()
        {
            if (localizationGo.Entity != null && localizationGo.Meta is BGMetaLocalizationA)
            {
                if (!includePrivate == localizationGo.IncludePrivate || !Equals(lastEntity, localizationGo.Entity)) InitTargets();

                EntityGui();

                EditorGUILayout.LabelField("Target type: " + GetTargetType((BGMetaLocalizationA)localizationGo.Meta));

                // EditorGUILayout.PropertyField(serializedObject.FindProperty("includePrivate"));
                var newIncludePrivate = GUILayout.Toggle(localizationGo.IncludePrivate, "Include private", BGStyle.Editor_toggle);
                if (newIncludePrivate != localizationGo.IncludePrivate)
                {
                    Change(serializedObject, "includePrivate", property =>
                    {
                        property.boolValue = newIncludePrivate;
                    });
                    GUIUtility.ExitGUI();
                }


                var newIndex = EditorGUILayout.Popup("Target", targetIndex, targetOptions.ConvertAll(i => i.ToString()).ToArray(), BGStyle.Editor_MiniPopup);
                if (targetIndex != newIndex)
                {
                    var option = targetOptions[newIndex];
                    localizationGo.Path = option.Path;
                    Change(serializedObject, "targetComponent", property => property.objectReferenceValue = option.Component);
                    Change(serializedObject, "targetField", property => property.stringValue = option.Field);
                    Change(serializedObject, "isTargetProperty", property => property.boolValue = option.IsProperty);
                    Change(serializedObject, "isArray", property => property.boolValue = option.IsArray);
                    Change(serializedObject, "arrayIndex", property => property.intValue = option.ArrayIndex);
                    targetIndex = newIndex;
                }

                if (localizationGo.IsArray) EditorGUILayout.PropertyField(serializedObject.FindProperty("arrayIndex"));
            }
            else EntityGui();
        }

        private string GetTargetType(BGMetaLocalizationA localizationGoMeta)
        {
            var type = localizationGoMeta?.FieldType;
            if (type == null) return "Unknown";

            var attribute = BGLocaleFieldAttribute.Get(type);
            if (attribute == null) return "Unknown";

            return BGAttribute.GetName(attribute.DelegateFieldType);
        }

        protected override void ShowFields(BGEntity entity)
        {
            if (entity != null && !(entity.Meta is BGMetaLocalizationA)) BGEditorUtility.HelpBox("Entity is connected to wrong meta. Meta should be of type localization", MessageType.Error);
            else base.ShowFields(entity);
        }

        protected override void EntityChanged(object sender, BGEventArgsEntityUpdated e)
        {
            base.EntityChanged(sender, e);
            InitTargets();
        }

        private class LocalizationTarget
        {
            public Component Component;
            public string Field;
            public bool IsProperty;
            public bool IsPublic;
            public bool IsArray;
            public int ArrayIndex;
            public List<BGLocalizationGoA.LocalizationPath> Path;

            public override string ToString()
            {
                if (Component == null || string.IsNullOrEmpty(Field)) return "None";

                var componentType = Component.GetType();
                var message = componentType.Name;
                var fullName = componentType.FullName;
                if (Path != null && Path.Count > 0)
                    foreach (var path in Path)
                    {
                        message += "." + path.Field;
                        fullName += "." + path.Field;
                    }

                var pathString = message + "." + Field;
                fullName += "." + Field;

                var detailsAdded = false;
                pathString = AddDetails(pathString, ref detailsAdded, IsProperty, "property");
                pathString = AddDetails(pathString, ref detailsAdded, !IsPublic, "private");
                pathString = AddDetails(pathString, ref detailsAdded, IsArray, "array");

                if (detailsAdded) pathString += "]";
                if (WellKnownTargetList.Contains(fullName)) pathString = "[RECOMMENDED] " + pathString;
                return pathString;
            }

            private string AddDetails(string message, ref bool detailsAdded, bool condition, string detail)
            {
                if (!condition) return message;

                if (!detailsAdded) message += " [";
                else message += ",";

                message += detail;

                detailsAdded = true;
                return message;
            }
        }

        private class PropertyExclusion
        {
            public readonly Type Type;
            public readonly string Name;

            public PropertyExclusion(Type type, string name)
            {
                Type = type;
                Name = name;
            }

            protected bool Equals(PropertyExclusion other)
            {
                return Equals(Type, other.Type) && string.Equals(Name, other.Name);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != GetType()) return false;
                return Equals((PropertyExclusion)obj);
            }

            public override int GetHashCode()
            {
                unchecked { return ((Type != null ? Type.GetHashCode() : 0) * 397) ^ (Name != null ? Name.GetHashCode() : 0); }
            }
        }
    }
}