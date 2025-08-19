/*
<copyright file="BGExtensionClassesMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesMeta : BGCodeGenClass, ICloneable
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        public const string MetaPropertyName = "MetaDefault";
        public const string MetaFieldName = "_metaDefault";

        private static readonly Dictionary<Type, BGExtensionClassesField> FieldType2Builder = new Dictionary<Type, BGExtensionClassesField>();

        public static BGExtensionClassesField GetFieldBuilder(Type type, BGField field, string name, BGExtensionClassesGenerator generator)
        {
            if (FieldType2Builder.Count == 0)
                BGEditorUtility.ForEachWithAttribute<BGExtensionClassesGenerator.FieldBuilder>(BGUtil.GetAllSubTypes(typeof(BGExtensionClassesField)), (t, a) =>
                {
                    var classesField = BGUtil.Create<BGExtensionClassesField>(t, false);
                    foreach (var fieldType in a.FieldTypes) FieldType2Builder[fieldType] = classesField;
                });

            var builderType = BGUtil.Get(FieldType2Builder, type);
            var result = builderType == null
                ? new BGExtensionClassesField()
                : (BGExtensionClassesField)builderType.Clone();
            result.Init(field, name, generator);
            return result;
        }

        private static bool AddressablesUnloadingSupported = BGUtil.GetType("Origine.BGDatabase.BGAddressablesMonitor") != null;
        protected bool readonlyMode;

        //================================================================================================
        //                                              Methods
        //================================================================================================

        public BGExtensionClassesMeta() : base((string)null)
        {
        }

        public virtual void Init(BGExtensionClassesGenerator generator, BGMetaEntity meta)
        {
            readonlyMode = generator.Readonly || meta.UserDefinedReadonly;
            var metaClass = generator.GetMetaClass(meta);
            ClassName = metaClass;
            IsPartial = true;
            Extends = "BGEntity";
            Comment = meta.Comment;

            //============================== Factory
            var factoryClass = new BGCodeGenClass("Factory") { Extends = "BGEntity.EntityFactory" };
            factoryClass.Add(new Method("NewEntity", "BGEntity", b =>
            {
                b.AppendLine("return new $(meta);", metaClass);
            }, new MethodArg("meta", "BGMetaEntity")));
            factoryClass.Add(new Method("NewEntity", "BGEntity", b =>
            {
                b.AppendLine("return new $(meta, id);", metaClass);
            }, new MethodArg("meta", "BGMetaEntity"), new MethodArg("id", "BGId")));

            Add(factoryClass);

            //============================== Constructors
            Add(new Constructor
            {
                Extends = "base(" + MetaPropertyName + ")",
                AccessLevel = AccessLevel.Private
            });

            Add(new Constructor(new MethodArg("id", "BGId"))
            {
                Extends = "base(" + MetaPropertyName + ", id)",
                AccessLevel = AccessLevel.Private
            });

            Add(new Constructor(new MethodArg("meta", "BGMetaEntity"))
            {
                Extends = "base(meta)",
                AccessLevel = AccessLevel.Private
            });

            Add(new Constructor(new MethodArg("meta", "BGMetaEntity"), new MethodArg("id", "BGId"))
            {
                Extends = "base(meta, id)",
                AccessLevel = AccessLevel.Private
            });

            //============================== DefaultMeta
            Add(GetMetaProperty(meta));

            //============================== Events
            Add(new Property
            {
                IsStatic = true,
                ProperyName = "Events",
                Type = "Origine.BGDatabase.BGRepoEvents",
                Getter = b => b.AppendLine("return BGRepo.I.Events;")
            });

            //============================== FindEntity
            Add(new Method("FindEntity", metaClass,
                b => { b.AppendLine("return ($) $.FindEntity(entity => filter==null || filter(($) entity));", metaClass, MetaPropertyName, metaClass); },
                new MethodArg("filter", GenericPredicate(metaClass)))
            { isStatic = true });

            //============================== FindEntities
            /*
            var findEntitiesVarName = "_find_Entities_Result";
            Add(new Property
            {
                IsStatic = true,
                IsReadOnly = true,
                VariableValue = "new List<BGEntity>()",
                VariableName = findEntitiesVarName,
                Type = "List<BGEntity>"
            });
            */
            Add(new Method("FindEntities", GenericList(metaClass), b => b.AppendLine("BGCodeGenUtils.FindEntities($, filter, result, sort);", MetaPropertyName),
                    new MethodArg("filter", GenericPredicate(metaClass)) { DefaultValue = "null" },
                    new MethodArg("result", GenericList(metaClass)) { DefaultValue = "null" },
                    new MethodArg("sort", GenericComparison(metaClass)) { DefaultValue = "null" }
                )
            { isStatic = true }
            );
            /*
            b.AppendLine("result = result ?? new List<$>();", metaClass);
            b.AppendLine("$.Clear();", findEntitiesVarName);
            b.AppendLine("$.FindEntities(filter == null ? (Predicate<BGEntity>) null: e => filter(($) e), $, " +
                         "sort == null ? (Comparison<BGEntity>) null : (e1, e2) => sort(($) e1, ($) e2));", MetaPropertyName, metaClass, findEntitiesVarName, metaClass, metaClass);
            b.AppendLine("if ($.Count != 0)", findEntitiesVarName);
            using (b.Braces)
            {
                b.AppendLine("for (var i = 0; i < $.Count; i++) result.Add(($) $[i]);", findEntitiesVarName, metaClass, findEntitiesVarName);
                b.AppendLine("$.Clear();", findEntitiesVarName);
            }

            b.AppendLine("return result;");
        */

            //============================== ForEachEntity
            Add(new Method("ForEachEntity", null,
                    b =>
                    {
                        b.AppendLine("$.ForEachEntity(entity => action(($) entity), filter == null ? null : (Predicate<BGEntity>) (entity => filter(($) entity)), " +
                                     "sort==null?(Comparison<BGEntity>) null:(e1,e2) => sort(($)e1,($)e2));", MetaPropertyName, metaClass, metaClass, metaClass, metaClass);
                    },
                    new MethodArg("action", GenericAction(metaClass)),
                    new MethodArg("filter", GenericPredicate(metaClass)) { DefaultValue = "null" },
                    new MethodArg("sort", GenericComparison(metaClass)) { DefaultValue = "null" }
                )
            { isStatic = true }
            );

            //============================== GetEntity by id
            Add(new Method("GetEntity", metaClass,
                b => b.AppendLine("return ($) $.GetEntity(entityId);", metaClass, MetaPropertyName),
                new MethodArg("entityId", "BGId"))
            { isStatic = true });

            //============================== GetEntity by id
            Add(new Method("TryGetEntity", "bool",
                b =>
                {
                    b.AppendLine("entity = ($) $.GetEntity(entityId);", metaClass, MetaPropertyName);
                    b.AppendLine("return entity != null;");
                },
                new MethodArg("entityId", "BGId"),
                new MethodArg("entity", metaClass) { IsOut = true })
            { isStatic = true });

            //============================== GetEntity by index
            Add(new Method("GetEntity", metaClass,
                b => b.AppendLine("return ($) $[index];", metaClass, MetaPropertyName),
                new MethodArg("index", "int"))
            { isStatic = true });

            //============================== GetEntity by name
            Add(new Method("GetEntityByName", metaClass,
                b => b.AppendLine("return ($) $.GetEntity(entityName);", metaClass, MetaPropertyName),
                new MethodArg("entityName", "string"))
            { isStatic = true });


            //============================== Count Entities
            Add(new Property
            {
                IsStatic = true,
                Type = "int",
                ProperyName = "CountEntities",
                Getter = b => { b.AppendLine("return $.CountEntities;", MetaPropertyName); }
            });

            //============================== New entity
            if (!readonlyMode)
            {
                Add(new Method("NewEntity", metaClass,
                    b =>
                    {
                        b.AppendLine("return ($) $.NewEntity();", metaClass, MetaPropertyName);
                    })
                { isStatic = true });
                Add(new Method("NewEntity", metaClass,
                    b =>
                    {
                        b.AppendLine("return ($) $.NewEntity(entityId);", metaClass, MetaPropertyName);
                    }, new MethodArg("entityId", "BGId"))
                { isStatic = true });
                Add(new Method("NewEntity", metaClass,
                    b =>
                    {
                        b.AppendLine("return ($) $.NewEntity(new BGMetaEntity.NewEntityContext(entity => callback(($)entity)));", metaClass, MetaPropertyName, metaClass);
                    }, new MethodArg("callback", GenericAction(metaClass)))
                { isStatic = true });
            }


            //============================== Fields
            meta.ForEachField(field =>
            {
                var fieldBuilder = GetFieldBuilder(field.GetType(), field, generator.GetFieldName(field), generator);
                fieldBuilder.OnBuild(field, this, generator);
                Add(fieldBuilder);
            });

            meta.ForEachField(field => Add(new BGExtensionClassesFieldMeta(field, generator.GetFieldName(field))));

            //============================== Incoming relations
            ProcessIncomingRelations(this, meta, generator, "Id");

            //============================== Keys
            meta.ForEachKey(key =>
            {
                Add(new BGExtensionClassesKey(key));
                BGExtensionClassesKey.AddGetMethods(this, generator, key);
            });
            //============================== Indexes
            meta.ForEachIndex(index =>
            {
                Add(new BGExtensionClassesIndex(index));
                BGExtensionClassesIndex.AddGetMethods(this, generator, index);
            });

            //============================== Addressables loaders
            AddAddressablesFieldLoaderMethods(this, meta, generator.GetFieldName, "Index", "Id");

            //============================== Getters for entities
            if (generator.IsGeneratingPropertyForEachEntity && meta.UniqueName)
            {
                var names = new List<string>();
                var namesOriginal = new List<string>();
                var count = 0;
                meta.ForEachEntity(entity =>
                {
                    var entityName = entity.Name;
                    if (entityName == null || string.IsNullOrEmpty(entityName.Trim())) return;
                    count++;

                    entityName = Regex.Replace(entityName, @"\s+", "");
                    entityName = entityName.Replace('.', '_');


                    var existingIndex = names.IndexOf(entityName);
                    if (existingIndex != -1)
                        EntityPrefixError(meta, "Two entity produce identical c# identifier [$]. Entities names are [$] and [$]", entityName, entity.Name, namesOriginal[existingIndex]);

                    names.Add(entityName);
                    namesOriginal.Add(entity.Name);

                    var invalidChar = IsValidIdentifier(entityName);
                    if (invalidChar.HasValue)
                        EntityPrefixError(meta, "Entity name [$] is not a valid c# identifier (only letters, digits and underscores are allowed, spaces are removed). Incorrect character is [$]",
                            entity.Name, invalidChar.Value);

                    Add(new Property
                    {
                        IsStatic = true,
                        Type = metaClass,
                        ProperyName = generator.GetEntityName(entityName),
                        Getter = b => b.AppendLine("return ($) $.GetEntity(\"$\");", metaClass, MetaPropertyName, entity.Name)
                    });
                });

                if (count > 50000) EntityPrefixError(meta, "Number of entities with unique name exceed max number, $>50000 ", count);
            }
        }

        public static void ProcessIncomingRelations(BGCodeGenClass clazz, BGMetaEntity meta, BGCodeGeneratorA generator, string entityId)
        {
            ForEachIncomingRelation(meta, f =>
            {
                // var relatedMetaClassName = generator.GetMetaClass(f.Meta);
                clazz.AddImport(GetClassAliasImport(f.Meta, generator.GetMetaClassWithPackage(f.Meta)));
                var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(generator.GetFieldName(f));
                var relatedClassAlias = GetClassAlias(f.Meta);
                clazz.Add(new Property
                {
                    ProperyName = GetPropertyNameForInboundRelation(f),
                    Type = BGCodeGeneratorA.GetListClass(relatedClassAlias),
                    IsPublic = true,
                    Getter = b => b.AppendLine("BGCodeGenUtils.GetRelatedInbound<$>($.$, $);", relatedClassAlias, GetClassAlias(f.Meta), fieldPropertyName, entityId)
                });
                /*
                b.AppendLine("var _private_related_list = $.$.GetRelatedIn(Id, $);", GetClassAlias(f.Meta), fieldPropertyName, ReusableRelatedInListName);
                b.AppendLine("if (_private_related_list.Count == 0) return null;");
                b.AppendLine("var _private_result_list = new List<$>(_private_related_list.Count);", relatedMetaClassName);
                b.AppendLine("for (var i = 0; i < _private_related_list.Count; i++) _private_result_list.Add(($) _private_related_list[i]);", relatedMetaClassName);
                b.AppendLine("$.Clear();", ReusableRelatedInListName);
                b.AppendLine("return _private_result_list;");
                */

            });
        }

        public static void AddAddressablesFieldLoaderMethods(BGCodeGenClass codeGenClass, BGMetaEntity meta, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            meta.ForEachField(field => codeGenClass.Add(GetAddressablesLoadMethod(field, fieldNameProvider, indexName, idName)),
                field => field is BGAssetLoaderA.WithLoaderI loaderI && loaderI.AssetLoader is BGAssetLoaderAddressables);
            meta.ForEachField(field => codeGenClass.Add(GetAddressablesLoadMethodAsync(field, fieldNameProvider, indexName, idName)),
            field => field is BGAssetLoaderA.WithLoaderI loaderI && loaderI.AssetLoader is BGAssetLoaderAddressables);
        }


        private static Method GetAddressablesLoadMethod(BGField field, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            var fieldName = fieldNameProvider(field);
            var metaFieldName = BGExtensionClassesFieldMeta.GetFieldPropertyName(fieldName);

            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);
            var typeIsArray = field.ValueType.IsArray;
            var arrayElementType = typeIsArray ? BGCodeGeneratorA.GetValueType(field.ValueType.GetElementType()) : null;

            if (field is BGFieldUnityObject fieldUnityObject)
            {
                if (fieldUnityObject.AssetType != null) valueType = BGCodeGeneratorA.GetValueType(fieldUnityObject.AssetType);
            }

            var method = new Method("Load" + fieldName + "Async", "void", b =>
            {
                b.AppendLine("string path = null;");
                b.AppendLine("if (BGAssetsCache.Enabled)");
                using (b.Braces)
                {
                    b.AppendLine("path = $.GetStoredValue($);", metaFieldName, indexName);
                    b.AppendLine("if(string.IsNullOrEmpty(path)) return;");
                    b.AppendLine("if (BGAssetsCache.TryToGet$(path, out var asset) && asset is $ a)", typeIsArray ? "All" : "", valueType);
                    using (b.Braces)
                    {
                        b.AppendLine("completedCallback(a);");
                        b.AppendLine("return;");
                    }
                }

                b.AppendLine("var address = $.GetAddressablesAddress($);", metaFieldName, indexName);
                b.AppendLine("if(string.IsNullOrEmpty(address)) return;");
                if (typeIsArray)
                {
                    b.AppendLine("UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<IList<" + arrayElementType + ">>(address).Completed += op => {");
                    b.AppendLine("    if (op.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded) return;");
                    if (AddressablesUnloadingSupported) b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("    if (BGAssetsCache.Enabled) BGAssetsCache.AddAll(path, ($)op.Result);", valueType);
                    b.AppendLine("    completedCallback(op.Result);");
                    b.AppendLine("};");
                }
                else
                {
                    b.AppendLine("UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<" + valueType + ">(address).Completed += op => {");
                    b.AppendLine("    if (op.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded) return;");
                    if (AddressablesUnloadingSupported) b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("    if (BGAssetsCache.Enabled) BGAssetsCache.Add(path, op.Result);");
                    b.AppendLine("    completedCallback(op.Result);");
                    b.AppendLine("};");
                }
            }, new[]
            {
                new MethodArg("completedCallback", GenericAction(typeIsArray ? Generic("IList", arrayElementType) : valueType))
            });
            return method;
        }

        private static Method GetAddressablesLoadMethodAsync(BGField field, Func<BGField, string> fieldNameProvider, string indexName, string idName)
        {
            var fieldName = fieldNameProvider(field);
            var metaFieldName = BGExtensionClassesFieldMeta.GetFieldPropertyName(fieldName);

            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);
            var typeIsArray = field.ValueType.IsArray;
            var arrayElementType = typeIsArray ? BGCodeGeneratorA.GetValueType(field.ValueType.GetElementType()) : null;

            if (field is BGFieldUnityObject fieldUnityObject)
            {
                if (fieldUnityObject.AssetType != null) valueType = BGCodeGeneratorA.GetValueType(fieldUnityObject.AssetType);
            }

            var returnValue = typeIsArray ? Generic("IList", arrayElementType) : valueType;
            var method = new Method("Load" + fieldName + "Async", $"Task<{returnValue}>", b =>
            {
                b.AppendLine("string path = null;");
                b.AppendLine("if (BGAssetsCache.Enabled)");
                using (b.Braces)
                {
                    b.AppendLine("path = $.GetStoredValue($);", metaFieldName, indexName);
                    b.AppendLine("if(string.IsNullOrEmpty(path)) return null;");
                    b.AppendLine("if (BGAssetsCache.TryToGet$(path, out var asset) && asset is $ a)", typeIsArray ? "All" : "", valueType);
                    b.AppendLine("    return a;");
                }

                b.AppendLine("var address = $.GetAddressablesAddress($);", metaFieldName, indexName);
                b.AppendLine("if(string.IsNullOrEmpty(address)) return null;");
                if (typeIsArray)
                {
                    b.AppendLine("var result = await UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<IList<" + arrayElementType + ">>(address).Task;");
                    if (AddressablesUnloadingSupported) b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("if (BGAssetsCache.Enabled) BGAssetsCache.AddAll(path, ($)result);", valueType);
                    b.AppendLine("    return result;");
                }
                else
                {
                    b.AppendLine("var result = await UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<" + valueType + ">(address).Task;");
                    if (AddressablesUnloadingSupported) b.AppendLine("    if (BGAddressablesMonitor.Enabled) BGAddressablesMonitor.AssetWasLoaded($, $);", metaFieldName, idName);
                    b.AppendLine("if (BGAssetsCache.Enabled) BGAssetsCache.Add(path, result);");
                    b.AppendLine("    return result;");
                }
            });
            method.isAsync = true;
            return method;
        }

        public static void EntityPrefixError(BGMetaEntity meta, string message, params object[] args)
        {
            var error = "Error while generating getters for entities for [$] meta: " + message;
            object[] myArgs;
            if (args == null || args.Length == 0) myArgs = new[] { meta.Name };
            else
            {
                var list = new List<object>(args);
                list.Insert(0, meta.Name);
                myArgs = list.ToArray();
            }

            throw new BGException(error, myArgs);
        }

        public static char? IsValidIdentifier(string text)
        {
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (!char.IsLetterOrDigit(c) && c != '_') return c;
            }

            return null;
        }

        public static Property GetMetaProperty(BGMetaEntity meta)
        {
            return new Property
            {
                IsPublic = true,
                IsStatic = true,
                ProperyName = MetaPropertyName,
                Type = meta.GetType().FullName,
                PreBuild = b =>
                {
                    b.AppendLine("private static $ $;", meta.GetType().FullName, MetaFieldName);
                },
                Getter = b =>
                {
                    meta.Id.ToULongKeys(out var key1, out var key2);
                    b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetMeta<$>(new BGId($UL,$UL), () => $ = null));", MetaFieldName, MetaFieldName, meta.GetType().FullName, key1, key2, MetaFieldName);
                    /*
                    using (b.Braces)
                    {
                        b.AppendLine("_metaDefault = BGRepo.I.GetMeta<$>(new BGId($UL,$UL));", meta.GetType().FullName, key1, key2);
                        b.AppendLine("void __Unloaded(BGObject f)");
                        using (b.Braces)
                        {
                            b.AppendLine("if(_metaDefault != null) _metaDefault.OnUnload -= __Unloaded;");    
                            b.AppendLine("_metaDefault = null;");    
                        }
                        b.AppendLine("_metaDefault.OnUnload += __Unloaded;");
                    }
                    b.AppendLine("return _metaDefault;");
                    */
                }
            };
        }

        public virtual object Clone()
        {
            return new BGExtensionClassesMeta();
        }

        public static void ForEachIncomingRelation(BGMetaEntity meta, Action<BGField> action)
        {
            meta.Repo.ForEachMeta(m =>
            {
                m.ForEachField(action, f =>
                {
                    if (!(f is BGAbstractRelationI)) return false;
                    switch (f)
                    {
                        case BGRelationI relationI when !Equals(relationI.RelatedMeta, meta):
                            return false;
                        case BGRelationI relationI when !(f is BGFieldRelationSingle) && !(f is BGFieldRelationMultiple):
                            return false;
                        case BGRelationI relationI when f.Meta is BGMetaNested nested && Equals(nested.OwnerRelation, f):
                        case BGManyTablesRelationI manyTablesRelationI when !manyTablesRelationI.RelatedMetas.Contains(meta):
                            return false;
                        default:
                            return true;
                    }
                });
            });
        }

        public static string GetClassAliasImport(BGMetaEntity metaEntity, string metaClassNameWithPackage)
        {
            //using FF=RelationList;
            return GetClassAlias(metaEntity) + " = " + metaClassNameWithPackage;
        }

        public static string GetClassAlias(BGMetaEntity metaEntity)
        {
            return "Alias_rifegrt_" + metaEntity.Name;
        }
        public static string GetPropertyNameForInboundRelation(BGField f)
        {
            return "Related" + f.Meta.Name + "ListUsing" + f.Name + "Relation";
        }

    }
}