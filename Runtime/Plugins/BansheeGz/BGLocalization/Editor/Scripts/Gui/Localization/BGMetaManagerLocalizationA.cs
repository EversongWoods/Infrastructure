/*
<copyright file="BGMetaManagerLocalizationA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGMetaManagerLocalizationA : BGMetaManagerA
    {
        private static readonly List<Type> AllLocaleFields = new List<Type>();
        private AddHandler addHandler;

        protected static List<Type> Fields
        {
            get
            {
                if (AllLocaleFields.Count > 0) return AllLocaleFields;
                BGEditorUtility.ForEachWithAttribute<BGLocaleFieldAttribute>(
                    BGUtil.GetAllImplementations(typeof(BGFieldLocaleI)),
                    (type, attr) => AllLocaleFields.Add(type));
                return AllLocaleFields;
            }
        }

        public override AddHandler GetAddHandler()
        {
            return addHandler ?? (addHandler = NewAddHandler());
        }

        protected abstract AddHandler NewAddHandler();

        protected abstract class LocalizationAddHandlerA : AddHandler
        {
            protected int fieldTypeIndex;
            // protected int loaderIndex = BGAssetLoaderA.LoaderTypes.FindIndex(type => type == typeof(BGAssetLoaderResources));

            public override void OnGui()
            {
                fieldTypeIndex = EditorGUILayout.Popup("Field Type", fieldTypeIndex, Fields.ConvertAll(type => BGLocaleFieldAttribute.Get(type).Name).ToArray(), BGStyle.Editor_MiniPopup);
                /*
                if (typeof(BGAssetLoaderA.WithLoaderI).IsAssignableFrom(Fields[fieldTypeIndex]))
                {
                    loaderIndex = EditorGUILayout.Popup("Loader", loaderIndex, BGAssetLoaderA.LoaderTypes.ConvertAll(type => BGAssetLoaderA.AssetLoaderDescriptor.Get(type).Name).ToArray(), BGStyle.Editor_MiniPopup);
                }
            */
            }
        }
    }
}