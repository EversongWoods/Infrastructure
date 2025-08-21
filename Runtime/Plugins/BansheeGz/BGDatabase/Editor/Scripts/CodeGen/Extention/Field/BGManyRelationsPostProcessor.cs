/*
<copyright file="BGManyRelationsPostProcessor.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public static class BGManyRelationsPostProcessor
    {
        public static void Process(BGExtensionClassesGenerator generator, BGCodeGenClasses builder)
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    var relation = (BGManyTablesRelationI)field;
                    var relatedMetas = relation.RelatedMetas;
                    switch (relatedMetas.Count)
                    {
                        case 0:
                            break;
                        case 1:
                        {
                            var property = GetProperty(generator, builder, field);
                            if (property == null) return;
                            var relatedMetaClass = generator.GetMetaClass(relatedMetas[0]);
                            switch (relation)
                            {
                                case BGFieldManyRelationsSingleContract single:
                                    ModifyExistingSingleProperty(generator, single, property, relatedMetaClass);
                                    break;
                                case BGFieldManyRelationsMultiple multiple:
                                    ModifyExistingMultiProperty(generator, multiple, property, relatedMetaClass);
                                    break;
                            }

                            break;
                        }
                        default:
                        {
                            var commonFieldsArray = new HashSet<Tuple<string, string>>[relatedMetas.Count];
                            for (var i = 0; i < relatedMetas.Count; i++)
                            {
                                var relatedMeta = relatedMetas[i];
                                var commonFields = commonFieldsArray[i] = new HashSet<Tuple<string, string>>();
                                ForEachField(generator, builder, relatedMeta, (name, type) => commonFields.Add(Tuple.Create(name, type)));
                            }

                            var common = commonFieldsArray[0];
                            for (var i = 1; i < commonFieldsArray.Length; i++)
                            {
                                common.IntersectWith(commonFieldsArray[i]);
                                if (common.Count == 0) break;
                            }

                            if (common.Count == 0) break;
                            var metaClass = generator.GetMetaClass(meta);
                            var codeGenInterface = new BGCodeGenInterface
                            {
                                InterfaceName = metaClass + "_Relation_" + generator.GetFieldName(field),
                                IsPartial = true,
                                Extends = new[] { "BGAbstractEntityI" }
                            };
                            foreach (var tuple in common)
                            {
                                var commonField = relatedMetas[0].GetField(tuple.Item1);
                                codeGenInterface.Add(new BGCodeGenInterface.Property(
                                        generator.GetFieldName(commonField),
                                        tuple.Item2,
                                        commonField.ReadOnly ? BGCodeGenInterface.Property.PropertyTypeEnum.GetOnly : BGCodeGenInterface.Property.PropertyTypeEnum.GetSet
                                    )
                                );
                            }

                            builder.AddInterface(codeGenInterface);
                            foreach (var relatedMeta in relatedMetas)
                            {
                                var relatedMetaClass = builder.GetClass(generator.GetMetaClass(relatedMeta));
                                relatedMetaClass.Extends += ", " + codeGenInterface.InterfaceName;
                            }

                            var property = GetProperty(generator, builder, field);
                            switch (relation)
                            {
                                case BGFieldManyRelationsSingleContract relationsSingle:
                                    ModifyExistingSingleProperty(generator, relationsSingle, property, codeGenInterface.InterfaceName);
                                    break;
                                case BGFieldManyRelationsMultiple multiple:
                                    ModifyExistingMultiProperty(generator, multiple, property, codeGenInterface.InterfaceName);
                                    break;
                            }

                            break;
                        }
                    }
                }, field => field is BGManyTablesRelationI && !(field is BGFieldViewRelationSingleContract || field is BGFieldViewRelationMultiple));
            });
        }

        private static void ModifyExistingSingleProperty(BGExtensionClassesGenerator generator, BGFieldManyRelationsSingleContract field, BGCodeGenClass.Property property, string type)
        {
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName((BGField)field), generator.Addon.InitializationStrategy);
            property.Type = type;
            property.Getter = b =>
            {
                b.AppendLine("return ($) $[Index];", type, fieldPropertyName);
            };
            property.Setter = b =>
            {
                b.AppendLine("$[Index] = (BGEntity) value;", fieldPropertyName);
            };
        }

        private static void ModifyExistingMultiProperty(BGExtensionClassesGenerator generator, BGFieldManyRelationsMultiple multiple, BGCodeGenClass.Property property, string type)
        {
            var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldName(generator.GetFieldName(multiple), generator.Addon.InitializationStrategy);
            property.Type = BGCodeGenClass.GenericList(type);
            property.Getter = b =>
            {
                b.Append("return ");
                BGExtensionClassesFieldRelationMultiple.ConvertToList(b, fieldPropertyName, type);
            };
            property.Setter = b => BGExtensionClassesFieldRelationMultiple.ConvertFromList(b, type, fieldPropertyName);
        }


        private static void ForEachField(BGExtensionClassesGenerator generator, BGCodeGenClasses builder, BGMetaEntity meta, Action<string, string> action)
        {
            var metaClassName = generator.GetMetaClass(meta);
            var metaClass = builder.GetClass(metaClassName);

            meta.ForEachField(field =>
            {
                var fieldName = generator.GetFieldName(field);
                var fieldProperty = metaClass.GetProperty(fieldName);

                // var fieldType = BGCodeGeneratorA.GetValueType(field.ValueType);
                var fieldType = fieldProperty.Type;

                action(field.Name, fieldType);
            }, relatedField => !(relatedField is BGFieldEntityName));
        }

        private static BGCodeGenClass.Property GetProperty(BGExtensionClassesGenerator generator, BGCodeGenClasses builder, BGField field)
        {
            var metaClass = builder.GetClass(generator.GetMetaClass(field.Meta));
            var fieldProperty = metaClass?.GetProperty(generator.GetFieldName(field));
            return fieldProperty;
        }
    }
}