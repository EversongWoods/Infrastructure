/*
<copyright file="BGFieldCalcLong.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// calculated long field. 
    /// </summary>
    [FieldDescriptor(Name = "calculatedLong", Folder = "Calculated", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerCalcLong")]
    public class BGFieldCalcLong : BGFieldCalcA<long>
    {
        public const ushort CodeType = 110;
        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        //================================================================================================
        //                                              Constructors
        //================================================================================================
        public BGFieldCalcLong(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        protected internal BGFieldCalcLong(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldCalcLong(meta, id, name);

        //================================================================================================
        //                                              Methods
        //================================================================================================
        /// <inheritdoc/>
        public override BGCalcTypeCode ResultCode => BGCalcTypeCodeRegistry.Long;
    }
}