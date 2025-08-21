/*
<copyright file="BGExtensionClassesFieldSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityScriptableObject) })]
    public class BGExtensionClassesFieldSO : BGExtensionClassesField
    {
        public override void Init(BGField field, BGExtensionClassesGenerator generator)
        {
            base.Init(field, generator);
            var fieldSo = (BGFieldUnityScriptableObject)field;

            if (fieldSo.ScriptableObjectType == null || !fieldSo.ScriptableObjectType.IsSubclassOf(typeof(ScriptableObject))) return;


            Type = fieldSo.ScriptableObjectType.FullName;

            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(field), generator.Addon.InitializationStrategy);

            Getter = b =>
            {
                generator.CheckForDelete(b);
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone() => new BGExtensionClassesFieldSO();
    }
}