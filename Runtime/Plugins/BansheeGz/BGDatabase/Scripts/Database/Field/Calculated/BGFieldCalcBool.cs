/*
<copyright file="BGFieldCalcBool.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// calculated bool field. 
    /// </summary>
    [FieldDescriptor(Name = "calculatedBool", Folder = "Calculated", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerCalcBool")]
    public class BGFieldCalcBool : BGFieldCalcA<bool>
    {
        public const ushort CodeType = 3;
        public override ushort TypeCode => CodeType;

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGFieldCalcBool(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected internal BGFieldCalcBool(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldCalcBool(meta, id, name);

        //================================================================================================
        //                                              Methods
        //================================================================================================
        /// <inheritdoc/>
        public override BGCalcTypeCode ResultCode => BGCalcTypeCodeRegistry.Bool;
    }
}