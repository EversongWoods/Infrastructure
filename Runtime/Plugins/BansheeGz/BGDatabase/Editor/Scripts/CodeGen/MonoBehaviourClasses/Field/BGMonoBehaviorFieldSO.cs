/*
<copyright file="BGMonoBehaviorFieldSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon(FieldTypes = new[] { typeof(BGFieldUnityScriptableObject) })]
    [BGMonoBehaviorClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityScriptableObject) })]
    public class BGMonoBehaviorFieldSO : BGMonoBehaviorField
    {
        public override void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            base.Init(generator, field, true);

            var fieldSo = (BGFieldUnityScriptableObject)field;

            if (fieldSo.ScriptableObjectType == null || !fieldSo.ScriptableObjectType.IsSubclassOf(typeof(ScriptableObject))) return;

            Type = fieldSo.ScriptableObjectType.FullName;

            var fieldProperty = GetMetaFieldPropertyName(generator, field);
            Getter = b => b.AppendLine("return ($) $[Entity.Index];", Type, fieldProperty);
        }

        public override object Clone() => new BGMonoBehaviorFieldSO();
    }
}