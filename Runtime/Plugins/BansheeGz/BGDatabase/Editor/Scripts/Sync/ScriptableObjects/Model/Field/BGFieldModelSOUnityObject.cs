/*
<copyright file="BGFieldModelSOUnityObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOUnityObject : BGFieldModelSOUnityAsset
    {
        private BGFieldUnityObject AssetField => (BGFieldUnityObject)Field;

        public BGFieldModelSOUnityObject(BGRepoModelSO.MetaModel metaModel, BGFieldUnityObject field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
        }

        protected override Type GetFieldType() => AssetField.AssetType ?? typeof(Object);
        public override string GetFieldTypeName() => AssetField.AssetType != null ? AssetField.AssetType.FullName : typeof(Object).FullName;
    }
}