/*
<copyright file="BGAddonCodeGen.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine;


namespace Origine.BGDatabase
{
    /// <summary>
    /// Code generation addon. With this addon enabled, custom classes, inherited from BGEntity will be used as tables rows.
    /// See  <a href="http://www.Origine.com/BGDatabase/Addons/CodeGeneration/">this link</a> for more details.
    /// </summary>
    [AddonDescriptor(Name = "CodeGen", ManagerType = "Origine.BGDatabase.Editor.BGAddonManagerCodeGen")]
    public partial class BGAddonCodeGen : BGAddon
    {
        /// <summary>
        /// Default class generator class
        /// </summary>
        public const string DefaultExtensionClassesGenerator = "Origine.BGDatabase.Editor.BGExtensionClassesGenerator";

        public const string RuntimeInitializerClass = "BGCodeGenRuntimeInitializer";
        public const string InitializeRuntimeMethodName = "InitializeCodeGenRuntime";
        public const string ReleaseRuntimeMethodName = "ReleaseCodeGenRuntime";
        public const string MetaClassPrefix = "MetaClass_";
        public const string FieldClassPrefix = "FieldClass_";

        public enum StorageEnum : byte
        {
            Default,
            GeneratedClassField
        }

        public enum InitializationStrategyEnum : byte
        {
            OnDemand,
            Manual,
            OnDatabaseLoad
        }

        private string generatorClass;
        private string sourceFile;
        private string classesNamePrefix;
        private string fieldsNamePrefix;
        private string package;
        private string entitiesPrefix;

        private string referenceClassPostfix;
        private string referenceListClassPostfix;

        private string fieldReferenceClassPostfix;
        private bool readOnly;

        private string editorSourceFileForReadonlyExtensions;
        private string rawPropertiesSuffix;

        private bool generateMetas;
        private StorageEnum storage;
        private string valueFieldPostfix;
        private bool cacheSingleRelationValues;
        private bool cacheManyRelationValues;
        private bool printWarnings;
        private bool separateFiles;
        private InitializationStrategyEnum initializationStrategy;
        
        //v.8
        private bool generateChecksForDeletion;

        /// <summary>
        /// C# class to be used as class generator
        /// </summary>
        public string GeneratorClass
        {
            get => generatorClass;
            set
            {
                if (string.Equals(generatorClass, value)) return;
                generatorClass = value;
                FireChange();
            }
        }

        /// <summary>
        /// c# source file to be used for generated classes
        /// </summary>
        public string SourceFile
        {
            get => sourceFile;
            set
            {
                if (string.Equals(sourceFile, value)) return;
                sourceFile = value;
                FireChange();
            }
        }

        /// <summary>
        /// Name prefix to be used to prepend to classes names
        /// </summary>
        /// <example>
        /// Class for Meta with name Table and name prefix E_ will be named E_Table  
        /// </example>
        public string ClassesNamePrefix
        {
            get => classesNamePrefix;
            set
            {
                if (string.Equals(classesNamePrefix, value)) return;
                classesNamePrefix = value;
                FireChange();
            }
        }

        /// <summary>
        /// Name prefix to be used to prepend to fields names
        /// </summary>
        /// <example>
        /// Field with name myField and name prefix f_ will be named f_myField
        /// </example>
        public string FieldsNamePrefix
        {
            get => fieldsNamePrefix;
            set
            {
                if (string.Equals(fieldsNamePrefix, value)) return;
                fieldsNamePrefix = value;
                FireChange();
            }
        }

        /// <summary>
        /// C# namespace to be used for generated classes
        /// </summary>
        public string Package
        {
            get => package;
            set
            {
                if (string.Equals(package, value)) return;
                package = value;
                FireChange();
            }
        }

        /// <summary>
        /// Generate static getters for each entity (assuming each entity has unique name)
        /// </summary>
        public string EntitiesPrefix
        {
            get => entitiesPrefix;
            set
            {
                if (entitiesPrefix == value) return;
                entitiesPrefix = value;
                FireChange();
            }
        }

        /// <summary>
        /// If assigned, C# class will be generated with supplied postfix, which will be used to reference table row 
        /// </summary>
        public string ReferenceClassPostfix
        {
            get => referenceClassPostfix;
            set
            {
                if (string.Equals(referenceClassPostfix, value)) return;
                referenceClassPostfix = value;
                FireChange();
            }
        }

        /// <summary>
        /// If assigned, C# class will be generated with supplied postfix, which will be used to reference several table rows
        /// </summary>
        public string ReferenceListClassPostfix
        {
            get => referenceListClassPostfix;
            set
            {
                if (string.Equals(referenceListClassPostfix, value)) return;
                referenceListClassPostfix = value;
                FireChange();
            }
        }

        /// <summary>
        /// If assigned, C# class will be generated with supplied postfix, which will be used to reference table field 
        /// </summary>
        public string FieldReferenceClassPostfix
        {
            get => fieldReferenceClassPostfix;
            set
            {
                if (string.Equals(fieldReferenceClassPostfix, value)) return;
                fieldReferenceClassPostfix = value;
                FireChange();
            }
        }

        /// <summary>
        /// all setter/newEntity/delete methods will be skipped to ensure database in readonly mode
        /// </summary>
        public bool ReadOnly
        {
            get => readOnly;
            set
            {
                if (readOnly == value) return;
                readOnly = value;
                FireChange();
            }
        }

        /// <summary>
        /// C# source class to be used for Editor extension methods generation (for readonly fields/metas)
        /// </summary>
        public string EditorSourceFileForReadonlyExtensions
        {
            get => editorSourceFileForReadonlyExtensions;
            set
            {
                if (string.Equals(editorSourceFileForReadonlyExtensions, value)) return;
                editorSourceFileForReadonlyExtensions = value;
                FireChange();
            }
        }

        /// <summary>
        /// should code generator generate raw properties with setters, bypassing events
        /// </summary>
        public string RawPropertiesSuffix
        {
            get => rawPropertiesSuffix;
            set
            {
                if (rawPropertiesSuffix == value) return;
                rawPropertiesSuffix = value;
                FireChange();
            }
        }

        public bool GenerateMetas
        {
            get => generateMetas;
            set
            {
                if (generateMetas == value) return;
                generateMetas = value;
                FireChange();
            }
        }

        public StorageEnum Storage
        {
            get => storage;
            set
            {
                if (storage == value) return;
                storage = value;
                FireChange();
            }
        }

        public string ValueFieldPostfix
        {
            get => valueFieldPostfix;
            set
            {
                if (valueFieldPostfix == value) return;
                valueFieldPostfix = value;
                FireChange();
            }
        }

        public bool CacheSingleRelationValues
        {
            get => cacheSingleRelationValues;
            set
            {
                if (cacheSingleRelationValues == value) return;
                cacheSingleRelationValues = value;
                FireChange();
            }
        }

        public bool CacheManyRelationValues
        {
            get => cacheManyRelationValues;
            set
            {
                if (cacheManyRelationValues == value) return;
                cacheManyRelationValues = value;
                FireChange();
            }
        }

        public bool PrintWarnings
        {
            get => printWarnings;
            set
            {
                if (printWarnings == value) return;
                printWarnings = value;
                FireChange();
            }
        }

        public bool SeparateFiles
        {
            get => separateFiles;
            set
            {
                if (separateFiles == value) return;
                separateFiles = value;
                FireChange();
            }
        }

        public InitializationStrategyEnum InitializationStrategy
        {
            get => initializationStrategy;
            set
            {
                if (initializationStrategy == value) return;
                initializationStrategy = value;
                FireChange();
            }
        }
        
        public bool GenerateChecksForDeletion
        {
            get => generateChecksForDeletion;
            set
            {
                if (generateChecksForDeletion == value) return;
                generateChecksForDeletion = value;
                FireChange();
            }
        }

        public bool IsUsingCustomStorage => generateMetas && storage != StorageEnum.Default && !string.IsNullOrEmpty(ValueFieldPostfix);

        //================================================================================================
        //                                              Config
        //================================================================================================

        /// <inheritdoc />
        public override string ConfigToString()
        {
            return JsonUtility.ToJson(new JsonConfig
            {
                GeneratorClass = generatorClass,
                SourceFile = sourceFile,
                ClassesNamePrefix = classesNamePrefix,
                FieldsNamePrefix = fieldsNamePrefix,
                Package = package,
                EntitiesPrefix = entitiesPrefix,
                ReferenceClassPostfix = referenceClassPostfix,
                ReferenceListClassPostfix = referenceListClassPostfix,
                FieldReferenceClassPostfix = fieldReferenceClassPostfix,
                ReadOnly = readOnly,
                EditorSourceFile = editorSourceFileForReadonlyExtensions,
                RawPropertiesSuffix = rawPropertiesSuffix,

                GenerateMetas = generateMetas,
                Storage = storage,
                ValueFieldPostfix = valueFieldPostfix,
                CacheSingleRelationValues = cacheSingleRelationValues,
                CacheManyRelationValues = cacheManyRelationValues,
                PrintWarnings = printWarnings,
                SeparateFiles = separateFiles,
                InitializationStrategy = initializationStrategy,
                GenerateChecksForDeletion = generateChecksForDeletion
            });
        }

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            var json = JsonUtility.FromJson<JsonConfig>(config);
            generatorClass = json.GeneratorClass;
            sourceFile = json.SourceFile;
            classesNamePrefix = json.ClassesNamePrefix;
            fieldsNamePrefix = json.FieldsNamePrefix;
            package = json.Package;
            entitiesPrefix = json.EntitiesPrefix;
            referenceClassPostfix = json.ReferenceClassPostfix;
            referenceListClassPostfix = json.ReferenceListClassPostfix;
            fieldReferenceClassPostfix = json.FieldReferenceClassPostfix;
            readOnly = json.ReadOnly;
            editorSourceFileForReadonlyExtensions = json.EditorSourceFile;
            rawPropertiesSuffix = json.RawPropertiesSuffix;

            generateMetas = json.GenerateMetas;
            storage = json.Storage;
            valueFieldPostfix = json.ValueFieldPostfix;
            cacheSingleRelationValues = json.CacheSingleRelationValues;
            cacheManyRelationValues = json.CacheManyRelationValues;
            printWarnings = json.PrintWarnings;
            separateFiles = json.SeparateFiles;
            initializationStrategy = json.InitializationStrategy;
            generateChecksForDeletion = json.GenerateChecksForDeletion;
        }

        [Serializable]
        private class JsonConfig
        {
            public string GeneratorClass;
            public string SourceFile;
            public string ClassesNamePrefix;
            public string FieldsNamePrefix;
            public string Package;
            public string EntitiesPrefix;
            public string ReferenceClassPostfix;
            public string ReferenceListClassPostfix;
            public string FieldReferenceClassPostfix;
            public bool ReadOnly;
            public string EditorSourceFile;
            public string RawPropertiesSuffix;
            public bool GenerateMetas;
            public StorageEnum Storage;
            public string ValueFieldPostfix;
            public bool CacheSingleRelationValues;
            public bool CacheManyRelationValues;
            public bool PrintWarnings;
            public bool SeparateFiles;
            public InitializationStrategyEnum InitializationStrategy;
            public bool GenerateChecksForDeletion;
        }

        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(512);

            //version
            writer.AddInt(7);

            //fields
            writer.AddString(generatorClass);
            writer.AddString(sourceFile);
            writer.AddString(classesNamePrefix);
            writer.AddString(fieldsNamePrefix);
            writer.AddString(package);
            writer.AddString(entitiesPrefix);

            //version 2
            writer.AddString(referenceClassPostfix);
            writer.AddString(referenceListClassPostfix);

            //version 3
            writer.AddString(fieldReferenceClassPostfix);

            //version 4
            writer.AddBool(readOnly);

            //version 5
            writer.AddString(editorSourceFileForReadonlyExtensions);

            //version 6
            writer.AddString(rawPropertiesSuffix);

            //version 7
            writer.AddBool(generateMetas);
            writer.AddByte((byte)storage);
            writer.AddString(valueFieldPostfix);
            writer.AddBool(cacheSingleRelationValues);
            writer.AddBool(cacheManyRelationValues);
            writer.AddBool(printWarnings);
            writer.AddBool(separateFiles);
            writer.AddByte((byte)initializationStrategy);
            
            //version 8
            // writer.AddBool(generateChecksForDeletion);

            return writer.ToArray();
        }

        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                {
                    generatorClass = reader.ReadString();
                    sourceFile = reader.ReadString();
                    classesNamePrefix = reader.ReadString();
                    fieldsNamePrefix = reader.ReadString();
                    package = reader.ReadString();
                    entitiesPrefix = reader.ReadString();
                    break;
                }
                case 2:
                {
                    generatorClass = reader.ReadString();
                    sourceFile = reader.ReadString();
                    classesNamePrefix = reader.ReadString();
                    fieldsNamePrefix = reader.ReadString();
                    package = reader.ReadString();
                    entitiesPrefix = reader.ReadString();

                    //version 2
                    referenceClassPostfix = reader.ReadString();
                    referenceListClassPostfix = reader.ReadString();
                    break;
                }
                case 3:
                {
                    generatorClass = reader.ReadString();
                    sourceFile = reader.ReadString();
                    classesNamePrefix = reader.ReadString();
                    fieldsNamePrefix = reader.ReadString();
                    package = reader.ReadString();
                    entitiesPrefix = reader.ReadString();

                    //version 2
                    referenceClassPostfix = reader.ReadString();
                    referenceListClassPostfix = reader.ReadString();

                    //version 3
                    fieldReferenceClassPostfix = reader.ReadString();
                    break;
                }
                case 4:
                case 5:
                case 6:
                case 7:
                // case 8:
                {
                    generatorClass = reader.ReadString();
                    sourceFile = reader.ReadString();
                    classesNamePrefix = reader.ReadString();
                    fieldsNamePrefix = reader.ReadString();
                    package = reader.ReadString();
                    entitiesPrefix = reader.ReadString();

                    //version 2
                    referenceClassPostfix = reader.ReadString();
                    referenceListClassPostfix = reader.ReadString();

                    //version 3
                    fieldReferenceClassPostfix = reader.ReadString();

                    //version 4
                    readOnly = reader.ReadBool();

                    //version 5
                    if (version >= 5) editorSourceFileForReadonlyExtensions = reader.ReadString();

                    //version 6
                    if (version >= 6) rawPropertiesSuffix = reader.ReadString();
                    if (version >= 7)
                    {
                        generateMetas = reader.ReadBool();
                        storage = (StorageEnum)reader.ReadByte();
                        valueFieldPostfix = reader.ReadString();
                        cacheSingleRelationValues = reader.ReadBool();
                        cacheManyRelationValues = reader.ReadBool();
                        printWarnings = reader.ReadBool();
                        separateFiles = reader.ReadBool();
                        initializationStrategy = (InitializationStrategyEnum)reader.ReadByte();
                    }

                    // if (version >= 8) generateChecksForDeletion = reader.ReadBool();

                    break;
                }

                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================

        /// <inheritdoc />
        public override BGAddon CloneTo(BGRepo repo)
        {
            return new BGAddonCodeGen
            {
                Repo = repo,
                generatorClass = generatorClass,
                sourceFile = sourceFile,
                classesNamePrefix = classesNamePrefix,
                fieldsNamePrefix = fieldsNamePrefix,
                package = package,
                entitiesPrefix = entitiesPrefix,
                referenceClassPostfix = referenceClassPostfix,
                referenceListClassPostfix = referenceListClassPostfix,
                fieldReferenceClassPostfix = fieldReferenceClassPostfix,
                readOnly = readOnly,
                editorSourceFileForReadonlyExtensions = editorSourceFileForReadonlyExtensions,
                rawPropertiesSuffix = rawPropertiesSuffix,
                generateMetas = generateMetas,
                storage = storage,
                valueFieldPostfix = valueFieldPostfix,
                cacheSingleRelationValues = cacheSingleRelationValues,
                cacheManyRelationValues = cacheManyRelationValues,
                printWarnings = printWarnings,
                separateFiles = separateFiles,
                initializationStrategy = initializationStrategy,
                generateChecksForDeletion = generateChecksForDeletion,
            };
        }

        //do not remove
        public static void ResetDefaultRuntime()
        {
            if (!BGRepo.Ok)
            {
                if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();
                if (!BGRepo.Ok) throw new Exception("Can not reset runtime, because database can not be loaded");
            }

            var addon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            if (addon == null) throw new Exception("Can not reset runtime, because the addon is null");
            if (addon.CallInitRuntime(false)) return;

            addon.Repo.ForEachMeta(meta =>
            {
                var typeName = addon.GetMetaTypeWithPackage(meta.Name);
                var type = BGUtil.GetType(typeName, true);
                if (type == null) throw new BGException("Can not reset runtime, because type $ for meta $ can not be loaded", typeName, meta.Name);

                //nullify meta field
                var metaField = type.GetField("_metaDefault", BindingFlags.Static | BindingFlags.NonPublic);
                if (metaField != null) metaField.SetValue(null, null);

                //nullify fields
                meta.ForEachField(field =>
                {
                    var fieldField = type.GetField("_ufle12jhs77_" + addon.GetFieldName(field.Name), BindingFlags.Static | BindingFlags.NonPublic);
                    if (fieldField != null) fieldField.SetValue(null, null);
                });

                //nullify keys
                meta.ForEachKey(key =>
                {
                    var keyField = type.GetField("_edeht3sdad33_" + key.Name, BindingFlags.Static | BindingFlags.NonPublic);
                    if (keyField != null) keyField.SetValue(null, null);
                });

                //nullify indexes
                meta.ForEachIndex(index =>
                {
                    var indexField = type.GetField("_edeht3sdad33_" + index.Name, BindingFlags.Static | BindingFlags.NonPublic);
                    if (indexField != null) indexField.SetValue(null, null);
                });
            });
        }

        private bool CallInitRuntime(bool printErrors)
        {
            var runtimeInitializerClass = RuntimeInitializerType;
            var initializer = BGUtil.GetType(runtimeInitializerClass);
            if (initializer == null)
            {
                if (printErrors) Debug.Log($"BGDatabase warning: Failed to initialize CodeGen addon runtime, initializer type {runtimeInitializerClass} can not be found");
                return false;
            }

            var method = initializer.GetMethod(InitializeRuntimeMethodName, BindingFlags.Static | BindingFlags.Public);
            if (method == null)
            {
                if (printErrors) Debug.Log($"BGDatabase warning: Failed to initialize CodeGen addon runtime, method {InitializeRuntimeMethodName} can not be found in type {runtimeInitializerClass}");
                return false;
            }
            try
            {
                method.Invoke(null, null);
                return true;
            }
            catch (Exception e)
            {
                Debug.Log("BGDatabase warning: Failed to initialize CodeGen addon runtime, see the following error for more details");
                Debug.LogException(e);
                return false;
            }
        }

        public override void OnMainDatabaseLoad()
        {
            base.OnMainDatabaseLoad();
            if (initializationStrategy == InitializationStrategyEnum.OnDatabaseLoad) CallInitRuntime(true);
        }
        //================================================================================================
        //                                              Helper methods
        //================================================================================================

        /// <summary>
        /// full name (including namespace) for type to use for specified meta 
        /// </summary>
        public string GetMetaTypeWithPackage(string metaName) => (string.IsNullOrEmpty(package) ? "" : package + ".") + GetMetaType(metaName);

        /// <summary>
        /// full name (including namespace) for type to use for specified meta 
        /// </summary>
        public string GetEntityFactoryTypeWithPackage(string metaName) => GetMetaTypeWithPackage(metaName) + "+Factory";

        /// <summary>
        /// full name (with prefix) for specified field  
        /// </summary>
        public string GetFieldName(string fieldName) => (fieldsNamePrefix ?? "") + fieldName;

        /// <summary>
        /// full name (with prefix) for specified meta  
        /// </summary>
        public string GetMetaType(string metaName) => (classesNamePrefix ?? "") + metaName;

        public string GetCustomMetaTypeWithPackage(string metaName) => GetMetaTypeWithPackage(metaName) + "+" + MetaClassPrefix + metaName;

        public BGRepoFactoryContext NewFactoryContext() => new BGRepoFactoryContext(this);

        public string GetStorageFieldName(string fieldName) => GetFieldName(fieldName) + valueFieldPostfix;

        public string GetNestedFieldTypeWithPackage(BGField field) => GetMetaTypeWithPackage(field.MetaName) + "." + FieldClassPrefix + field.Name;

        public string GetGeneratedMetaTypeWithPackage(BGMetaEntity meta) => GetMetaTypeWithPackage(meta.Name) + "." + MetaClassPrefix + meta.Name;

        public string RuntimeInitializerType => (string.IsNullOrEmpty(package) ? "" : package + ".") + RuntimeInitializerClass;
    }
}