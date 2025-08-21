/*
<copyright file="BGFieldValidator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase
{
    /// <summary>
    /// validator for field
    /// </summary>
    public partial class BGFieldValidator : BGValidator
    {
        //=================================================================================================================
        //                      Static
        //=================================================================================================================
        private static readonly List<Tuple<Type, Type>> Type2Validator = new List<Tuple<Type, Type>>();

        /// <summary>
        /// construct validator for provided field 
        /// </summary>
        public static BGFieldValidator GetValidator(BGField field)
        {
            if (Type2Validator.Count == 0) FillInValidators<BGFieldValidator>(Type2Validator);
            var customValidator = Find(Type2Validator, BGReplacementUtils.GetFieldType(field));
            BGFieldValidator fieldValidator = null;
            if (customValidator != null) fieldValidator = BGUtil.Create<BGFieldValidator>(customValidator, false);
            else if (field is BGFieldUnityAssetI)
            {
                var assetValidatorType = BGUtil.GetType("Origine.BGDatabase.Editor.BGFieldValidatorAsset");
                if (assetValidatorType != null) fieldValidator = BGUtil.Create<BGFieldValidator>(assetValidatorType, false);
            }

            if (fieldValidator == null) fieldValidator = new BGFieldValidator();
            fieldValidator.field = field;
            return fieldValidator;
        }

        public static Type Find(List<Tuple<Type,Type>> type2Validator, Type key)
        {
            return (from tuple in type2Validator where tuple.Item1.IsAssignableFrom(key) select tuple.Item2).FirstOrDefault();
        }
        //=================================================================================================================
        //                      Not static
        //=================================================================================================================
        protected virtual BGField field { get; set; }

        //=================================================================================================================
        //                      Methods
        //=================================================================================================================

        /// <summary>
        ///if field data for entity is valid 
        /// </summary>
        public virtual void Validate(BGEntity entity, Func<BGValidationLog[]> logsProvider)
        {
            if (!field.Required) return;
            if (field.GetValue(entity.Id) != null) return;

            Add(logsProvider(), "Field [$] is required, but has no value at entity #$ [$]", field.FullName, entity.Index, entity.FullName);
        }
    }
}