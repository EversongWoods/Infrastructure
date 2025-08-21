/*
<copyright file="BGMonoBehaviorMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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

        private static readonly List<Tuple<Type, BGMonoBehaviorField>> FieldType2BuilderForAddon = new List<Tuple<Type, BGMonoBehaviorField>>();
        private static readonly List<Tuple<Type, BGMonoBehaviorField>> FieldType2Builder = new List<Tuple<Type, BGMonoBehaviorField>>();

        public static BGMonoBehaviorField GetFieldBuilderForAddon(BGField field)
        {
            var type = BGReplacementUtils.GetFieldType(field);
            return Find<BGMonoBehaviorClassesGenerator.FieldBuilderForExtensionAddon>(type, FieldType2BuilderForAddon, (list, a, t) =>
            {
                foreach (var fieldType in a.FieldTypes) list.Add(Tuple.Create(fieldType, t));
            });
        }

        public static BGMonoBehaviorField GetFieldBuilder(BGField field)
        {
            var type = BGReplacementUtils.GetFieldType(field);
            return Find<BGMonoBehaviorClassesGenerator.FieldBuilder>(type, FieldType2Builder, (list, a, t) =>
            {
                foreach (var fieldType in a.FieldTypes) list.Add(Tuple.Create(fieldType, t));
            });
            // return Find<BGMonoBehaviorClassesGenerator.FieldBuilder>(type, FieldType2Builder, (dict, a, t) => dict[a.FieldType] = t);
        }

        private static BGMonoBehaviorField Find<T>(Type type, List<Tuple<Type, BGMonoBehaviorField>> list, Action<List<Tuple<Type, BGMonoBehaviorField>>, T, BGMonoBehaviorField> add)
            where T : System.Attribute
        {
            if (list.Count == 0)
                BGEditorUtility.ForEachWithAttribute<T>(BGUtil.GetAllSubTypes(typeof(BGMonoBehaviorField)), (t, a) =>
                {
                    add(list, a, BGUtil.Create<BGMonoBehaviorField>(t, false));
                });

            var builderType = list.Find(tuple => tuple.Item1.IsAssignableFrom(type));
            return builderType == null ? new BGMonoBehaviorField() : (BGMonoBehaviorField)builderType.Item2.Clone();
        }

        //================================================================================================
        //                                              Constructor
        //================================================================================================

        public BGMonoBehaviorMeta(BGMonoBehaviorClassesGenerator generator, BGMetaEntity meta, BGAddonCodeGen addon) : base(generator.GetMetaClass(meta))
        {
            Comment = meta.Comment;
            IsPartial = true;
            Extends = "BGEntityGo";
            Imports = new[] { "System", "System.Collections.Generic", "UnityEngine", "Origine.BGDatabase" };
            Package = generator.Settings.Package;
            Add(new Attribute("AddComponentMenu", "\"Origine/Generated/" + ClassName + "\""));

            Add(new Property
            {
                IsOverride = true,
                ProperyName = "MetaConstraint",
                Type = "BGMetaEntity",
                Getter = b => b.AppendLine("return $;", BGExtensionClassesMeta.MetaPropertyName)
            });

            Add(new BGExtensionClassesMetaProperty(meta, addon, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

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
                var builder = !useAddonClasses ? GetFieldBuilder(field) : GetFieldBuilderForAddon(field);
                builder.Init(generator, field, true);
                Add(builder);
            });

            meta.ForEachField(field => Add(new BGExtensionClassesFieldProperty(field, generator.GetFieldName(field), addon, BGAddonCodeGen.InitializationStrategyEnum.OnDemand)));

            meta.ForEachKey(key =>
            {
                var builder = new BGExtensionClassesKey(key, BGAddonCodeGen.InitializationStrategyEnum.OnDemand);
                Add(builder);
            });
            meta.ForEachIndex(index =>
            {
                var builder = new BGExtensionClassesIndex(index, BGAddonCodeGen.InitializationStrategyEnum.OnDemand);
                Add(builder);
            });

            // incoming relations
            ProcessIncomingRelations(meta, generator);

            //additional methods for addressables fields
            BGExtensionClassesMeta.AddAddressablesFieldLoaderMethods(this, meta, generator.GetFieldName, "Entity.Index", "Entity.Id");
        }

        private void ProcessIncomingRelations(BGMetaEntity meta, BGMonoBehaviorClassesGenerator generator)
        {
            if (generator.MonoSettings.UseAddonClasses) BGExtensionClassesMeta.ProcessIncomingRelations(this, meta, 
                new BGExtensionClassesGenerator(), meta.Repo.Addons.Get<BGAddonCodeGen>(),"Entity.Id");
            else
            {
                BGExtensionClassesMeta.ForEachIncomingRelation(meta, f =>
                {
                    var relatedMetaListClassName = BGCodeGeneratorA.GetListClass("BGEntity");
                    var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(generator.GetFieldName(f));
                    // AddImport(BGExtensionClassesMeta.GetClassAliasImport(f.Meta, generator.GetMetaClassWithPackage(f.Meta)));
                    Add(new Property
                    {
                        ProperyName = BGExtensionClassesMeta.GetPropertyNameForInboundRelation(f),
                        Type = relatedMetaListClassName,
                        IsPublic = true,
                        Getter = b => b.AppendLine("BGCodeGenUtils.GetRelatedInbound<$>($.$, Entity.Id);", 
                            typeof(BGEntity).FullName, generator.GetMetaClassWithPackage(f.Meta), fieldPropertyName)
                    });
                });
            }
        }
    }
}