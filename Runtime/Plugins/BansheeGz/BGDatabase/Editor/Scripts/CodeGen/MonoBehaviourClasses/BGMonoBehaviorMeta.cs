/*
<copyright file="BGMonoBehaviorMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMonoBehaviorMeta : BGCodeGenClass
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        private static readonly string ReusableRelatedInListName = "_tugjbyuhfv_reusableList";

        private static readonly Dictionary<Type, BGMonoBehaviorField> FieldType2BuilderForAddon = new Dictionary<Type, BGMonoBehaviorField>();
        private static readonly Dictionary<Type, BGMonoBehaviorField> FieldType2Builder = new Dictionary<Type, BGMonoBehaviorField>();

        public static BGMonoBehaviorField GetFieldBuilderForAddon(Type type)
        {
            return Find<BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon>(type, FieldType2BuilderForAddon, (dict, a, t) =>
            {
                foreach (var fieldType in a.FieldTypes) dict[fieldType] = t;
            });
        }

        public static BGMonoBehaviorField GetFieldBuilder(Type type)
        {
            return Find<BGMonoBehaviorClassesGenerator.FieldBuilder>(type, FieldType2Builder, (dict, a, t) =>
            {
                foreach (var fieldType in a.FieldTypes) dict[fieldType] = t;
            });
            // return Find<BGMonoBehaviorClassesGenerator.FieldBuilder>(type, FieldType2Builder, (dict, a, t) => dict[a.FieldType] = t);
        }

        private static BGMonoBehaviorField Find<T>(Type type, Dictionary<Type, BGMonoBehaviorField> dict, Action<Dictionary<Type, BGMonoBehaviorField>, T, BGMonoBehaviorField> add)
            where T : System.Attribute
        {
            if (dict.Count == 0)
                BGEditorUtility.ForEachWithAttribute<T>(BGUtil.GetAllSubTypes(typeof(BGMonoBehaviorField)), (t, a) =>
                {
                    add(dict, a, BGUtil.Create<BGMonoBehaviorField>(t, false));
                });

            var builderType = BGUtil.Get(dict, type);
            return builderType == null ? new BGMonoBehaviorField() : (BGMonoBehaviorField)builderType.Clone();
        }

        //================================================================================================
        //                                              Constructor
        //================================================================================================

        public BGMonoBehaviorMeta(BGMonoBehaviorClassesGenerator generator, BGMetaEntity meta) : base(generator.GetMetaClass(meta))
        {
            Comment = meta.Comment;
            IsPartial = true;
            Extends = "BGEntityGo";
            Imports = new[] { "System", "System.Collections.Generic", "System.Threading.Tasks", "UnityEngine", "Origine" , "Origine.BGDatabase"  };
            Package = generator.Settings.Package;
            Add(new Attribute("AddComponentMenu", "\"Origine/Generated/" + ClassName + "\""));

            Add(new Property
            {
                IsOverride = true,
                ProperyName = "MetaConstraint",
                Type = "BGMetaEntity",
                Getter = b => b.AppendLine("return $;", BGExtensionClassesMeta.MetaPropertyName)
            });

            Add(BGExtensionClassesMeta.GetMetaProperty(meta));

            Add(new Property
            {
                IsStatic = true,
                ProperyName = "Events",
                Type = "Origine.BGDatabase.BGRepoEvents",
                Getter = b => b.AppendLine("return BGRepo.I.Events;")
            });

            var useAddonClasses = ((BGCodeGenMonoBehaviourModel)generator.Settings).UseAddonClasses;
            meta.ForEachField(field =>
            {
                var builder = !useAddonClasses ? GetFieldBuilder(field.GetType()) : GetFieldBuilderForAddon(field.GetType());
                builder.Init(generator, field);
                Add(builder);
            });

            /*
            meta.ForEachField(field =>
            {
                var builder = new BGMonoBehaviorFieldMeta();
                builder.Init(generator, field);
                Add(builder);
            });
            */
            meta.ForEachField(field => Add(new BGExtensionClassesFieldMeta(field, generator.GetFieldName(field))));

            meta.ForEachKey(key =>
            {
                var builder = new BGExtensionClassesKey(key);
                Add(builder);
            });
            meta.ForEachIndex(index =>
            {
                var builder = new BGExtensionClassesIndex(index);
                Add(builder);
            });

            // incoming relations
            ProcessIncomingRelations(meta, generator);

            //additional methods for addressables fields
            BGExtensionClassesMeta.AddAddressablesFieldLoaderMethods(this, meta, generator.GetFieldName, "Entity.Index", "Entity.Id");
        }

        private void ProcessIncomingRelations(BGMetaEntity meta, BGMonoBehaviorClassesGenerator generator)
        {
            if (generator.MonoSettings.UseAddonClasses) BGExtensionClassesMeta.ProcessIncomingRelations(this, meta, new BGExtensionClassesGenerator(), "Entity.Id");
            else
            {
                BGExtensionClassesMeta.ForEachIncomingRelation(meta, f =>
                {
                    var relatedMetaListClassName = BGCodeGeneratorA.GetListClass("BGEntity");
                    var fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(generator.GetFieldName(f));
                    AddImport(BGExtensionClassesMeta.GetClassAliasImport(f.Meta, generator.GetMetaClassWithPackage(f.Meta)));
                    Add(new Property
                    {
                        ProperyName = BGExtensionClassesMeta.GetPropertyNameForInboundRelation(f),
                        Type = relatedMetaListClassName,
                        IsPublic = true,
                        Getter = b => b.AppendLine("BGCodeGenUtils.GetRelatedInbound<$>($.$, Entity.Id);", 
                            typeof(BGEntity).FullName, BGExtensionClassesMeta.GetClassAlias(f.Meta), fieldPropertyName)
                    });
                });

                /*
                var reusableListAdded = false;
                BGExtensionClassesMeta.ForEachIncomingRelation(meta, f =>
                {
                    if (!reusableListAdded)
                    {
                        Add(new Property
                        {
                            Type = BGCodeGeneratorA.GetListClass("BGEntity"),
                            VariableName = ReusableRelatedInListName,
                            VariableValue = "new List<BGEntity>()",
                            IsStatic = true,
                            IsReadOnly = true
                        });
                        reusableListAdded = true;
                    }

                    string fieldPropertyName;
                    if (generator.MonoSettings.UseAddonClasses)
                    {
                        var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
                        fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(codeGenAddon.GetFieldName(f.Name));
                        var relatedMetaClassName = codeGenAddon.GetMetaTypeWithPackage(f.Meta.Name);
                        AddImport(BGExtensionClassesMeta.GetClassAliasImport(f.Meta, relatedMetaClassName));
                        Add(new Property
                        {
                            ProperyName = "Related" + f.Meta.Name + "ListUsing" + f.Name + "Relation",
                            Type = BGCodeGeneratorA.GetListClass(relatedMetaClassName),
                            IsPublic = true,
                            Getter = b =>
                            {
                                b.AppendLine("var _private_related_list = $.$.GetRelatedIn(Entity.Id, $);", BGExtensionClassesMeta.GetClassAlias(f.Meta), fieldPropertyName, ReusableRelatedInListName);
                                b.AppendLine("if (_private_related_list.Count == 0) return null;");
                                b.AppendLine("var _private_result_list = new List<$>(_private_related_list.Count);", relatedMetaClassName);
                                b.AppendLine("for (var i = 0; i < _private_related_list.Count; i++) _private_result_list.Add(($) _private_related_list[i]);", relatedMetaClassName);
                                b.AppendLine("$.Clear();", ReusableRelatedInListName);
                                b.AppendLine("return _private_result_list;");
                            }
                        });
                    }
                    else
                    {
                        fieldPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(generator.GetFieldName(f));
                        AddImport(BGExtensionClassesMeta.GetClassAliasImport(f.Meta, generator.GetMetaClassWithPackage(f.Meta)));
                        Add(new Property
                        {
                            ProperyName = "Related" + f.Meta.Name + "ListUsing" + f.Name + "Relation",
                            Type = BGCodeGeneratorA.GetListClass("BGEntity"),
                            IsPublic = true,
                            Getter = b =>
                            {
                                b.AppendLine("var _private_related_list = $.$.GetRelatedIn(Entity.Id, $);", BGExtensionClassesMeta.GetClassAlias(f.Meta), fieldPropertyName, ReusableRelatedInListName);
                                b.AppendLine("if (_private_related_list.Count == 0) return null;");
                                b.AppendLine("var _private_result_list = new List<BGEntity>(_private_related_list);");
                                b.AppendLine("$.Clear();", ReusableRelatedInListName);
                                b.AppendLine("return _private_result_list;");
                            }
                        });
                    }
                });
            */
            }
        }
    }
}