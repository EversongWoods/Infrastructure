/*
<copyright file="BGFieldModelSOUnityScriptableObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOUnityScriptableObject : BGFieldModelSOUnityAsset
    {
        private BGFieldUnityScriptableObject AssetField => (BGFieldUnityScriptableObject)Field;

        public BGFieldModelSOUnityScriptableObject(BGRepoModelSO.MetaModel metaModel, BGFieldUnityScriptableObject field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
        }

        protected override Type GetFieldType() => AssetField.AssetType ?? typeof(ScriptableObject);
        public override string GetFieldTypeName() => AssetField.AssetType != null ? AssetField.AssetType.FullName : typeof(ScriptableObject).FullName;
    }
}