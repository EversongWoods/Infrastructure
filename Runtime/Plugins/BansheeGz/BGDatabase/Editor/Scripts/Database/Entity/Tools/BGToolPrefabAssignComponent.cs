/*
<copyright file="BGToolPrefabAssignComponent.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// This utility scans rows and add BGEntityGo component to prefab field 
    /// </summary>
    public class BGToolPrefabAssignComponent : BGEntityTool
    {
        private enum PrefabActionEnum
        {
            Add,
            Remove,
        }

        public override string Title => "Prefabs tools/Manage database component";

        protected override Vector2 Size => new Vector2(400, 200);

        protected override bool RequireWindow => true;
        public override string Description => "This utility iterate rows and add/remove BGEntityGo or generated database component for prefab field value";

        private bool useCodeGeneratedComponent;
        private BGFieldUnityPrefab field;
        private PrefabActionEnum action;

        public override void Ui()
        {
            //field
            ShowField(Meta, field, f => field = (BGFieldUnityPrefab)f, f => f is BGFieldUnityPrefab, "Prefab field");

            action = (PrefabActionEnum)EditorGUILayout.EnumPopup(new GUIContent("Action"), action, BGStyle.Editor_MiniPopup);

            switch (action)
            {
                case PrefabActionEnum.Add:
                    var type = GetCodeGenType(out var details);
                    using (BGUsingEditor.DisableGUI(type == null))
                    {
                        var label = "Use generated component (" + (type != null ? type.FullName : details) + ")";
                        if (type == null) useCodeGeneratedComponent = false;
                        BGEditorUtility.Toggle(new GUIContent(label, label), useCodeGeneratedComponent, b => useCodeGeneratedComponent = b);
                    }

                    break;
                case PrefabActionEnum.Remove:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override void DoIt()
        {
            if (field == null) throw new Exception("Field is not selected");
            switch (action)
            {
                case PrefabActionEnum.Add:
                    Add();
                    break;
                case PrefabActionEnum.Remove:
                    Delete();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            EditorUtility.DisplayDialog("Info", "Finished ok!", "ok");
        }

        private void Add()
        {
            var type = useCodeGeneratedComponent ? GetCodeGenType(out var details) : null;
            Meta.ForEachEntity(entity =>
            {
                var prefab = field[entity.Index];
                if (prefab == null) return;
                BGEntityGo component = null;
                if (type != null) component = (BGEntityGo)prefab.GetComponent(type);
                if (component == null) component = prefab.GetComponent<BGEntityGo>();
                if (component == null)
                {
                    if (type != null) component = (BGEntityGo)prefab.AddComponent(type);
                    else component = prefab.AddComponent<BGEntityGo>();
                }

                component.Entity = entity;
                EditorUtility.SetDirty(component);
                EditorUtility.SetDirty(prefab);
            });
        }

        private void Delete()
        {
            var type = GetCodeGenType(out var details);
            Meta.ForEachEntity(entity =>
            {
                var prefab = field[entity.Index];
                if (prefab == null) return;
                if (type != null)
                {
                    var components = prefab.GetComponents(type);
                    for (var i = components.Length - 1; i >= 0; i--)
                    {
                        var component = components[i];
                        Object.DestroyImmediate(component, true);
                    }
                }

                var components2 = prefab.GetComponents<BGEntityGo>();
                for (var i = components2.Length - 1; i >= 0; i--)
                {
                    var component = components2[i];
                    Object.DestroyImmediate(component, true);
                }
                EditorUtility.SetDirty(prefab);
            });
        }

        private Type GetCodeGenType(out string error)
        {
            var codeGenModel = BGSettingsEditor.Model.CodeGenMonoBehaviorClasses;
            var codeGenEnabled = codeGenModel != null && !string.IsNullOrEmpty(codeGenModel.SourceFolder) && !string.IsNullOrEmpty(codeGenModel.GeneratorClass);
            if (!codeGenEnabled)
            {
                error = "codegen not enabled";
                return null;
            }

            var componentClass = "";
            if (!string.IsNullOrEmpty(codeGenModel.Package)) componentClass = codeGenModel.Package + ".";
            componentClass += (codeGenModel.ClassesNamePrefix ?? "") + Meta.Name;
            var type = BGUtil.GetType(componentClass);
            if (type == null)
            {
                error = $"type {componentClass} not found";
                return null;
            }

            if (!typeof(BGEntityGo).IsAssignableFrom(type))
            {
                error = $"type {componentClass} does not extends from BGEntityGo";
                return null;
            }

            error = "";
            return type;
        }
    }
}