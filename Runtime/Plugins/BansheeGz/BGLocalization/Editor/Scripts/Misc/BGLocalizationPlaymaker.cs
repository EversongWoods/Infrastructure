/*
<copyright file="BGLocalizationPlaymaker.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGLocalizationPlaymaker : BGPlaymakerRegistry.CustomPlaymakerProcessor
    {
        public bool Supported(BGMetaEntity meta) => meta is BGMetaLocalizationSingleValue singleValue && singleValue.FieldType == typeof(BGFieldLocaleString);

        public void Created(BGCodeGenClass builder)
        {
            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = BGLocalizationDna.FieldLocales,
                Type = "FsmString",
                Attributes = new List<BGCodeGenClass.Attribute>(new[] { new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable") })
            });
        }

        public void OnEnterGetById(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI b) => AddLocaleField(b);

        public void OnEnterGetByIndex(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI b) => AddLocaleField(b, !generator.UseCodeGenAddon);

        public void OnEnterGetByName(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI b) => AddLocaleField(b);

        private static void AddLocaleField(BGCodeGenBuilder.BuilderI b, bool locateEntityFirst = false)
        {
            var fieldName = BGLocalizationDna.FieldLocales;
            b.AppendLine("if(!$.IsNone)", fieldName);
            using (b.Braces)
            {
                if (locateEntityFirst) b.AppendLine("var entity = $.GetEntity($);", BGExtensionClassesMeta.MetaPropertyName, BGPlaymakerActionWithFields.VarIndex);
                b.AppendLine("$.Value = entity.Get<$>(BGAddonLocalization.DefaultRepoCurrentLocale);", fieldName, "string");
            }
        }
        public void Reset(BGCodeGenBuilder.BuilderI b) => b.AppendLine("$ = null;", BGLocalizationDna.FieldLocales);
    }
}