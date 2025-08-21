/*
<copyright file="BGFieldManagerLocaleAsset.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerLocaleAsset : BGFieldManagerA, BGFieldManagerUnityAssetI
    {
        private readonly Action<BGField> EditAction = field =>
        {
            var typed = (BGAssetLoaderA.WithLoaderI)field;
            BGPopup.Popup("Field settings", 400, 200, popup =>
            {
                var loaderTypes = BGAssetLoaderA.LoaderTypes;
                var names = loaderTypes.ConvertAll(BGAttribute.GetName).ToArray();
                var index = loaderTypes.FindIndex(type => type == typed.AssetLoader.GetType());

                var newIndex = EditorGUILayout.Popup("Loader", index, names, BGStyle.Editor_MiniPopup);
                if (newIndex != index)
                {
                    typed.AssetLoader = BGUtil.Create<BGAssetLoaderA>(loaderTypes[newIndex], false);
                    GUIUtility.ExitGUI();
                }

                BGAssetLoaderManagerA.GetManager(typed.AssetLoader.GetType()).Edit(typed.AssetLoader);
            });
        };

        public override Action<BGField> GetEditSettings() => EditAction;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var localizationAddon = field.Meta.Repo.Addons.Get<BGAddonLocalization>();
            if (localizationAddon == null)
            {
                BGEditorUtility.Label("No localization addon", fieldContext.Options);
                return;
            }
            // var targetField = localizationAddon.GetTargetField(field);

            //this call ensures the value is there 
//            var oldValue = field.GetValue(entity.Id); <- this produces error with addressables!!!

            BGField targetField = null;
            BGEntity delegateEntity = null;
            if (!BGFieldManagerLocaleString.IsActionValid(() =>
                {
                    var fieldLocaleWithDelegateI = field as BGFieldLocaleWithDelegateI;
                    fieldLocaleWithDelegateI.EnsureDelegateEntity(entity.Id);
                    targetField = fieldLocaleWithDelegateI.FieldDelegate;

                    delegateEntity = targetField.Meta[entity.Id];
                }, fieldContext.Options, fieldContext.Last)) return;
            GetManager(targetField.GetType()).Edit(context, targetField, delegateEntity, fieldContext);
        }

        public Object LoadAsset(BGField field, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path)
        {
            var targetFieldType = ((BGFieldLocaleWithDelegateI)field).FieldDelegate.GetType();
            return ((BGFieldManagerUnityAssetI)GetManager(targetFieldType)).LoadAsset(field, loaderManager, loader, path);
        }
    }
}