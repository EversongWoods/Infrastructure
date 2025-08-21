/*
<copyright file="BGFieldValidatorAsset.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldValidatorAsset : BGFieldValidator
    {
        private BGField _field;
        private BGAssetLoaderManagerA loaderManager;
        private int typeConstant = -1;
        private BGAssetLoaderA loader;
        private BGFieldManagerA manager;

        protected override BGField field
        {
            get => _field;
            set
            {
                _field = value;
                manager = BGFieldManagerA.GetManager(_field.GetType(), true);
                var fieldWithLoader = (BGAssetLoaderA.WithLoaderI)_field;
                loader = fieldWithLoader.AssetLoader;
                loaderManager = BGAssetLoaderManagerA.GetManager(fieldWithLoader.AssetLoader.GetType());

                var valueType = _field.ValueType;
                if (valueType == typeof(AudioClip)) typeConstant = 0;
                else if (valueType == typeof(Font)) typeConstant = 1;
                else if (valueType == typeof(Material)) typeConstant = 2;
                else if (valueType == typeof(Object)) typeConstant = 3;
                else if (valueType == typeof(GameObject)) typeConstant = 4;
                else if (valueType == typeof(ScriptableObject)) typeConstant = 5;
                else if (valueType == typeof(Sprite)) typeConstant = 6;
                else if (valueType == typeof(Texture)) typeConstant = 7;
                else if (valueType == typeof(Texture2D)) typeConstant = 8;
                else if (valueType == typeof(Sprite[])) typeConstant = 9;
                else
                    //sprite array or objects list
                    typeConstant = -1;
            }
        }

        public override void Validate(BGEntity entity, Func<BGValidationLog[]> logsProvider)
        {
            if (!field.Required) return;

            var path = ((BGFieldUnityAssetI)field).GetAssetPath(entity.Index);
            if (!string.IsNullOrEmpty(path))
            {
                var asset = Load(path);
                if (asset != null) return;
            }

            Add(logsProvider(), "Field [$] is required, but has no value at entity #$ [$]", field.FullName, entity.Index, entity.FullName);
        }

        private object Load(string path)
        {
            if (typeConstant == -1) return null;
            object result = null;
            switch (typeConstant)
            {
                case 0:
                    result = Load<AudioClip>(path);
                    break;
                case 1:
                    result = Load<Font>(path);
                    break;
                case 2:
                    result = Load<Material>(path);
                    break;
                case 3:
                    result = Load<Object>(path);
                    break;
                case 4:
                    result = Load<GameObject>(path);
                    break;
                case 5:
                    result = Load<ScriptableObject>(path);
                    break;
                case 6:
                    result = Load<Sprite>(path);
                    break;
                case 7:
                    result = Load<Texture>(path);
                    break;
                case 8:
                    result = Load<Texture2D>(path);
                    break;
                case 9:
                    var array = LoadAll<Sprite>(path);
                    if (array != null && array.Length > 0) result = array;
                    break;
            }


            return result;
        }

        private T Load<T>(string path) where T : Object
        {
            return ((BGFieldManagerUnityAssetA<T>)manager).Load(loaderManager, loader, path);
        }

        private T[] LoadAll<T>(string path) where T : Object
        {
            return ((BGFieldManagerUnityAssetArrayA<T>)manager).Load(loaderManager, loader, path);
        }
    }
}