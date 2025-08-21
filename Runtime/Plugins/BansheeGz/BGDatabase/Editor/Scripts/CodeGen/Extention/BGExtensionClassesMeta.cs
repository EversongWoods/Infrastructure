/*
<copyright file="BGExtensionClassesMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGExtensionClassesMeta : BGCodeGenClass, ICloneable, BGExtensionClassesForMetaObject
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        public const string MetaPropertyName = "MetaDefault";
        public const string MetaConstName = "Meta";
        public const string MetaFieldName = "_metaDefault";

        private static readonly List<Tuple<Type, BGExtensionClassesField>> FieldType2Builder = new List<Tuple<Type, BGExtensionClassesField>>();

        public static BGExtensionClassesField GetFieldBuilder(BGField field, BGExtensionClassesGenerator generator)
        {
            if (FieldType2Builder.Count == 0)
                BGEditorUtility.ForEachWithAttribute<BGExtensionClassesGenerator.FieldBuilder>(BGUtil.GetAllSubTypes(typeof(BGExtensionClassesField)), (t, a) =>
                {
                    var classesField = BGUtil.Create<BGExtensionClassesField>(t, false);
                    foreach (var fieldType in a.FieldTypes) FieldType2Builder.Add(Tuple.Create(fieldType, classesField));
                });

            var type = BGReplacementUtils.GetFieldType(field);
            var builderType = FieldType2Builder.Find(tuple => tuple.Item1.IsAssignableFrom(type));
            var result = builderType == null
                ? new BGExtensionClassesField()
                : (BGExtensionClassesField)builderType.Item2.Clone();
            result.Init(field, generator);
            return result;
        }

        protected bool readonlyMode;
        public BGId MetaObjectId { get; private set; }

        //================================================================================================
        //                                              Methods
        //================================================================================================
        public virtual void Init(BGExtensionClassesGenerator generator, BGMetaEntity meta)
        {
            MetaObjectId = meta.Id;
            readonlyMode = generator.Readonly || meta.UserDefinedReadonly;
            var metaClass = generator.GetMetaClass(meta);
            ClassName = metaClass;
            IsPartial = true;
            IsSealed = true;
            Extends = "BGEntity";
            Comment = meta.Comment;
            Add(new Attribute("Preserve"));

            //============================== Factory
            var factoryClass = new BGCodeGenClass("Factory") { Extends = "BGEntity.EntityFactory", IsSealed = true};
            factoryClass.Add(new Attribute("Preserve"));
            factoryClass.Add(new Method("NewEntity", "BGEntity", b => { b.AppendLine("return new $(meta);", metaClass); }, new MethodArg("meta", "BGMetaEntity")));
            factoryClass.Add(new Method("NewEntity", "BGEntity", b => { b.AppendLine("return new $(meta, id);", metaClass); }, new MethodArg("meta", "BGMetaEntity"),
                new MethodArg("id", "BGId")));

            Add(factoryClass);

            //============================== Names
            var namesClass = new BGCodeGenClass("__Names") { IsStatic = true };
            namesClass.Add(new Constant(MetaConstName, "string", $"\"{meta.Name}\"") { IsPublic = true });
            meta.ForEachField(field => namesClass.Add(new Constant(field.Name, "string", $"\"{field.Name}\"") { IsPublic = true }));
            meta.ForEachKey(key => namesClass.Add(new Constant(key.Name, "string", $"\"{key.Name}\"") { IsPublic = true }));
            meta.ForEachIndex(index => namesClass.Add(new Constant(index.Name, "string", $"\"{index.Name}\"") { IsPublic = true }));
            Add(namesClass);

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
            var initStrategy = generator.Addon.InitializationStrategy;
            Add(new BGExtensionClassesMetaProperty(meta, generator.Addon,initStrategy));

            //============================== Events
            Add(new Property
            {
                IsStatic = true,
                ProperyName = "Events",
                Type = "Origine.BGDatabase.BGRepoEvents",
                Getter = b => b.AppendLine("return BGRepo.I.Events;")
            });

            var useGeneratedMeta = generator.Addon.GenerateMetas && BGExtensionClassesOptimizationFactory.SupportsCustomMeta(meta);
            //============================== FindEntity
            Add(new BGExtensionClassesFindEntityMethod(initStrategy, metaClass, useGeneratedMeta));

            //============================== FindEntities
            Add(new BGExtensionClassesFindEntitiesMethod(initStrategy, metaClass, useGeneratedMeta));

            //============================== ForEachEntity
            Add(new BGExtensionClassesForEachEntityMethod(initStrategy, metaClass, useGeneratedMeta));

            //============================== GetEntity by id
            Add(new BGExtensionClassesGetEntityByIdMethod(initStrategy, metaClass, useGeneratedMeta));

            //============================== GetEntity by index
            Add(new BGExtensionClassesGetEntityByIndexMethod(initStrategy, metaClass, useGeneratedMeta));
            
            //============================== GetEntity by name
            Add(new BGExtensionClassesGetEntityByNameMethod(initStrategy, metaClass, useGeneratedMeta));

            //============================== Count Entities
            var metaPropertyName = BGExtensionClassesMetaProperty.GetMetaName(initStrategy);
            Add(new Property
            {
                IsStatic = true,
                Type = "int",
                ProperyName = "CountEntities",
                Getter = b => b.AppendLine("return $.CountEntities;", metaPropertyName)
            });

            //============================== New entity
            if (!readonlyMode)
            {
                Add(new Method("NewEntity", metaClass,
                    b => b.AppendLine("return ($) $.NewEntity();", metaClass, metaPropertyName)) { isStatic = true });
                Add(new Method("NewEntity", metaClass,
                    b => b.AppendLine("return ($) $.NewEntity(entityId);", metaClass, metaPropertyName), new MethodArg("entityId", "BGId")) { isStatic = true });
                Add(new Method("NewEntity", metaClass,
                    b => b.AppendLine("return ($) $.NewEntity(new BGMetaEntity.NewEntityContext(entity => callback(($)entity)));", metaClass, metaPropertyName, metaClass),
                    new MethodArg("callback", GenericAction(metaClass))) { isStatic = true, UseExpressionBody = true });
            }


            //============================== Fields
            meta.ForEachField(field =>
            {
                var fieldBuilder = GetFieldBuilder(field, generator);
                fieldBuilder.OnBuild(field, this, generator);
                Add(fieldBuilder);
            });

            meta.ForEachField(field => Add(new BGExtensionClassesFieldProperty(field, generator.GetFieldName(field), generator.Addon, initStrategy)));

            //============================== Incoming relations
            ProcessIncomingRelations(this, meta, generator, generator.Addon,"Id");

            //============================== Fill methods
            meta.ForEachField(field =>
            {
                switch (field)
                {
                    case BGFieldNested fieldNested:
                        Add(new BGExtensionClassesFillNestedMethod(fieldNested, generator));
                        break;
                    case BGFieldRelationMultipleI relationMultiple:
                        Add(new BGExtensionClassesFillRelationMethod(relationMultiple, generator));
                        break;
                    case BGFieldEnumList enumList:
                        Add(new BGExtensionClassesFillEnumListMethod(enumList, generator));
                        break;
                }
            });


            //============================== Keys
            meta.ForEachKey(key =>
            {
                Add(new BGExtensionClassesKey(key, initStrategy));
                BGExtensionClassesKey.AddGetMethods(this, generator, key);
            });
            //============================== Indexes
            meta.ForEachIndex(index =>
            {
                Add(new BGExtensionClassesIndex(index,  initStrategy));
                BGExtensionClassesIndex.AddGetMethods(this, generator, index);
            });

            //============================== Addressables loaders
            AddAddressablesFieldLoaderMethods(this, meta, generator.GetFieldName, "Index", "Id");

            //============================== Getters for entities
            if (generator.IsGeneratingPropertyForEachEntity && meta.UniqueName)
            {
                var name2Entity = new Dictionary<string, BGEntity>();
                var count = 0;
                BGField<string> customNameField = null;
                if (BGEditorUtility.IsMetaHasCustomNameField(meta)) customNameField = (BGField<string>)meta.GetField(BGSettingsEditor.Model.GetNameFieldId(meta.Id));
                meta.ForEachEntity(entity =>
                {
                    var entityName = customNameField == null ? entity.Name : customNameField[entity.Index];
                    if (entityName == null || string.IsNullOrEmpty(entityName.Trim())) return;

                    var fixedName = GetEntityName(entityName);
                    if (string.IsNullOrEmpty(fixedName)) return;

                    count++;

                    if (name2Entity.TryGetValue(fixedName, out var duplicate))
                        EntityPrefixError(meta, "Two entities produce identical c# identifier [$]. Entities names should be unique. Entities indexes are [$] and [$]",
                            fixedName, entity.Index, duplicate.Index);

                    name2Entity.Add(fixedName, entity);

                    Add(new Property
                    {
                        IsStatic = true,
                        Type = metaClass,
                        ProperyName = generator.GetEntityName(fixedName),
                        Getter = b =>
                        {
                            if (customNameField == null) b.AppendLine("return ($) $.GetEntity(\"$\");", metaClass, metaPropertyName, entity.Name);
                            else
                            {
                                entity.Id.ToULongKeys(out var key1, out var key2);
                                b.AppendLine("return ($) $.GetEntity(new BGId($UL, $UL));", metaClass, metaPropertyName, key1, key2);
                            }

                            ;
                        }
                    });
                });

                if (count > 50000) EntityPrefixError(meta, "Number of entities with unique name exceed max number, $>50000 ", count);
            }

            Add(new BGExtensionClassesInitializeRuntimeMethod(generator, meta));
            Add(new BGExtensionClassesReleaseRuntimeMethod(generator, meta));

            //optimization
            if (generator.Addon.GenerateMetas && BGExtensionClassesOptimizationFactory.SupportsCustomMeta(meta))
            {
                switch (meta)
                {
                    case BGMetaRowContract row:
                    {
                        Add(new BGExtensionClassesOptimizationMetaClass(generator.Addon, row));
                        break;
                    }
                    case BGMetaNestedContract nested:
                    {
                        Add(new BGExtensionClassesOptimizationMetaClass(generator.Addon, nested));
                        break;
                    }
                }
                BGExtensionClassesOptimizationFactory.Process(generator.Addon, this, meta);
            }
        }

        public static void ProcessIncomingRelations(BGCodeGenClass clazz, BGMetaEntity meta, BGCodeGeneratorA generator, BGAddonCodeGen codeGenAddon, string entityId)
        {
            ForEachIncomingRelation(meta, f =>
            {
                // var relatedMetaClassName = generator.GetMetaClass(f.Meta);
                // clazz.AddImport(GetClassAliasImport(f.Meta, generator.GetMetaClassWithPackage(f.Meta)));
                var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(generator.GetFieldName(f));
                var relatedClassAlias = codeGenAddon.GetMetaTypeWithPackage(f.Meta.Name);
                var propertyName = GetPropertyNameForInboundRelation(f);
                var listClass = BGCodeGeneratorA.GetListClass(relatedClassAlias);
                clazz.Add(new Property
                {
                    ProperyName = propertyName,
                    Type = listClass,
                    IsPublic = true,
                    Getter = b => b.AppendLine("BGCodeGenUtils.GetRelatedInbound<$>($.$, $);", relatedClassAlias, relatedClassAlias, fieldPropertyName, entityId)
                });
                clazz.Add(new Method("Fill" + propertyName, listClass,
                    b => b.AppendLine("return BGCodeGenUtils.GetRelatedInbound<$>($.$, $, $);", relatedClassAlias, relatedClassAlias, fieldPropertyName, entityId, "result"),
                    new MethodArg("result", listClass)));
            });
        }

        public static void AddAddressablesFieldLoaderMethods(BGCodeGenClass codeGenClass, BGMetaEntity meta, Func<BGField, string> fieldNameProvider,
            string indexName, string idName) => BGExtensionClassesAddressables.AddTo(codeGenClass, meta, fieldNameProvider, indexName, idName);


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

        public static string GetEntityName(string name)
        {
            // entityName = Regex.Replace(entityName, @"\s+", "");
            // entityName = entityName.Replace('.', '_');
            var result = new StringBuilder(name.Length);
            foreach (var aChar in name)
            {
                // if (char.IsWhiteSpace(aChar)) continue;
                if (aChar == '.' || aChar == '[' || aChar == ']' || aChar == '(' || aChar == ')') result.Append('_');
                else if (char.IsLetterOrDigit(aChar) || aChar == '_') result.Append(aChar);
                //all chars except the chars above are ignored
            }

            return result.ToString();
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

        public virtual object Clone() => new BGExtensionClassesMeta();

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
                        case BGRelationI relationI when !(f is BGFieldRelationSingleContract) && !(f is BGFieldRelationMultipleContract):
                            return false;
                        case BGRelationI relationI when f.Meta is BGMetaNestedContract nested && Equals(nested.OwnerRelation, f):
                        case BGManyTablesRelationI manyTablesRelationI when !manyTablesRelationI.RelatedMetas.Contains(meta):
                            return false;
                        default:
                            return true;
                    }
                });
            });
        }

        //using FF=RelationList;
        // public static string GetClassAliasImport(BGMetaEntity metaEntity, string metaClassNameWithPackage) => GetClassAlias(metaEntity) + " = " + metaClassNameWithPackage;

        // public static string GetClassAlias(BGMetaEntity metaEntity) => "Alias_rifegrt_" + metaEntity.Name;

        public static string GetPropertyNameForInboundRelation(BGField f) => "Related" + f.Meta.Name + "ListUsing" + f.Name + "Relation";
        public static string GetPropertyNameForInboundRelationFirst(BGField f) => "Related" + f.Meta.Name + "Using" + f.Name + "Relation";
    }
}