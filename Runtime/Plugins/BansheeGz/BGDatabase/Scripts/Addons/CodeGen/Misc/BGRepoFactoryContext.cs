using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRepoFactoryContext
    {
        private readonly BGAddonCodeGen codeGenAddon;
        internal BGRepoFactoryContext(BGAddonCodeGen codeGenAddon) => this.codeGenAddon = codeGenAddon;

        public MetaFactory CreateMetaFactory(ushort typeCode, string name)
        {
            try
            {
                var entityTypeName = codeGenAddon.GetMetaTypeWithPackage(name);
                if (string.IsNullOrEmpty(entityTypeName))
                {
                    //this is probably not possible
                    Print($"can not activate CodeGen addon generated class for {name} meta, entityTypeName is empty.");
                    return null;
                }
                var entityType = BGUtil.GetType(entityTypeName);
                if (entityType == null)
                {
                    Print($"can not activate CodeGen addon generated class for {name} meta, type {entityTypeName} can not be loaded.");
                    return null;
                }

                if (!typeof(BGEntity).IsAssignableFrom(entityType))
                {
                    Print($"BGDatabase WARNING: can not activate CodeGen addon generated class for {name} meta, type {entityTypeName} can not be casted to {typeof(BGEntity).FullName} type");
                    return null;
                }
                var factoryTypeName = codeGenAddon.GetEntityFactoryTypeWithPackage(name);
                var factoryType = BGUtil.GetType(factoryTypeName, true);
                if (factoryType == null)
                {
                    Print($"BGDatabase WARNING: can not activate CodeGen addon generated class for {name} meta, factory type {factoryTypeName} can not be loaded");
                    return null;
                }
                var factory = Activator.CreateInstance(factoryType) as BGEntity.EntityFactory;
                if (factory == null)
                {
                    Print($"BGDatabase WARNING: can not activate CodeGen addon generated class for {name} meta, factory object of type {factoryTypeName} can not be casted to {typeof(BGEntity.EntityFactory).FullName} type");
                    return null;
                }

                var result = new MetaFactory(factory, entityType);
                if (codeGenAddon.GenerateMetas && (typeCode == BGMetaRow.CodeType || typeCode == BGMetaNested.CodeType))
                {
                    var metaTypeName = codeGenAddon.GetCustomMetaTypeWithPackage(name);
                    if (!string.IsNullOrEmpty(metaTypeName))
                    {
                        var metaType = BGUtil.GetType(metaTypeName, true);
                        if (metaType != null)
                        {
                            var typeCheckPassed = false;
                            switch (typeCode)
                            {
                                case BGMetaRow.CodeType:
                                {
                                    if (typeof(BGMetaRowContract).IsAssignableFrom(metaType)) typeCheckPassed = true;
                                    break;
                                }
                                case BGMetaNested.CodeType:
                                {
                                    if (typeof(BGMetaNestedContract).IsAssignableFrom(metaType)) typeCheckPassed = true;
                                    break;
                                }
                            }

                            if (typeCheckPassed)
                            {
                                result.CreateMetaDelegate = (repo, id, metaName) => BGUtil.Create<BGMetaEntity>(metaType, true, repo, id, metaName);
                                if (codeGenAddon.IsUsingCustomStorage)
                                {
                                    result.StorageFieldNameProvider = fieldName => codeGenAddon.GetStorageFieldName(fieldName);
                                }
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception e)
            {
                Debug.LogError("BGDatabase ERROR: can not activate CodeGen addon generated class, see the error details in the next message");
                Debug.LogException(e);
                return null;
            }
        }

        private void Print(string message)
        {
            if (!codeGenAddon.PrintWarnings) return;
            Debug.Log("BGDatabase WARNING: " + message + ". You can turn off this warning at CodeGen addon settings.");
        }

        public class MetaFactory
        {
            private static readonly Dictionary<Type, ushort> Type2Code = new Dictionary<Type, ushort>();
            public readonly BGEntity.EntityFactory EntityFactory;
            public readonly Type EntityType;
            public Func<BGRepo, BGId, string, BGMetaEntity> CreateMetaDelegate;
            public Func<string, string> StorageFieldNameProvider;

            public MetaFactory(BGEntity.EntityFactory entityFactory, Type entityType)
            {
                EntityFactory = entityFactory;
                EntityType = entityType;
            }

            //can be used by json loader
            public BGField CreateField(string typeName, BGMetaEntity meta, BGId id, string name)
            {
                var type = BGUtil.GetType(typeName);
                if (type == null) return null;
                if (Type2Code.Count == 0) InitType2Code();
                if (!Type2Code.TryGetValue(type, out var code)) return null;
                return CreateField(code, meta, id, name);
            }

            private static void InitType2Code()
            {
                //primitive
                Type2Code[typeof(BGFieldBool)] = BGFieldBool.CodeType;
                Type2Code[typeof(BGFieldByte)] = BGFieldByte.CodeType;
                Type2Code[typeof(BGFieldShort)] = BGFieldShort.CodeType;
                Type2Code[typeof(BGFieldInt)] = BGFieldInt.CodeType;
                Type2Code[typeof(BGFieldLong)] = BGFieldLong.CodeType;
                Type2Code[typeof(BGFieldFloat)] = BGFieldFloat.CodeType;
                Type2Code[typeof(BGFieldDouble)] = BGFieldDouble.CodeType;
                Type2Code[typeof(BGFieldDecimal)] = BGFieldDecimal.CodeType;
                Type2Code[typeof(BGFieldDateTime)] = BGFieldDateTime.CodeType;
                
                //Unity primitive
                Type2Code[typeof(BGFieldColor)] = BGFieldColor.CodeType;
                Type2Code[typeof(BGFieldQuaternion)] = BGFieldQuaternion.CodeType;
                Type2Code[typeof(BGFieldVector2)] = BGFieldVector2.CodeType;
                Type2Code[typeof(BGFieldVector3)] = BGFieldVector3.CodeType;
                Type2Code[typeof(BGFieldVector4)] = BGFieldVector4.CodeType;
                
                //enums
                Type2Code[typeof(BGFieldEnumByte)] = BGFieldEnumByte.CodeType;
                Type2Code[typeof(BGFieldEnumShort)] = BGFieldEnumShort.CodeType;
                Type2Code[typeof(BGFieldEnum)] = BGFieldEnum.CodeType;
                
                //relations
                Type2Code[typeof(BGFieldRelationSingle)] = BGFieldRelationSingle.CodeType;
                Type2Code[typeof(BGFieldRelationMultiple)] = BGFieldRelationMultiple.CodeType;
                Type2Code[typeof(BGFieldViewRelationSingle)] = BGFieldViewRelationSingle.CodeType;
            }


            public BGField CreateField(ushort typeCode, BGMetaEntity meta, BGId id, string name)
            {
                if (CreateMetaDelegate == null || StorageFieldNameProvider == null) return null;
                var fieldTypeName = EntityType.FullName + "+" + BGAddonCodeGen.FieldClassPrefix + name;
                var fieldType = BGUtil.GetType(fieldTypeName);
                if (fieldType == null) return null;
                switch (typeCode)
                {
                    //primitive
                    case BGFieldBool.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldBoolContract), typeof(bool));
                    case BGFieldByte.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldByteContract), typeof(byte));
                    case BGFieldShort.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldShortContract), typeof(short));
                    case BGFieldInt.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldIntContract), typeof(int));
                    case BGFieldLong.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldLongContract), typeof(long));
                    case BGFieldFloat.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldFloatContract), typeof(float));
                    case BGFieldDouble.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldDoubleContract), typeof(double));
                    case BGFieldDecimal.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldDecimalContract), typeof(decimal));
                    case BGFieldDateTime.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldDateTimeContract), typeof(DateTime));
                    
                    //Unity primitive
                    case BGFieldColor.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldColorContract), typeof(Color));
                    case BGFieldQuaternion.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldQuaternionContract), typeof(Quaternion));
                    case BGFieldVector2.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldVector2Contract), typeof(Vector2));
                    case BGFieldVector3.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldVector3Contract), typeof(Vector3));
                    case BGFieldVector4.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldVector4Contract), typeof(Vector4));
                    
                    //enums
                    case BGFieldEnumByte.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldEnumByteContract), typeof(byte));
                    case BGFieldEnumShort.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldEnumShortContract), typeof(short));
                    case BGFieldEnum.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldEnumContract), typeof(int));
                    
                    //relations
                    case BGFieldRelationSingle.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldRelationSingleContract), typeof(BGId));
                    case BGFieldRelationMultiple.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldRelationMultipleContract), typeof(List<BGId>));
                    case BGFieldViewRelationSingle.CodeType: return CreateField(meta, id, name, fieldType, typeof(BGFieldViewRelationSingleContract), typeof(BGRowRef));
                }

                return null;
            }

            private BGField CreateField(BGMetaEntity meta, BGId id, string name, Type fieldType, Type targetFieldType, Type targetStorageValueType)
            {
                if (!targetFieldType.IsAssignableFrom(fieldType)) return null;
                var storageField = EntityType.GetField(StorageFieldNameProvider(name), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (storageField == null) return null;
                if (storageField.FieldType != targetStorageValueType) return null;
                return BGUtil.Create<BGField>(fieldType, true, meta, id, name);
            }
        }
    }
}