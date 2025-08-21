/*
<copyright file="BGFieldCalcObject.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// calculated object field. 
    /// </summary>
    [FieldDescriptor(Name = "calculatedObject", Folder = "Calculated", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerCalcObject")]
    public class BGFieldCalcObject : BGFieldCalcA<object>
    {
        public const ushort CodeType = 6;
        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGFieldCalcObject(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected internal BGFieldCalcObject(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldCalcObject(meta, id, name);

        //================================================================================================
        //                                              Methods
        //================================================================================================
        /// <inheritdoc/>
        public override BGCalcTypeCode ResultCode => BGCalcTypeCodeRegistry.Object;
    }
}