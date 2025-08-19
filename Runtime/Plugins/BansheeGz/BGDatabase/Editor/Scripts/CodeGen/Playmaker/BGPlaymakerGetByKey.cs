/*
<copyright file="BGPlaymakerGetByKey.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerGetByKey : BGCodeGenClass
    {
        private const string ResultVar = "_ResultIndex";
        private const string ResultListVar = "_ResultIndexes";

        //================================================================================================
        //                                              Static
        //================================================================================================

        private static readonly List<FieldProcessorA> Processors = new List<FieldProcessorA>();
        protected BGKey key;

        static BGPlaymakerGetByKey()
        {
            var types = BGUtil.GetAllSubTypes(typeof(FieldProcessorA), type => !type.IsAbstract);
            foreach (var type in types)
                try
                {
                    var instance = Activator.CreateInstance(type) as FieldProcessorA;
                    if (instance == null) throw new BGException("instance is null");
                    Processors.Add(instance);
                }
                catch (Exception e)
                {
                    Debug.Log("Can not create type instance " + e.Message);
                }
        }

        private static FieldProcessorA GetProcessor(BGField field)
        {
            return Processors.Find(processor => processor.Comply(field));
        }

        public static bool IsSupported(BGKey key)
        {
            for (var i = 0; i < key.CountFields; i++)
            {
                var field = key.GetField(i);
                var processor = GetProcessor(field);
                if (processor == null) return false;
            }

            return true;
        }

        //================================================================================================
        //                                              abstract
        //================================================================================================

        public BGPlaymakerGetByKey(BGPlaymakerActionsGenerator generator, BGKey key) : base(generator.GetMetaClass(key.Meta) + "GetByKey" + key.Name)
        {
            this.key = key;
            IsPartial = true;
            Extends = "FsmStateAction";
            generator.AddActionCategoryWithTooltip(this, "\"Fetch the first entity or list of entities  by key value\"");

            //meta & key properties 
            Add(BGExtensionClassesMeta.GetMetaProperty(key.Meta));
            Add(new BGExtensionClassesKey(key));
            BGPlaymakerActionsGenerator.AddNotFoundEvent(this);

            //field properties
            key.ForEachField(field =>
            {
                var property = GetFieldField(field);
                if (Equals(key.GetField(0), field)) property.Attributes.Add(new Attribute("RequiredField"));

                Add(property);
            });

            //result properties
            var resultIndexProperty = new Property
            {
                VariableName = ResultVar,
                Type = "FsmInt",
                IsPublic = true
            };
            resultIndexProperty.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", "\"Result entity index, -1 if not found\""));
            resultIndexProperty.Attributes.Add(new Attribute("UIHint", "UIHint.Variable"));
            Add(resultIndexProperty);

            var resultIndexesProperty = new Property
            {
                VariableName = ResultListVar,
                Type = "FsmArray",
                IsPublic = true
            };
            resultIndexesProperty.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", "\"Result entities indexes, null if not found\""));
            resultIndexesProperty.Attributes.Add(new Attribute("ArrayEditor", "VariableType.Int"));
            resultIndexesProperty.Attributes.Add(new Attribute("UIHint", "UIHint.Variable"));
            Add(resultIndexesProperty);


            //reset
            Add(new Method("Reset", "void", b =>
            {
                key.ForEachField(field => b.AppendLine("$=null;", field.Name));
                b.AppendLine("$=null;", ResultVar);
                b.AppendLine("$=null;", ResultListVar);
            }) { IsOverride = true });

            //result
            Add(new Method("SetResult", "void", b =>
            {
                b.AppendLine("if(error != null) Debug.Log(error);");
                b.AppendLine("$.Value = index;", ResultVar);
                b.AppendLine("if(index == -1) ");
                using (b.Braces)
                {
                    BGPlaymakerActionsGenerator.FireNotFoundEvent(b);
                }
            }, new[] { new MethodArg("index", "int"), new MethodArg("error", "string") { DefaultValue = "null" } }));
            Add(new Method("SetResult", "void", b =>
            {
                b.AppendLine("if(error != null) Debug.Log(error);");
                b.AppendLine("if(result==null || result.Count==0)");
                using (b.Braces)
                {
                    b.AppendLine("$.Reset();", ResultListVar);
                }

                b.AppendLine("else");
                using (b.Braces)
                {
                    b.AppendLine("var _rtzxxdzzsdf_values = new object[result.Count];");
                    b.AppendLine("for (var i = 0; i < result.Count; i++) _rtzxxdzzsdf_values[i] = result[i].Index;");
                    b.AppendLine("$.Values = _rtzxxdzzsdf_values;", ResultListVar);
                    b.AppendLine("$.SaveChanges();", ResultListVar);

                }

                b.AppendLine("if(result == null) ");
                using (b.Braces)
                {
                    BGPlaymakerActionsGenerator.FireNotFoundEvent(b);
                }
            }, new[] { new MethodArg("result", "List<BGEntity>"), new MethodArg("error", "string") { DefaultValue = "null" } }));

            //onEnter
            Add(new Method("OnEnter", "void", b =>
            {
                b.AppendLine("if(!$.IsNone || !$.IsNone)", ResultVar, ResultListVar);
                using (b.Braces)
                {
                    b.AppendLine("if(!$.IsNone)", ResultVar);
                    using (b.Braces)
                    {
                        var keyProperty = BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name);
                        var firstField = key.GetField(0);
                        b.AppendLine("if(!$.IsNone)", firstField.Name);
                        using (b.Braces)
                        {
                            b.AppendLine("BGEntity result;");
                            if (key.CountFields == 1) b.AppendLine("result = $.GetEntityByKey($.Value);", keyProperty, firstField.Name);
                            else
                            {
                                b.AppendLine("var list = new  List<object>();");
                                GetProcessor(firstField).AddToList(b, firstField, 0, key);
                                ProcessFieldKey(b, key, 1);
                                b.AppendLine("result = $.GetEntityByKey(list.ToArray());", keyProperty);
                            }

                            b.AppendLine("SetResult(result==null ? -1 : result.Index);", firstField.Name);
                        }

                        b.AppendLine("else SetResult(-1, \"Required field $ is not set!\");", firstField.Name);
                    }

                    b.AppendLine("if(!$.IsNone)", ResultListVar);
                    using (b.Braces)
                    {
                        var keyProperty = BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name);
                        var firstField = key.GetField(0);
                        b.AppendLine("if(!$.IsNone)", firstField.Name);
                        using (b.Braces)
                        {
                            b.AppendLine("List<BGEntity> result;");
                            if (key.CountFields == 1) b.AppendLine("result = $.GetEntitiesByKey($.Value);", keyProperty, firstField.Name);
                            else
                            {
                                b.AppendLine("var list = new  List<object>();");
                                GetProcessor(firstField).AddToList(b, firstField, 0, key);
                                ProcessFieldKey(b, key, 1);
                                b.AppendLine("result = $.GetEntitiesByKey(list.ToArray());", keyProperty);
                            }

                            b.AppendLine("SetResult(result);");
                        }

                        b.AppendLine("else SetResult(null, \"Required field $ is not set!\");", firstField.Name);
                    }
                }

                b.AppendLine("Finish();");
            }) { IsOverride = true });
        }


        private Property GetFieldField(BGField field)
        {
            var result = new Property
            {
                VariableName = field.Name,
                IsPublic = true
            };
            result.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", "\"Key value for [" + field.Name + "] field\""));
            // result.Attributes.Add(new Attribute("UIHint", "UIHint.Variable"));

            var processor = GetProcessor(field);
            processor.Process(result, field);

            return result;
        }

        protected static void ProcessFieldKey(BGCodeGenBuilder.BuilderI b, BGKey key, int index)
        {
            if (key.CountFields <= index) return;
            var field = key.GetField(index);
            b.AppendLine("if(!$.IsNone)", field.Name);
            using (b.Braces)
            {
                GetProcessor(field).AddToList(b, field, index, key);
                ProcessFieldKey(b, key, index + 1);
            }
        }

        //================================================================================================
        //                                              Field processors
        //================================================================================================

        private abstract class FieldProcessorA
        {
            public abstract bool Comply(BGField field);
            public abstract void Process(Property property, BGField field);

            public virtual void AddToList(BGCodeGenBuilder.BuilderI b, BGField field, int i, BGKey bgKey)
            {
                b.AppendLine("list.Add($.Value);", field.Name);
            }
        }

        private class FieldProcessorInt : FieldProcessorA
        {
            public override bool Comply(BGField field)
            {
                return field is BGFieldInt;
            }

            public override void Process(Property property, BGField field)
            {
                property.Type = "FsmInt";
            }
        }

        private class FieldProcessorEnum : FieldProcessorA
        {
            public override bool Comply(BGField field)
            {
                return field is BGFieldEnumI;
            }

            public override void Process(Property property, BGField field)
            {
                var enumField = field as BGFieldEnumI;
                property.Type = "FsmEnum";
                property.Attributes.Add(new Attribute("ObjectType", "typeof(" + BGCodeGeneratorA.GetTypeName(enumField.EnumType) + ")"));
            }
        }

        private class FieldProcessorString : FieldProcessorA
        {
            public override bool Comply(BGField field)
            {
                return field is BGFieldStringA;
            }

            public override void Process(Property property, BGField field)
            {
                property.Type = "FsmString";
            }
        }

        private class FieldProcessorBool : FieldProcessorA
        {
            public override bool Comply(BGField field)
            {
                return field is BGFieldBool;
            }

            public override void Process(Property property, BGField field)
            {
                property.Type = "FsmBool";
            }
        }

        private class FieldProcessorRelationSingle : FieldProcessorA
        {
            public override bool Comply(BGField field)
            {
                return field is BGFieldRelationSingle;
            }

            public override void Process(Property property, BGField field)
            {
                property.Type = "FsmInt";
            }

            public override void AddToList(BGCodeGenBuilder.BuilderI b, BGField field, int i, BGKey key)
            {
                b.AppendLine("var _relatedIndex=$.Value;", field.Name);
                b.AppendLine("var relation=$.GetField($) as BGFieldRelationSingle;", BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name), i);
                b.AppendLine("var relatedMeta=relation.RelatedMeta;");
                b.AppendLine("var val=_relatedIndex < 0 || _relatedIndex >= relatedMeta.CountEntities?(BGEntity)null:relatedMeta.GetEntity(_relatedIndex);");
                b.AppendLine("list.Add(val);", field.Name);
            }
        }
    }
}