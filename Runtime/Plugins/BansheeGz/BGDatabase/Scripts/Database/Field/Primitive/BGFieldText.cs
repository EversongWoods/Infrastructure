/*
<copyright file="BGFieldText.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// text (multiline string) Field 
    /// </summary>
    [FieldDescriptor(Name = "text", Folder = "Primitive", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerText")]
    public partial class BGFieldText : BGFieldStringA, BGFieldTextContract
    {
        public const ushort CodeType = 35;
        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        //for new field
        public BGFieldText(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        //for existing field
        internal BGFieldText(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldText(meta, id, name);
    }
}