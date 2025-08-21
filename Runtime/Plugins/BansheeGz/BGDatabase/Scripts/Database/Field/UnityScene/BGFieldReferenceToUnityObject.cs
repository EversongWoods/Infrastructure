/*
<copyright file="BGFieldReferenceToUnityObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// reference to BGWithId component
    /// </summary>
    [FieldDescriptor(Name = "objectReference", Folder = "Unity Scene", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerReferenceToUnityObject")]
    public partial class BGFieldReferenceToUnityObject : BGFieldReferenceSingleA<BGWithId>, BGFieldReferenceToUnityObjectContract
    {
        public const ushort CodeType = 78;
        
        /// <inheritdoc />
        public override ushort TypeCode => CodeType;

        //for new field
        public BGFieldReferenceToUnityObject(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        protected internal BGFieldReferenceToUnityObject(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Value
        //================================================================================================
        /// <inheritdoc />
        protected override BGId IdProvider(BGWithId component) => component.Id;

        /// <inheritdoc />
        protected override BGWithId GetById(BGId id) => BGWithId.Get(id);

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc />
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldReferenceToUnityObject(meta, id, name);
    }
}