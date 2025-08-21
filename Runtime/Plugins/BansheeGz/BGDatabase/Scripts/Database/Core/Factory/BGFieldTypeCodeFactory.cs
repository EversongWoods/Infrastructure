/*
<copyright file="BGFieldTypeCodeFactory.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Registry for mapping field code to field type
    /// PROPOSED CHANGE: This class should be auto-generated with code generator somehow
    /// </summary>
    public class BGFieldTypeCodeFactory : BGFieldTypeCodeFactory.BGFieldTypeCodeFactoryI
    {
        //singleton object
        public static readonly BGFieldTypeCodeFactory Instance = new BGFieldTypeCodeFactory();

        private BGFieldTypeCodeFactory()
        {
        }

        /// <summary>
        /// Create database field using provided type code and parameters
        /// </summary>
        public BGField Create(BGMetaEntity meta, ushort typeCode, BGId id, string name, ArraySegment<byte> config, bool system, string addon, string defaultValue, bool required)
        {
            var field = Create(meta, typeCode, id, name);
            if (field == null) throw new Exception($"Can not create a field: unsupported field type code={typeCode}!");

            field.DefaultValue = defaultValue;
            field.System = system;
            field.Addon = addon;
            field.Required = required;
            field.ConfigFromBytes(config);
            return field;
        }

        /// <inheritdoc/>
        public BGField Create(BGMetaEntity meta, ushort typeCode, BGId id, string name)
        {
            BGField field;

            if (meta.MetaFactory != null)
            {
                field = meta.MetaFactory.CreateField(typeCode, meta, id, name);
                if (field != null) return field;
            }

            switch (typeCode)
            {
                case BGFieldArrayByte.CodeType:
                {
                    field = new BGFieldArrayByte(meta, id, name);
                    break;
                }
                case BGFieldCalcAction.CodeType:
                {
                    field = new BGFieldCalcAction(meta, id, name);
                    break;
                }
                case BGFieldCalcBool.CodeType:
                {
                    field = new BGFieldCalcBool(meta, id, name);
                    break;
                }
                case BGFieldCalcFloat.CodeType:
                {
                    field = new BGFieldCalcFloat(meta, id, name);
                    break;
                }
                case BGFieldCalcInt.CodeType:
                {
                    field = new BGFieldCalcInt(meta, id, name);
                    break;
                }
                case BGFieldCalcObject.CodeType:
                {
                    field = new BGFieldCalcObject(meta, id, name);
                    break;
                }
                case BGFieldCalcString.CodeType:
                {
                    field = new BGFieldCalcString(meta, id, name);
                    break;
                }
                case BGFieldHashtable.CodeType:
                {
                    field = new BGFieldHashtable(meta, id, name);
                    break;
                }
                case BGFieldEnum.CodeType:
                {
                    field = new BGFieldEnum(meta, id, name);
                    break;
                }
                case BGFieldEnumByte.CodeType:
                {
                    field = new BGFieldEnumByte(meta, id, name);
                    break;
                }
                case BGFieldEnumList.CodeType:
                {
                    field = new BGFieldEnumList(meta, id, name);
                    break;
                }
                case BGFieldEnumShort.CodeType:
                {
                    field = new BGFieldEnumShort(meta, id, name);
                    break;
                }
                case BGFieldListBool.CodeType:
                {
                    field = new BGFieldListBool(meta, id, name);
                    break;
                }
                case BGFieldListDouble.CodeType:
                {
                    field = new BGFieldListDouble(meta, id, name);
                    break;
                }
                case BGFieldListFloat.CodeType:
                {
                    field = new BGFieldListFloat(meta, id, name);
                    break;
                }
                case BGFieldListGuid.CodeType:
                {
                    field = new BGFieldListGuid(meta, id, name);
                    break;
                }
                case BGFieldListInt.CodeType:
                {
                    field = new BGFieldListInt(meta, id, name);
                    break;
                }
                case BGFieldListLong.CodeType:
                {
                    field = new BGFieldListLong(meta, id, name);
                    break;
                }
                case BGFieldListString.CodeType:
                {
                    field = new BGFieldListString(meta, id, name);
                    break;
                }
                case BGFieldListColor.CodeType:
                {
                    field = new BGFieldListColor(meta, id, name);
                    break;
                }
                case BGFieldListQuaternion.CodeType:
                {
                    field = new BGFieldListQuaternion(meta, id, name);
                    break;
                }
                case BGFieldListVector2.CodeType:
                {
                    field = new BGFieldListVector2(meta, id, name);
                    break;
                }
                case BGFieldListVector3.CodeType:
                {
                    field = new BGFieldListVector3(meta, id, name);
                    break;
                }
                case BGFieldListVector4.CodeType:
                {
                    field = new BGFieldListVector4(meta, id, name);
                    break;
                }
                case BGFieldBool.CodeType:
                {
                    field = new BGFieldBool(meta, id, name);
                    break;
                }
                case BGFieldByte.CodeType:
                {
                    field = new BGFieldByte(meta, id, name);
                    break;
                }
                case BGFieldDecimal.CodeType:
                {
                    field = new BGFieldDecimal(meta, id, name);
                    break;
                }
                case BGFieldDouble.CodeType:
                {
                    field = new BGFieldDouble(meta, id, name);
                    break;
                }
                case BGFieldFloat.CodeType:
                {
                    field = new BGFieldFloat(meta, id, name);
                    break;
                }
                case BGFieldGuid.CodeType:
                {
                    field = new BGFieldGuid(meta, id, name);
                    break;
                }
                case BGFieldInt.CodeType:
                {
                    field = new BGFieldInt(meta, id, name);
                    break;
                }
                case BGFieldLong.CodeType:
                {
                    field = new BGFieldLong(meta, id, name);
                    break;
                }
                case BGFieldShort.CodeType:
                {
                    field = new BGFieldShort(meta, id, name);
                    break;
                }
                case BGFieldString.CodeType:
                {
                    field = new BGFieldString(meta, id, name);
                    break;
                }
                case BGFieldText.CodeType:
                {
                    field = new BGFieldText(meta, id, name);
                    break;
                }
                case BGFieldBoolNullable.CodeType:
                {
                    field = new BGFieldBoolNullable(meta, id, name);
                    break;
                }
                case BGFieldDoubleNullable.CodeType:
                {
                    field = new BGFieldDoubleNullable(meta, id, name);
                    break;
                }
                case BGFieldFloatNullable.CodeType:
                {
                    field = new BGFieldFloatNullable(meta, id, name);
                    break;
                }
                case BGFieldGuidNullable.CodeType:
                {
                    field = new BGFieldGuidNullable(meta, id, name);
                    break;
                }
                case BGFieldIntNullable.CodeType:
                {
                    field = new BGFieldIntNullable(meta, id, name);
                    break;
                }
                case BGFieldLongNullable.CodeType:
                {
                    field = new BGFieldLongNullable(meta, id, name);
                    break;
                }
                case BGFieldManyRelationsMultiple.CodeType:
                {
                    field = new BGFieldManyRelationsMultiple(meta, id, name);
                    break;
                }
                case BGFieldManyRelationsSingle.CodeType:
                {
                    field = new BGFieldManyRelationsSingle(meta, id, name);
                    break;
                }
                case BGFieldNested.CodeType:
                {
                    field = new BGFieldNested(meta, id, name);
                    break;
                }
                case BGFieldRelationMultiple.CodeType:
                {
                    field = new BGFieldRelationMultiple(meta, id, name);
                    break;
                }
                case BGFieldRelationSingle.CodeType:
                {
                    field = new BGFieldRelationSingle(meta, id, name);
                    break;
                }
                case BGFieldEntityName.CodeType:
                {
                    field = new BGFieldEntityName(meta, id, name);
                    break;
                }
                case BGFieldId.CodeType:
                {
                    field = new BGFieldId(meta, id, name);
                    break;
                }
                case BGFieldUnityAudioClip.CodeType:
                {
                    field = new BGFieldUnityAudioClip(meta, id, name);
                    break;
                }
                case BGFieldUnityFont.CodeType:
                {
                    field = new BGFieldUnityFont(meta, id, name);
                    break;
                }
                case BGFieldUnityMaterial.CodeType:
                {
                    field = new BGFieldUnityMaterial(meta, id, name);
                    break;
                }
                case BGFieldUnityObject.CodeType:
                {
                    field = new BGFieldUnityObject(meta, id, name);
                    break;
                }
                case BGFieldUnityPrefab.CodeType:
                {
                    field = new BGFieldUnityPrefab(meta, id, name);
                    break;
                }
                case BGFieldUnityScriptableObject.CodeType:
                {
                    field = new BGFieldUnityScriptableObject(meta, id, name);
                    break;
                }
                case BGFieldUnitySprite.CodeType:
                {
                    field = new BGFieldUnitySprite(meta, id, name);
                    break;
                }
                case BGFieldUnitySpriteMultiple.CodeType:
                {
                    field = new BGFieldUnitySpriteMultiple(meta, id, name);
                    break;
                }
                case BGFieldUnityTexture.CodeType:
                {
                    field = new BGFieldUnityTexture(meta, id, name);
                    break;
                }
                case BGFieldUnityTexture2d.CodeType:
                {
                    field = new BGFieldUnityTexture2d(meta, id, name);
                    break;
                }
                case BGFieldAnimationCurve2017.CodeType:
                {
                    field = new BGFieldAnimationCurve2017(meta, id, name);
                    break;
                }
                case BGFieldBounds.CodeType:
                {
                    field = new BGFieldBounds(meta, id, name);
                    break;
                }
                case BGFieldColor.CodeType:
                {
                    field = new BGFieldColor(meta, id, name);
                    break;
                }
                case BGFieldGradient.CodeType:
                {
                    field = new BGFieldGradient(meta, id, name);
                    break;
                }
                case BGFieldKeyCode.CodeType:
                {
                    field = new BGFieldKeyCode(meta, id, name);
                    break;
                }
                case BGFieldQuaternion.CodeType:
                {
                    field = new BGFieldQuaternion(meta, id, name);
                    break;
                }
                case BGFieldRay.CodeType:
                {
                    field = new BGFieldRay(meta, id, name);
                    break;
                }
                case BGFieldRay2d.CodeType:
                {
                    field = new BGFieldRay2d(meta, id, name);
                    break;
                }
                case BGFieldRect.CodeType:
                {
                    field = new BGFieldRect(meta, id, name);
                    break;
                }
                case BGFieldVector2.CodeType:
                {
                    field = new BGFieldVector2(meta, id, name);
                    break;
                }
                case BGFieldVector3.CodeType:
                {
                    field = new BGFieldVector3(meta, id, name);
                    break;
                }
                case BGFieldVector4.CodeType:
                {
                    field = new BGFieldVector4(meta, id, name);
                    break;
                }
                case BGFieldColorNullable.CodeType:
                {
                    field = new BGFieldColorNullable(meta, id, name);
                    break;
                }
                case BGFieldQuaternionNullable.CodeType:
                {
                    field = new BGFieldQuaternionNullable(meta, id, name);
                    break;
                }
                case BGFieldVector2Nullable.CodeType:
                {
                    field = new BGFieldVector2Nullable(meta, id, name);
                    break;
                }
                case BGFieldVector3Nullable.CodeType:
                {
                    field = new BGFieldVector3Nullable(meta, id, name);
                    break;
                }
                case BGFieldVector4Nullable.CodeType:
                {
                    field = new BGFieldVector4Nullable(meta, id, name);
                    break;
                }
                case BGFieldReferenceToEntityGo.CodeType:
                {
                    field = new BGFieldReferenceToEntityGo(meta, id, name);
                    break;
                }
                case BGFieldReferenceToEntityGoList.CodeType:
                {
                    field = new BGFieldReferenceToEntityGoList(meta, id, name);
                    break;
                }
                case BGFieldReferenceToUnityObject.CodeType:
                {
                    field = new BGFieldReferenceToUnityObject(meta, id, name);
                    break;
                }
                case BGFieldReferenceToUnityObjectList.CodeType:
                {
                    field = new BGFieldReferenceToUnityObjectList(meta, id, name);
                    break;
                }
                case BGFieldCalcList.CodeType:
                {
                    field = new BGFieldCalcList(meta, id, name);
                    break;
                }
                case BGFieldViewRelationSingle.CodeType:
                {
                    field = new BGFieldViewRelationSingle(meta, id, name);
                    break;
                }
                case BGFieldViewRelationMultiple.CodeType:
                {
                    field = new BGFieldViewRelationMultiple(meta, id, name);
                    break;
                }
                case BGFieldReferenceListMV.CodeType:
                {
                    field = new BGFieldReferenceListMV(meta, id, name);
                    break;
                }
                case BGFieldCodedBool.CodeType:
                {
                    field = new BGFieldCodedBool(meta, id, name);
                    break;
                }
                case BGFieldCodedFloat.CodeType:
                {
                    field = new BGFieldCodedFloat(meta, id, name);
                    break;
                }
                case BGFieldCodedInt.CodeType:
                {
                    field = new BGFieldCodedInt(meta, id, name);
                    break;
                }
                case BGFieldCodedString.CodeType:
                {
                    field = new BGFieldCodedString(meta, id, name);
                    break;
                }
                case BGFieldCodedObject.CodeType:
                {
                    field = new BGFieldCodedObject(meta, id, name);
                    break;
                }
                case BGFieldByteNullable.CodeType:
                {
                    field = new BGFieldByteNullable(meta, id, name);
                    break;
                }
                case BGFieldShortNullable.CodeType:
                {
                    field = new BGFieldShortNullable(meta, id, name);
                    break;
                }

                case BGFieldAnimationCurve2020.CodeType:
                {
                    field = new BGFieldAnimationCurve2020(meta, id, name);
                    break;
                }
                case BGFieldMetaReference.CodeType:
                {
                    field = new BGFieldMetaReference(meta, id, name);
                    break;
                }
                case BGFieldUnityObjectList.CodeType:
                {
                    field = new BGFieldUnityObjectList(meta, id, name);
                    break;
                }
                case BGFieldCalcLong.CodeType:
                {
                    field = new BGFieldCalcLong(meta, id, name);
                    break;
                }
                case BGFieldDateTime.CodeType:
                {
                    field = new BGFieldDateTime(meta, id, name);
                    break;
                }
                case BGFieldCalcDateTime.CodeType:
                {
                    field = new BGFieldCalcDateTime(meta, id, name);
                    break;
                }
                case BGFieldBool2d.CodeType:
                {
                    field = new BGFieldBool2d(meta, id, name);
                    break;
                }
                /*
                 //no luck with this so far
                case BGFieldAdvancedText.CodeType:
                {
                    field = new BGFieldAdvancedText(meta, id, name);
                    break;
                }
                */

                //BEFORE ADDING NEW CODES- MAKE SURE THEY DO NOT COLLIDE WITH LOCALIZATION CODES!!!!! (80-95)
                default:
                {
                    field = BGLocalizationUglyHacks.LocalizationFieldFactory?.Create(meta, typeCode, id, name);
                    break;
                }
            }

            return field;
        }

        /// <summary>
        /// Custom interface, providing additional field type code to field type mapping
        /// </summary>
        public interface BGFieldTypeCodeFactoryI
        {
            /// <summary>
            /// Create database field, using provided parameters
            /// </summary>
            BGField Create(BGMetaEntity meta, ushort typeCode, BGId id, string name);
        }
    }
}