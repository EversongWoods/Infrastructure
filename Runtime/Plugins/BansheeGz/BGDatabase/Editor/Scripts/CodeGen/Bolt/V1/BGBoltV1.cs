/*
<copyright file="BGBoltV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBoltV1 : BGCodeGenClass
    {
        public const string IndexFieldName = "_Index";
        public const string IdFieldName = "_Id";
        public const string NameFieldName = "_Name";

        public const string ControlIn = "_in";
        public const string ControlOut = "_out";
        public const string EnterMethodName = "Enter";

        protected static readonly Dictionary<Type, Type> fieldType2Processor = new Dictionary<Type, Type>()
        {
            { typeof(BGFieldRelationSingle), typeof(FieldProcessorRelationSingle) },
            { typeof(BGFieldRelationMultiple), typeof(FieldProcessorRelationMultiple) },
            { typeof(BGFieldNested), typeof(FieldProcessorRelationNested) },
            { typeof(BGFieldEnum), typeof(FieldProcessorEnum) },
            { typeof(BGFieldEnumByte), typeof(FieldProcessorEnum) },
            { typeof(BGFieldEnumShort), typeof(FieldProcessorEnum) },
            { typeof(BGFieldEnumList), typeof(FieldProcessorEnumList) },
            { typeof(BGFieldUnityObject), typeof(FieldProcessorUnityObject) },
            { typeof(BGFieldViewRelationSingle), typeof(FieldProcessor) },
            { typeof(BGFieldViewRelationMultiple), typeof(FieldProcessor) },
        };


        protected readonly BuildContext context;


        public BuildContext Context => context;

        public virtual Action<BGCodeGenBuilder.BuilderI> EnterMethod => null;

        public bool RequireControls => EnterMethod != null;


        protected BGBoltV1(BuildContext context)
        {
            this.context = context;

            IsPartial = true;
            Extends = "Unit";

            Add(new BGCodeGenClass.Attribute("UnitCategory", '\"' + context.Category + '\"'));

            if (RequireControls)
            {
                AddNonSerializableProperty(ControlIn, "ControlInput");
                AddNonSerializableProperty(ControlOut, "ControlOutput");
            }

            Add(new BGCodeGenClass.Method("Definition", "void", DefinitionMethod)
            {
                IsOverride = true,
                AccessLevel = BGCodeGenClass.AccessLevel.Protected
            });

            if (RequireControls)
            {
                var method = AddFlowMethod("Enter", "ControlOutput", b =>
                {
                    EnterMethod(b);
                    b.AppendLine("return $;", ControlOut);
                });
                method.AccessLevel = BGCodeGenClass.AccessLevel.Package;
            }
        }


        public void DefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            if (RequireControls)
            {
                b.AppendLine("$ = ControlInput(\"$\", $);", ControlIn, ControlIn, EnterMethodName);
                b.AppendLine("$ = ControlOutput(\"$\");", ControlOut, ControlOut);
                Succession(b, ControlIn, ControlOut);
            }

            DefinitionMethodInternal(b);
        }


        public BGCodeGenClass.Property AddNonSerializableProperty(string name, string type)
        {
            var property = new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = name,
                Type = type,
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("DoNotSerialize")
                })
            };
            this.Add(property);
            return property;
        }

        public void AddInput(string name) => AddNonSerializableProperty(name, "ValueInput");

        public void AddOutput(string name) => AddNonSerializableProperty(name, "ValueOutput");

        protected void ForEachField(List<BGField> fields, Action<FieldProcessor> action, Func<BGField, string> nameProvider, bool forSet = false)
        {
            fields.ForEach(field =>
            {
                if (forSet && field.ReadonlyFinal) return;
                FieldProcessor processor;
                if (fieldType2Processor.TryGetValue(BGReplacementUtils.GetFieldType(field), out var processorType))
                {
                    processor = Activator.CreateInstance(processorType) as FieldProcessor;
                    if (forSet && processor.DoNoSupportSetter) return;
                }
                else
                {
                    if (forSet && !field.StoredValueIsTheSameAsValueType) return;
                    processor = new FieldProcessor();
                }

                processor.BoltClass = this;
                processor.Field = field;
                processor.FieldName = nameProvider(field);
                action(processor);
            });
        }

        //======================================== Static

        public static void NewInput(BGCodeGenBuilder.BuilderI builder, string name, string type, string defaultValue = null)
        {
            if (string.IsNullOrEmpty(defaultValue)) builder.AppendLine("$ = ValueInput<$>(\"$\");", name, type, name);
            else builder.AppendLine("$ = ValueInput<$>(\"$\", $);", name, type, name, defaultValue);
        }

        public static void NewOutput(BGCodeGenBuilder.BuilderI builder, string name, string type, string methodName) =>
            builder.AppendLine("$ = ValueOutput<$>(\"$\", $);", name, type, name, methodName);

        protected static void NewOutputWithRequirement(BGCodeGenBuilder.BuilderI b, string name, string type, string methodName, string dependsOn)
        {
            NewOutput(b, name, type, methodName);
            Requirement(b, dependsOn, name);
        }

        public BGCodeGenClass.Method AddFlowMethod(string name, string returnType, Action<BGCodeGenBuilder.BuilderI> build)
        {
            var method = new BGCodeGenClass.Method(name, returnType, build, new BGCodeGenClass.MethodArg("flow", "Flow"));
            this.Add(method);
            return method;
        }

        protected static string FlowGetValue(string type, string var) => "flow.GetValue<" + type + ">(" + var + ")";

        protected static void Assignment(BGCodeGenBuilder.BuilderI b, string arg1, string arg2) => HintMethod("Assignment", b, arg1, arg2);

        protected static void Requirement(BGCodeGenBuilder.BuilderI b, string arg1, string arg2) => HintMethod("Requirement", b, arg1, arg2);

        protected static void Succession(BGCodeGenBuilder.BuilderI b, string arg1, string arg2) => HintMethod("Succession", b, arg1, arg2);

        private static void HintMethod(string methodName, BGCodeGenBuilder.BuilderI b, string arg1, string arg2) => b.AppendLine("$($, $);", methodName, arg1, arg2);

        //======================================== Abstract
        protected abstract void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b);

        //======================================== Processors
        public class FieldProcessor
        {
            public BGBoltV1 BoltClass;
            public BGField Field;
            public string FieldName;

            public virtual bool DoNoSupportSetter => false;

            public virtual string FieldType => BGCodeGeneratorA.GetValueType(Field.ValueType);

            public virtual void NewInput(BGCodeGenBuilder.BuilderI b) => BGBoltV1.NewInput(b, FieldName, FieldType);

            public virtual void NewOutput(BGCodeGenBuilder.BuilderI b) => BGBoltV1.NewOutput(b, FieldName, FieldType, GetterMethodName());

            protected string GetterMethodName() => "__get" + FieldName;

            public virtual void AddInput() => BoltClass.AddNonSerializableProperty(FieldName, "ValueInput");

            public virtual void AddOutput() => BoltClass.AddNonSerializableProperty(FieldName, "ValueOutput");

            public void AddField(BGAddonCodeGen addonCodeGen) => BoltClass.Add(new BGExtensionClassesFieldProperty(Field, FieldName, addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            public virtual void AddGetterMethod() =>
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b => b.AppendLine("return $[GetIndex(flow)];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName)));

            public virtual void AddSetterMethod(BGCodeGenBuilder.BuilderI b) => b.AppendLine("if($.hasValidConnection) $[index]=flow.GetValue<$>($);", FieldName,
                BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldType, FieldName);
        }

        public class FieldProcessorRelationSingle : FieldProcessor
        {
            public override string FieldType => "int";

            public override void AddGetterMethod()
            {
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("var e = $[GetIndex(flow)];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName));
                    b.AppendLine("if(e==null) return -1;");
                    b.AppendLine("return e.Index;");
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("if($.hasValidConnection)", FieldName);
                using (b.Braces)
                {
                    var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);

                    b.AppendLine("var eIndex = flow.GetValue<$>($);", FieldType, FieldName);
                    b.AppendLine("if(eIndex < 0) $[index]=null;", fieldPropertyName);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var rel = (BGRelationI) $;", fieldPropertyName);
                        b.AppendLine("var relMeta = rel.RelatedMeta;");
                        b.AppendLine(
                            "if(eIndex>=relMeta.CountEntities) throw new Exception(\"Can not set relation value because the index to set (\"+eIndex+\") is greater or equal to the number of entities (\"+relMeta.CountEntities+\")!\");");
                        b.AppendLine("$[index]=relMeta.GetEntity(eIndex);", fieldPropertyName);
                    }
                }
            }
        }

        public class FieldProcessorRelationMultiple : FieldProcessor
        {
            public override string FieldType => "List<int>";

            public override void AddGetterMethod()
            {
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("var list = $[GetIndex(flow)];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName));
                    b.AppendLine("if(list==null || list.Count==0) return null;");
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var result = new List<int>();");
                        b.AppendLine("foreach(var e in list) result.Add(e.Index);");
                        b.AppendLine("return result;");
                    }
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("if($.hasValidConnection)", FieldName);
                using (b.Braces)
                {
                    var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);

                    b.AppendLine("var list = flow.GetValue<$>($);", FieldType, FieldName);
                    b.AppendLine("if(list==null || list.Count==0) $[index]=null;", fieldPropertyName);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var result = new List<BGEntity>();");
                        b.AppendLine("var rel = (BGRelationI) $;", fieldPropertyName);
                        b.AppendLine("var relMeta = rel.RelatedMeta;");
                        b.AppendLine("var count = relMeta.CountEntities;");
                        b.AppendLine("foreach(var eIndex in list)");
                        using (b.Braces)
                        {
                            b.AppendLine(
                                "if(eIndex>=count) throw new Exception(\"Can not set relation value because the index to set (\"+eIndex+\") is greater or equal to the number of entities (\"+count+\")!\");");
                            b.AppendLine("result.Add(relMeta.GetEntity(eIndex));");
                        }

                        b.AppendLine("$[index]=result;", fieldPropertyName);
                    }
                }
            }
        }

        public class FieldProcessorRelationNested : FieldProcessorRelationMultiple
        {
            public override bool DoNoSupportSetter => true;
        }

        public class FieldProcessorEnum : FieldProcessor
        {
            public override string FieldType => BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)Field).EnumType);

            public override void AddGetterMethod()
            {
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("return ($) $[GetIndex(flow)];", FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName));
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("if($.hasValidConnection) $[index] = flow.GetValue<$>($);", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldType, FieldName);
            }
        }

        public class FieldProcessorEnumList : FieldProcessor
        {
            public override string FieldType => BGCodeGeneratorA.GetListClass(EnumType);
            private string EnumType => BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumList)Field).EnumType);

            public override void AddGetterMethod()
            {
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b =>
                {
                    BGExtensionClassesFieldEnumList.BuildGetter(b, EnumType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), "GetIndex(flow)");
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("if($.hasValidConnection)", FieldName);
                using (b.Braces)
                {
                    var enumTypeName = EnumType;
                    b.AppendLine("var value = flow.GetValue<List<$>>($);", enumTypeName, FieldName);
                    BGExtensionClassesFieldEnumList.BuildSetter(b, enumTypeName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), "index");
                }
            }
        }

        public class FieldProcessorUnityObject : FieldProcessor
        {
            private bool HasCustomType => ((BGFieldUnityObject)Field).AssetType != null;

            public override bool DoNoSupportSetter => true;

            public override string FieldType
            {
                get
                {
                    var assetType = ((BGFieldUnityObject)Field).AssetType;
                    return assetType == null ? "UnityEngine.Object" : BGCodeGeneratorA.GetTypeName(assetType);
                }
            }

            public override void AddGetterMethod()
            {
                BoltClass.AddFlowMethod(GetterMethodName(), FieldType, b =>
                {
                    if (HasCustomType) b.AppendLine("return ($) $[GetIndex(flow)];", FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName));
                    else b.AppendLine("return $[GetIndex(flow)];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName));
                });
            }
        }

        public class BuildContext
        {
            public readonly string Category;

            public BuildContext(string category) => Category = category;
        }

        public interface CustomProcessorI
        {
            void Definition(BGBoltV1 bolt, BGCodeGenBuilder.BuilderI builderI);
            void Build(BGBoltV1 bolt);
        }
    }
}