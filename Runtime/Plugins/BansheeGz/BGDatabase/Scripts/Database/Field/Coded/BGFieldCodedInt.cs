/*
<copyright file="BGFieldCodedInt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// int programmable field
    /// </summary>
    [FieldDescriptor(Name = "programmableInt", Folder = "Programmable", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerCodedInt")]
    public class BGFieldCodedInt : BGFieldCodedA<int>
    {
        public const ushort CodeType = 102;
        public override ushort TypeCode => CodeType;

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGFieldCodedInt(BGMetaEntity meta, string name, Type delegateType) : base(meta, name, delegateType)
        {
        }

        protected internal BGFieldCodedInt(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldCodedInt(meta, id, name);
    }
}