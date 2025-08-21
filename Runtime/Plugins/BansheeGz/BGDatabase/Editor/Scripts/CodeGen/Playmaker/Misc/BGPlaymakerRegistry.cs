using System;
using System.Collections.Generic;
using UnityEngine;
using Object = System.Object;

namespace Origine.BGDatabase.Editor
{
    public static class BGPlaymakerRegistry
    {
        private static readonly Dictionary<Type, PlaymakerType> FieldType2PlaymakerType = new Dictionary<Type, PlaymakerType>();
        private static readonly Dictionary<Type, PlaymakerType> Type2PlaymakerType = new Dictionary<Type, PlaymakerType>();
        private static readonly Dictionary<string, CustomPlaymakerProcessor> MetaClass2Processor = new Dictionary<string, CustomPlaymakerProcessor>();


        static BGPlaymakerRegistry()
        {
            Register(new PlaymakerType("FsmInt", typeof(int)));
            Register(new PlaymakerType("FsmFloat", typeof(float)));
            Register(new PlaymakerType("FsmBool", typeof(bool)));
            Register(new PlaymakerType("FsmString", typeof(string)));
            Register(new PlaymakerType("FsmColor", typeof(Color)));
            Register(new PlaymakerType("FsmRect", typeof(Rect)));
            Register(new PlaymakerType("FsmVector2", typeof(Vector2)));
            Register(new PlaymakerType("FsmVector3", typeof(Vector3)));
            Register(new PlaymakerType("FsmQuaternion", typeof(Quaternion)));

            Register(new PlaymakerType("FsmGameObject", typeof(GameObject), true));
            Register(new PlaymakerType("FsmMaterial", typeof(Material), true));
            Register(new PlaymakerType("FsmTexture", typeof(Texture), true));

            Register(new PlaymakerType("FsmObject", typeof(AudioClip), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Font), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Texture2D), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Sprite), true, true));
            RegisterField(typeof(BGFieldUnityObject), new PlaymakerType("FsmObject", typeof(Object), true)
            {
                customPropertyProcessor = (generator, field, property) =>
                {
                    var typedField = (BGFieldUnityObject)field;
                    if (typedField.AssetType != null)
                        property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + BGCodeGeneratorA.GetTypeName(typedField.AssetType) + ")"));
                }
            });
            Register(new PlaymakerType("FsmArray", typeof(Sprite[]), true)
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);

                    b.AppendLine("var list = $[$];", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                    b.AppendLine("if (list?.Length > 0) $.Values = list;", fieldName);
                    //else $.Values = null; ??????
                },
                customPropertyProcessor = (generator, field, property) => { property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", "VariableType.Object")); }
            });
            //relations
            Register(new PlaymakerType("FsmInt", typeof(BGEntity))
            {
                SupportedFields = new List<Type> { typeof(BGFieldRelationSingle) },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);

                    b.AppendLine("var v = $.Value;", fieldName);
                    b.AppendLine("if (v == -1) $[$] = null;", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("try");
                        using (b.Braces)
                        {
                            if (generator.UseCodeGenAddonOptimizationForSetter(field))
                                b.AppendLine("entity.$ = $.GetEntity(v);", generator.addonCodeGen.GetFieldName(field.Name), 
                                    generator.addonCodeGen.GetMetaTypeWithPackage(((BGRelationI)field).RelatedMeta.Name));
                            else
                            {
                                b.AppendLine("var r = (BGRelationI) $;", metaFieldName);
                                b.AppendLine("$[$] = r.RelatedMeta.GetEntity(v);", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                            }
                        }

                        b.AppendLine("catch(Exception e)");
                        using (b.Braces)
                        {
                            b.AppendLine("Debug.Log(\"Can not set relationSingle value, see the next exception for more details\");");
                            b.AppendLine("Debug.LogException(e);");
                            // b.AppendLine("$[$] = null;", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                        }
                    }
                },
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);

                    if (generator.UseCodeGenAddonOptimization(field))
                        b.AppendLine("var e = entity.$;", generator.addonCodeGen.GetFieldName(field.Name));
                    else
                        b.AppendLine("var e = $[$];", metaFieldName, BGPlaymakerActionWithFields.VarIndex);

                    b.AppendLine("if (e != null) $.Value = e.Index;", fieldName);
                    b.AppendLine("else $.Value = -1;", fieldName);
                }
            });
            Register(new PlaymakerType("FsmArray", typeof(List<BGEntity>))
            {
                SupportedFields = new List<Type> { typeof(BGFieldRelationMultiple), typeof(BGFieldNested) },
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);

                    if (generator.UseCodeGenAddonOptimization(field))
                        b.AppendLine("var list = entity.$;", generator.addonCodeGen.GetFieldName(field.Name));
                    else
                        b.AppendLine("var list = $[$];", metaFieldName, BGPlaymakerActionWithFields.VarIndex);

                    b.AppendLine("if (list?.Count > 0)");
                    using (b.Braces)
                    {
                        b.AppendLine("$.Resize(list.Count);", fieldName);
                        b.AppendLine("for (var i = 0; i < list.Count; i++)");
                        using (b.Braces)
                        {
                            b.AppendLine("var e = list[i];");
                            b.AppendLine("$.Set(i, e.Index);", fieldName);
                        }

                        b.AppendLine("$.SaveChanges();", fieldName);
                    }

                    b.AppendLine("else $.Reset();", fieldName);
                },
                customPropertyProcessor = (generator, field, property) => { property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", "VariableType.Int")); },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    //this setter works for multiple relations
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);

                    if (generator.UseCodeGenAddonOptimizationForSetter(field)) 
                        b.AppendLine("if ($.Length == 0) entity.$ = null;", fieldName, generator.addonCodeGen.GetFieldName(field.Name));
                    else 
                        b.AppendLine("if ($.Length == 0) $[$] = null;", fieldName, metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                    
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        if (generator.UseCodeGenAddonOptimizationForSetter(field))
                            b.AppendLine("var l = new List<$>();", generator.addonCodeGen.GetMetaTypeWithPackage(((BGRelationI)field).RelatedMeta.Name));
                        else
                        {
                            b.AppendLine("var relatedMeta = ((BGRelationI) $).RelatedMeta;", metaFieldName);
                            b.AppendLine("var l = new List<BGEntity>();");
                        }
                        b.AppendLine("foreach (var v in $.Values)", fieldName);
                        using (b.Braces)
                        {
                            b.AppendLine("try");
                            using (b.Braces)
                            {
                                if (generator.UseCodeGenAddonOptimizationForSetter(field))
                                    b.AppendLine("var e = $.GetEntity((int)v);", generator.addonCodeGen.GetMetaTypeWithPackage(((BGRelationI)field).RelatedMeta.Name));
                                else
                                    b.AppendLine("var e = relatedMeta.GetEntity((int)v);", metaFieldName);

                                b.AppendLine("if(e!=null) l.Add(e);");
                            }

                            b.AppendLine("catch(Exception e)");
                            using (b.Braces)
                            {
                                b.AppendLine("Debug.Log(\"Can not set relationMultiple value, see the next exception for more details\");");
                                b.AppendLine("Debug.LogException(e);");
                            }
                        }

                        if (generator.UseCodeGenAddonOptimizationForSetter(field)) b.AppendLine("entity.$ = l;", generator.addonCodeGen.GetFieldName(field.Name));
                        else b.AppendLine("$[$] = l;", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                    }
                }
            });

            var enumType = new PlaymakerType("FsmEnum", typeof(Enum))
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    if (generator.UseCodeGenAddonOptimization(field)) b.AppendLine("$.Value = entity.$;", fieldName, generator.addonCodeGen.GetFieldName(field.Name));
                    else
                    {
                        var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);
                        b.AppendLine("$.Value = ($) $[$];", fieldName, BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)field).EnumType), metaFieldName,
                            BGPlaymakerActionWithFields.VarIndex);
                    }
                },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var enumTypeName = BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)field).EnumType);
                    if (generator.UseCodeGenAddonOptimizationForSetter(field)) b.AppendLine("entity.$ = ($) $.Value;", generator.addonCodeGen.GetFieldName(field.Name), enumTypeName, fieldName);
                    else b.AppendLine("$[$] = ($) $.Value;", BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName), BGPlaymakerActionWithFields.VarIndex, enumTypeName, fieldName);
                },

                customPropertyProcessor = (generator, field, property) =>
                {
                    var enumField = (BGFieldEnumI)field;
                    property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + BGExtensionClassesFieldEnum.GetEnumTypeName(enumField.EnumType) + ")"));
                }
            };
            RegisterField(typeof(BGFieldEnum), enumType);
            RegisterField(typeof(BGFieldEnumByte), enumType);
            RegisterField(typeof(BGFieldEnumShort), enumType);

            RegisterField(typeof(BGFieldListBool), new ListType(typeof(BGFieldListBool), typeof(bool)));
            RegisterField(typeof(BGFieldListColor), new ListType(typeof(BGFieldListColor), typeof(Color)));
            RegisterField(typeof(BGFieldListFloat), new ListType(typeof(BGFieldListFloat), typeof(float)));
            RegisterField(typeof(BGFieldListInt), new ListType(typeof(BGFieldListInt), typeof(int)));
            RegisterField(typeof(BGFieldListString), new ListType(typeof(BGFieldListString), typeof(string)));
            RegisterField(typeof(BGFieldListVector2), new ListType(typeof(BGFieldListVector2), typeof(Vector2)));
            RegisterField(typeof(BGFieldListVector3), new ListType(typeof(BGFieldListVector3), typeof(Vector3)));
            RegisterField(typeof(BGFieldCalcList), new ListType(typeof(BGFieldCalcList), typeof(object)));

            Register(new PlaymakerType("FsmObject", typeof(BGWithId), true, true));
            RegisterField(typeof(BGFieldReferenceToUnityObjectList), new ListType(typeof(BGFieldReferenceToUnityObjectList), typeof(Object)));

            BGLocalizationEditorUglyHacks.PlaymakerCustomProcessors(MetaClass2Processor);
        }

        private static void RegisterField(Type fieldType, PlaymakerType playmakerType) => FieldType2PlaymakerType.Add(fieldType, playmakerType);

        private static void Register(PlaymakerType playmakerType) => Type2PlaymakerType.Add(playmakerType.Type, playmakerType);

        public class PlaymakerType
        {
            public readonly string Name;
            public readonly Type Type;
            public readonly bool isReadonly;
            public readonly bool castIsNeeded;
            public Action<BGPlaymakerActionsGenerator, BGField, PlaymakerType, BGCodeGenBuilder.BuilderI> customGetter;
            public Action<BGPlaymakerActionsGenerator, BGField, PlaymakerType, BGCodeGenBuilder.BuilderI> customSetter;
            public Action<BGPlaymakerActionsGenerator, BGField, BGCodeGenClass.Property> customPropertyProcessor;
            public List<Type> SupportedFields;

            public PlaymakerType(string name, Type type)
            {
                Name = name;
                Type = type;
            }

            public PlaymakerType(string name, Type type, bool isReadonly) : this(name, type)
            {
                this.isReadonly = isReadonly;
            }

            public PlaymakerType(string name, Type type, bool isReadonly, bool castIsNeeded) : this(name, type, isReadonly)
            {
                this.castIsNeeded = castIsNeeded;
            }
        }

        private class ListType : PlaymakerType
        {
            public ListType(Type fieldType, Type listType) : base("FsmArray", typeof(List<>).MakeGenericType(listType))
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);
                    b.AppendLine("var _rtzxxdzzsdf_fieldValue = $[$];", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                    b.AppendLine("var _rtzxxdzzsdf_values = new object[_rtzxxdzzsdf_fieldValue == null ? 0 : _rtzxxdzzsdf_fieldValue.Count];");
                    b.AppendLine("if (_rtzxxdzzsdf_fieldValue != null)");
                    using (b.Braces)
                    {
                        b.AppendLine("for (var i = 0; i < _rtzxxdzzsdf_fieldValue.Count; i++) _rtzxxdzzsdf_values[i] = _rtzxxdzzsdf_fieldValue[i];");
                    }

                    b.AppendLine("$.Values = _rtzxxdzzsdf_values;", fieldName);
                    b.AppendLine("$.SaveChanges();", fieldName);
                };

                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = BGPlaymakerActionWithFields.GetFieldPropertyName(fieldName);
                    b.AppendLine("List<$> _rtzxxdzzsdf_values = null;", listType.FullName);
                    b.AppendLine("var _rtzxxdzzsdf_arrayValue = $.Values;", fieldName);
                    b.AppendLine("if (_rtzxxdzzsdf_arrayValue != null && _rtzxxdzzsdf_arrayValue.Length > 0)");
                    using (b.Braces)
                    {
                        b.AppendLine("_rtzxxdzzsdf_values = new List<$>(_rtzxxdzzsdf_arrayValue.Length);", listType.FullName);
                        b.AppendLine("foreach (var o in _rtzxxdzzsdf_arrayValue) _rtzxxdzzsdf_values.Add(($) o);", listType.FullName);
                    }

                    b.AppendLine("$[$] = _rtzxxdzzsdf_values;", metaFieldName, BGPlaymakerActionWithFields.VarIndex);
                };

                customPropertyProcessor = (generator, field, property) =>
                {
                    var arrayEditor = "";
                    if (fieldType == typeof(BGFieldListBool)) arrayEditor = "VariableType.Bool";
                    else if (fieldType == typeof(BGFieldListColor)) arrayEditor = "VariableType.Color";
                    else if (fieldType == typeof(BGFieldListFloat)) arrayEditor = "VariableType.Float";
                    else if (fieldType == typeof(BGFieldListInt)) arrayEditor = "VariableType.Int";
                    else if (fieldType == typeof(BGFieldListString)) arrayEditor = "VariableType.String";
                    else if (fieldType == typeof(BGFieldListVector2)) arrayEditor = "VariableType.Vector2";
                    else if (fieldType == typeof(BGFieldListVector3)) arrayEditor = "VariableType.Vector3";
                    else if (fieldType == typeof(BGFieldReferenceToUnityObjectList)) arrayEditor = "VariableType.Object";

                    if (property.Attributes.Find(attribute => string.Equals(attribute.Name, "UIHint")) == null)
                        property.Attributes.Add(new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"));
                    if (arrayEditor != "") property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", arrayEditor));
                };
            }
        }

        public static CustomPlaymakerProcessor GetCustomProcessor(BGMetaEntity meta)
        {
            MetaClass2Processor.TryGetValue(meta.GetType().FullName, out var customProcessor);
            if (customProcessor != null && !customProcessor.Supported(meta)) customProcessor = null;
            return customProcessor;
        }

        public static PlaymakerType GetPlaymakerType(BGMetaEntity meta, BGField field, Type fieldType)
        {
            if (FieldType2PlaymakerType.TryGetValue(fieldType, out var playmakerType)) return playmakerType;
            if (Type2PlaymakerType.TryGetValue(field.ValueType, out playmakerType)) return playmakerType;
            return null;
        }


        public interface CustomPlaymakerProcessor
        {
            bool Supported(BGMetaEntity meta);
            void Created(BGCodeGenClass builder);
            void OnEnterGetById(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI builder);
            void OnEnterGetByName(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI builder);
            void OnEnterGetByIndex(BGPlaymakerActionsGenerator generator, BGCodeGenBuilder.BuilderI builder);
            void Reset(BGCodeGenBuilder.BuilderI builder);
        }
    }
}