/*
<copyright file="BGFieldLocalizedSprite.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "localizedSprite", Folder = "Localization", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerLocalized")]
    [BGLocalizedField(Name = "unitySprite", TargetFieldType = typeof(BGFieldLocaleSprite))]
    public partial class BGFieldLocalizedSprite : BGFieldLocalizedAssetA<Sprite>
    {
        public const ushort CodeType = 92;
        public override ushort TypeCode => CodeType;

        public BGFieldLocalizedSprite(BGMetaEntity meta, string name, BGMetaLocalization to) : base(meta, name, to)
        {
        }

        internal BGFieldLocalizedSprite(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory()
        {
            return (meta, id, name) => new BGFieldLocalizedSprite(meta, id, name);
        }
    }
}