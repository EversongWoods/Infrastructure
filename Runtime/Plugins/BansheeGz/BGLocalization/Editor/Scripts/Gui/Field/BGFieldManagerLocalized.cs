/*
<copyright file="BGFieldManagerLocalized.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerLocalized : BGFieldManagerA
    {
        private GUIContent copyContent;
/*
        private static readonly List<Type> localizableFields = new List<Type>();

        public static List<Type> GetAllLocalizedFields()
        {
            if (localizableFields.Count > 0) return localizableFields;
            BGEditorUtility.ForEachWithAttribute<BGFieldLocalizedAttribute>(
                BGUtil.GetAllImplementations(typeof(BGFieldLocalizedI)),
                (type, attr) => localizableFields.Add(type));

            return localizableFields;
        }
*/


        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var localeEntity = ((BGFieldLocalizedI)field).GetTo(entity.Index);
            if (localeEntity == null)
            {
                BGEditorUtility.Label("Can not find locale entity", fieldContext.Options);
                return;
            }

            var toMeta = ((BGRelationI)field).RelatedMeta;
            var localizationAddon = field.Meta.Repo.Addons.Get<BGAddonLocalization>();
            if (string.IsNullOrEmpty(localizationAddon.CurrentLocale)) GUILayout.Label("No current Locale", new GUIStyle(BGStyle.Cell) { normal = { textColor = Color.red } }, fieldContext.Options);
            else
            {
                var localeField = toMeta.GetField(localizationAddon.CurrentLocale);
                if (localeField == null) BGEditorUtility.Label("Can not find field " + localizationAddon.CurrentLocale, fieldContext.Options);
                else
                {
                    var fieldOptions = fieldContext.Width > 30 ?
                        new BGFieldViewContext(fieldContext.Width - BGEditorUtility.MinRowHeight, fieldContext.Height, fieldContext.ColumnIndex, fieldContext.ColumnsCount) : fieldContext;
                    GetManager(localeField.GetType()).Edit(context, localeField, localeEntity, fieldOptions);

                    if (fieldContext.Width > 30)
                    {
                        BGEditorUtility.Assign(ref copyContent, () => new GUIContent("", "Copy related entity's Id to clipboard"));

                        if (GUILayout.Button(copyContent, BGStyle.Copy, BGEditorUtility.GetOptions(21, 19))) BGEditorUtility.CopyToClipboard(localeEntity.Id.ToString());
                    }
                }
            }
        }

        public override string SettingsToString(BGField field) => "Related: " + ((BGRelationI)field).RelatedMeta.Name;

        public override AddHandler GetAddHandler() => new AddHandlerLocalizedField();

        // public Object LoadAsset(BGField field, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        // {
        //     var toMeta = ((BGRelationI)field).RelatedMeta;
        //     var localeField = toMeta.GetField(BGAddonLocalization.DefaultRepoCurrentLocale);
        //     return ((BGFieldManagerUnityAssetI)GetManager(localeField.GetType())).LoadAsset(field, loaderManager, loader, path);
        // }
        
        private class AddHandlerLocalizedField : AddHandler
        {
            private int relatedIndex;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                relatedIndex = EditorGUILayout.Popup("Related", relatedIndex, GetAllLocalizationMetas(meta, fieldType).ConvertAll(m => m.Name).ToArray(), BGStyle.Editor_MiniPopup);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var allTypes = GetAllLocalizationMetas(meta, fieldType);
                if (allTypes.Count == 0) throw new BGException("Related meta of type 'localization' is required field!");
                BGUtil.Create<BGField>(fieldType, false, meta, name, (BGMetaLocalization)allTypes[relatedIndex]);
//                new BGFieldLocalizedText(meta, name, (BGMetaLocalization) allTypes[relatedIndex]);
            }

            private List<BGMetaEntity> GetAllLocalizationMetas(BGMetaEntity targetMeta, Type fieldType)
            {
                var localeFieldType = BGLocalizedFieldAttribute.Get(fieldType).TargetFieldType;
                var result = new List<BGMetaEntity>();
                BGRepo.I.ForEachMeta(meta => result.Add(meta), meta => !meta.Equals(targetMeta) && meta is BGMetaLocalization localization && localization.FieldType == localeFieldType);
                return result;
            }
        }
    }
}