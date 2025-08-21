/*
<copyright file="BGLocalizationEditorUglyHacks.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    //this is ugly localization addons hacks to be removed!!!
    public static partial class BGLocalizationEditorUglyHacks
    {
        public const string DataBinderLocale = BGLocalizationUglyHacks.DataBinderLocale;

        //========================================================================
        //                 Playmaker
        //========================================================================
/*
        public static void PlaymakerCustomProcessors(Dictionary<string, BGPlaymakerActionsGenerator.CustomPlaymakerProcessor> metaClass2Processor)
        {
            try
            {
                // localization addon
                metaClass2Processor["Origine.BGDatabase.BGMetaLocalizationSingleValue"] =
                    BGUtil.Create<BGPlaymakerActionsGenerator.CustomPlaymakerProcessor>("Origine.BGDatabase.Editor.BGLocalizationPlaymaker", false);
            }
            catch
            {
                //ignore
            }
        }
*/

        public static bool PlaymakerIsSupported(BGMetaEntity meta)
        {
            var fullname = meta.GetType().FullName;
            if (string.Equals(fullname, "Origine.BGDatabase.BGMetaLocalizationSettings")) return false;
            if (string.Equals(fullname, "Origine.BGDatabase.BGMetaLocalization")) return false;
            if (meta is BGMetaNestedContract nested && string.Equals(nested.Name, "Locale"))
            {
                var relatedMeta = nested.OwnerRelation.RelatedMeta.GetType().FullName;
                if (string.Equals(relatedMeta, "Origine.BGDatabase.BGMetaLocalizationSettings")) return false;
            }

            return true;
        }

        //========================================================================
        //                 BGEditorDataBinderFieldGo
        //========================================================================
        public static bool IsLocalizationSingleValue(BGMetaEntity meta) => meta.GetType().FullName.Equals("Origine.BGDatabase.BGMetaLocalizationSingleValue");
        public static bool IsLocalization(BGMetaEntity meta) => meta.GetType().FullName.Equals("Origine.BGDatabase.BGMetaLocalization");

        public static bool IsAssignableFrom(Type type, BGMetaEntity meta)
        {
            /*
            var propertyInfo = meta.GetType().GetProperty("FieldType");
            if (propertyInfo == null) return false;
            var fieldType= propertyInfo.GetValue(meta);
            if (fieldType == null || !(fieldType is Type)) return false;
            return type.IsAssignableFrom(fieldType);
        */
            var fieldType = GetTableType(meta);
            if (fieldType == null) return false;
            var result = BGUtil.IsAssignable(fieldType, type);
            return result;
        }

        public static Type GetTableType(BGMetaEntity meta)
        {
            if (!IsLocalizationSingleValue(meta)) return null;

            var property = meta.GetType().GetProperty("ValueType", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (property == null) return null;
            return property.GetValue(meta, (object[])null) as Type;
        }

        public static void DataBinderFillSpecialFields(BGMetaEntity meta, List<BGFieldRelationSingleContract> basePath, List<BGDBField.FieldPath> fieldList)
        {
            if (IsLocalizationSingleValue(meta)) fieldList.Add(new BGDBField.FieldPath(DataBinderLocale, basePath));
        }

        //========================================================================
        //                 Settings
        //========================================================================
        public static string SettingsModelClass => "Origine.BGDatabase.Editor.BGSettingsLocalization";

        //========================================================================
        //                 Bolt
        //========================================================================

        //========================================================================
        //                 Classes generation
        //========================================================================
        public static string PostProcessorClass => "Origine.BGDatabase.Editor.BGLocalizationCodeGenPostProcessor";

        //========================================================================
        //                 batch update
        //========================================================================
        public static bool ExcludedFromBatchUpdate(BGField field)
        {
            if (IsLocalizedField(field)) return true;
            if (field.GetType().FullName.StartsWith("Origine.BGDatabase.BGFieldLocale", StringComparison.Ordinal)) return true;

            if (string.Equals(field.Meta.Name, "Locale") && field.Meta is BGMetaNestedContract && field is BGFieldEntityName) return true;

            return false;
        }

        public static bool IsLocalizedField(BGField field) => field is BGRelationI && field.GetType().FullName.Contains("BGFieldLocalized");

        //========================================================================
        //                 rows update
        //========================================================================
        public static bool ExcludedFromRowsCopyMove(BGMetaEntity meta)
        {
            switch (meta.GetType().Name)
            {
                case "BGMetaLocalization":
                case "BGMetaLocalizationSettings":
                    return true;
            }

            if (meta is BGMetaNestedContract && "Locale".Equals(meta.Name)) return true;
            return false;
        }

        public static void ResetStyles()
        {
            var resourcesTypes = new[]
                { "Origine.BGDatabase.Editor.BGLocalizationResourcesLight", "Origine.BGDatabase.Editor.BGLocalizationResourcesDark" };
            var styleTypes = new[] { "Origine.BGDatabase.Editor.BGStyleLocalizationLight", "Origine.BGDatabase.Editor.BGStyleLocalizationDark" };

            foreach (var resourcesTypeStr in resourcesTypes)
            {
                var resourcesType = BGUtil.GetType(resourcesTypeStr);
                if (resourcesType == null) continue;
                var fields = resourcesType.GetFields(BindingFlags.Public | BindingFlags.Static);
                foreach (var field in fields)
                {
                    if (field.FieldType.Name != "BGEditorLocalizationIcon") continue;
                    var icon = (BGBinaryResourceTexture)field.GetValue(null);
                    icon?.ReleaseTexture();
                }
            }

            foreach (var styleTypeStr in styleTypes)
            {
                var styleType = BGUtil.GetType(styleTypeStr);
                if (styleType == null) continue;
                var fields = styleType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                foreach (var field in fields)
                {
                    if (field.FieldType != typeof(GUIStyle)) continue;
                    field.SetValue(null, null);
                }
            }

            var iconType = BGUtil.GetType("Origine.BGDatabase.Editor.BGEditorLocalizationIcon");
            if (iconType != null)
            {
                var method = iconType.GetMethod("Reset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (method != null) method.Invoke(null, null);
            }
        }

        public static void AddCopyPasteProcessors(List<BGCopyPasteProcessorI> prototypes)
        {
            AddCopyPasteProcessor(prototypes, "Origine.BGDatabase.Editor.BGCopyPasteProcessorLocalized");
            AddCopyPasteProcessor(prototypes, "Origine.BGDatabase.Editor.BGCopyPasteProcessorLocale");
            AddCopyPasteProcessor(prototypes, "Origine.BGDatabase.Editor.BGCopyPasteProcessorLocaleString");
        }

        private static void AddCopyPasteProcessor(List<BGCopyPasteProcessorI> prototypes, string clazz)
        {
            var type = BGUtil.GetType(clazz);
            if (type != null) prototypes.Add((BGCopyPasteProcessorI)Activator.CreateInstance(type));
        }
    }
}