/*
<copyright file="BGLocalizationCodeGenPostProcessor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGLocalizationCodeGenPostProcessor : BGCodeGeneratorA.CustomGeneratorPostProcess
    {
        public const string LocaleField = "LocalizedValue";

        public void PostExtensionClass(BGMetaEntity meta, BGCodeGenClass codeGenClass) => AddLocalizedProperty(meta, codeGenClass, "Index");

        public void PostMonoClass(BGMetaEntity meta, BGCodeGenClass codeGenClass) => AddLocalizedProperty(meta, codeGenClass, "Entity.Index");

        private void AddLocalizedProperty(BGMetaEntity meta, BGCodeGenClass codeGenClass, string indexName)
        {
            if (!(meta is BGMetaLocalizationA metaTyped)) return;
            var fieldTypeFullName = BGDBLocaleFieldValueProvider.GetValueTypeByField(metaTyped).FullName;
            codeGenClass.Add(new BGCodeGenClass.Property
            {
                Type = fieldTypeFullName,
                ProperyName = LocaleField,
                Getter = b =>
                {
                    b.AppendLine("return $.GetField<$>(BGAddonLocalization.DefaultRepoCurrentLocale)[$];", BGExtensionClassesMeta.MetaPropertyName, fieldTypeFullName, indexName);
                },
                Setter = b =>
                {
                    b.AppendLine("$.GetField<$>(BGAddonLocalization.DefaultRepoCurrentLocale)[$] = value;", BGExtensionClassesMeta.MetaPropertyName, fieldTypeFullName, indexName);
                }
            });
        }
    }
}