/*
<copyright file="BGFieldUnityTexture2d.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// texture2d field
    /// </summary>
    [FieldDescriptor(Name = "unityTexture2d", Folder = "Unity Asset", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerUnityTexture2d")]
    public partial class BGFieldUnityTexture2d : BGFieldUnityAssetA<Texture2D>
    {
        public const ushort CodeType = 58;

        /// <inheritdoc />
        public override ushort TypeCode => CodeType;

        //for new field
        public BGFieldUnityTexture2d(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldUnityTexture2d(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc />
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldUnityTexture2d(meta, id, name);
    }
}