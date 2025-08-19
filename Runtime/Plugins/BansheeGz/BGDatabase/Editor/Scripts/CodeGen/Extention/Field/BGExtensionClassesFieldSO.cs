/*
<copyright file="BGExtensionClassesFieldSO.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [BGExtensionClassesGenerator.FieldBuilder(FieldTypes = new[] { typeof(BGFieldUnityScriptableObject) })]
    public class BGExtensionClassesFieldSO : BGExtensionClassesField
    {
        public override void Init(BGField field, string name, BGExtensionClassesGenerator generator)
        {
            base.Init(field, name, generator);
            var fieldSo = (BGFieldUnityScriptableObject)field;

            if (fieldSo.ScriptableObjectType == null || !fieldSo.ScriptableObjectType.IsSubclassOf(typeof(ScriptableObject))) return;


            Type = fieldSo.ScriptableObjectType.FullName;

            var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(name);

            Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", Type, fieldPropertyName);
            };
        }

        public override object Clone() => new BGExtensionClassesFieldSO();
    }
}