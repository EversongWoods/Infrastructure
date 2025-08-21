/*
<copyright file="BGFieldUnityFont.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// font field
    /// </summary>
    [FieldDescriptor(Name = "unityFont", Folder = "Unity Asset", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerUnityFont")]
    public partial class BGFieldUnityFont : BGFieldUnityAssetA<Font>
    {
        public const ushort CodeType = 50;

        /// <inheritdoc />
        public override ushort TypeCode => CodeType;

        //for new field
        public BGFieldUnityFont(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldUnityFont(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc />
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldUnityFont(meta, id, name);
    }
}