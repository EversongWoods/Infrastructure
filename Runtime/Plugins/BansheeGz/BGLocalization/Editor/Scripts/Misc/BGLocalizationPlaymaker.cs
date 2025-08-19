/*
<copyright file="BGLocalizationPlaymaker.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGLocalizationPlaymaker : BGPlaymakerActionsGenerator.CustomPlaymakerProcessor
    {
        public bool Supported(BGMetaEntity meta)
        {
            return meta is BGMetaLocalizationSingleValue singleValue && singleValue.FieldType == typeof(BGFieldLocaleString);
        }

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

        public void OnEnterGetById(BGCodeGenBuilder.BuilderI b)
        {
            AddLocaleField(b);
        }

        public void OnEnterGetByIndex(BGCodeGenBuilder.BuilderI b)
        {
            AddLocaleField(b, true);
        }

        public void OnEnterGetByName(BGCodeGenBuilder.BuilderI b)
        {
            AddLocaleField(b);
        }

        private static void AddLocaleField(BGCodeGenBuilder.BuilderI b, bool locateEntityFirst = false)
        {
            var fieldName = BGLocalizationDna.FieldLocales;
            b.AppendLine("if(!$.IsNone)", fieldName);
            using (b.Braces)
            {
                if (locateEntityFirst) b.AppendLine("var entity=$.GetEntity($);", BGExtensionClassesMeta.MetaPropertyName, BGPlaymakerActionsGenerator.VarIndex);
                b.AppendLine("$.Value = entity.Get<$>(BGAddonLocalization.DefaultRepoCurrentLocale);", fieldName, "string");
            }
        }

        public void Reset(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("$ = null;", BGLocalizationDna.FieldLocales);
        }
    }
}