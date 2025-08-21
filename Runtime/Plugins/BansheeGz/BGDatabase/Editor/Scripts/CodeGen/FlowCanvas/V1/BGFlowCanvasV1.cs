/*
<copyright file="BGFlowCanvasV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasV1 : BGCodeGenClass
    {
        public const string IndexFieldName = "_Index";
        public const string IdFieldName = "_Id";
        public const string NameFieldName = "_Name";

        public const string ControlIn = "_in";

        public const string ControlOut = "_out";
        // public const string EnterMethodName = "Enter";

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

        protected virtual bool RegisterMethodDoNotUseExpressionBody => false;

        protected readonly BuildContext context;

        public BuildContext Context => context;

        public virtual Action<BGCodeGenBuilder.BuilderI> EnterMethod => null;

        public bool RequireControls => EnterMethod != null;


        protected BGFlowCanvasV1(BuildContext context)
        {
            this.context = context;

            IsPartial = true;
            Extends = "FlowNode";

            Add(new BGCodeGenClass.Attribute("Category", '\"' + context.Category + '\"'));

            Add(new BGCodeGenClass.Method("RegisterPorts", "void", DefinitionMethod)
            {
                IsOverride = true,
                AccessLevel = BGCodeGenClass.AccessLevel.Protected,
                DoNotUseExpressionBody = RegisterMethodDoNotUseExpressionBody,
            });
        }


        public void DefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            DefinitionMethodInternal(b);

            if (RequireControls)
            {
                b.AppendLine("var $ = AddFlowOutput(\"$\");", ControlOut, ControlOut);
                b.AppendLine("FlowHandler _enter = flow =>");
                using (b.Braces)
                {
                    EnterMethod(b);
                    CallOut(b);
                }

                b.AppendLine(";");
                b.AppendLine("var $ = AddFlowInput(\"$\", _enter);", ControlIn, ControlIn);
            }
        }

 
        public BGCodeGenClass.Property AddNonSerializableProperty(string name, string type)
        {
            var property = new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = name,
                Type = type
                /*
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("DoNotSerialize"),
                })
            */
            };
            this.Add(property);
            return property;
        }

        //======================================== Static

        public static void NewInput(BGCodeGenBuilder.BuilderI builder, string name, string type) => builder.AppendLine("var $ = AddValueInput<$>(\"$\");", name, type, name);

        public static void NewOutput(BGCodeGenBuilder.BuilderI builder, string name, string type, string methodName) => builder.AppendLine("var $ = AddValueOutput<$>(\"$\", $);", name, type, name, methodName);

        private static void HintMethod(string methodName, BGCodeGenBuilder.BuilderI b, string arg1, string arg2) => b.AppendLine("$($, $);", methodName, arg1, arg2);

        public static void CallOut(BGCodeGenBuilder.BuilderI b) => b.AppendLine("$.Call(flow);", ControlOut);


        //======================================== Abstract
        protected abstract void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b);


        //======================================== Processors
        public class FieldProcessor
        {
            public BGFlowCanvasV1 FlowCanvas;
            public BGField Field;
            public string FieldName;

            public virtual bool DoNoSupportSetter => false;

            public virtual string FieldType => BGCodeGeneratorA.GetValueType(Field.ValueType);

            /*
            public virtual void NewInput(BGCodeGenClass.BuilderI b)
            {
                BGFlowCanvasV1.NewInput(b, FieldName, FieldType);
            }
            */

            /*
            public virtual void NewOutput(BGCodeGenClass.BuilderI b)
            {
                BGFlowCanvasV1.NewOutput(b, FieldName, FieldType, GetterMethodName());
            }
            */
            public virtual void NewOutput(BGCodeGenBuilder.BuilderI b, BGFlowCanvasLocatorV1 locator) =>
                BGFlowCanvasV1.NewOutput(b, FieldName, FieldType, locator.FunctionWithKeyParameter(GetterMethodName()));

            protected string GetterMethodName() => "__get" + FieldName;

            public void AddField(BGAddonCodeGen addonCodeGen) => FlowCanvas.Add(new BGExtensionClassesFieldProperty(Field, FieldName, addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            public virtual void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("return $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                });
            }

            public virtual void AddSetterMethod(BGCodeGenBuilder.BuilderI b, bool checkConnection)
            {
                if (checkConnection) b.AppendLine("if($.isConnected) $[index]=$.value;", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldName);
                else b.AppendLine("$[index]=$.value;", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldName);
            }
        }

        public class FieldProcessorRelationSingle : FieldProcessor
        {
            public override string FieldType => "int";

            public override void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("var e = $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                    b.AppendLine("if(e==null) return -1;");
                    b.AppendLine("return e.Index;");
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b, bool checkConnection)
            {
                if (checkConnection) b.AppendLine("if($.isConnected)", FieldName);
                using (b.Braces)
                {
                    var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);

                    b.AppendLine("var _333_relatedIndex = $.value;", FieldName);
                    b.AppendLine("if(_333_relatedIndex < 0) $[index]=null;", fieldPropertyName);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var rel = (BGRelationI) $;", fieldPropertyName);
                        b.AppendLine("var relMeta = rel.RelatedMeta;");
                        b.AppendLine(
                            "if(_333_relatedIndex>=relMeta.CountEntities) throw new Exception(\"Can not set relation value because the index to set (\"+_333_relatedIndex+\") is greater or equal to the number of entities (\"+relMeta.CountEntities+\")!\");");
                        b.AppendLine("$[index]=relMeta.GetEntity(_333_relatedIndex);", fieldPropertyName);
                    }
                }
            }
        }

        public class FieldProcessorRelationMultiple : FieldProcessor
        {
            public override string FieldType => "List<int>";

            public override void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("var list = $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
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

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b, bool checkConnection)
            {
                if (checkConnection) b.AppendLine("if($.isConnected)", FieldName);
                using (b.Braces)
                {
                    var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);

                    b.AppendLine("var list = $.value;", FieldName);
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

            public override void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    b.AppendLine("return ($) $[$];", FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b, bool checkConnection)
            {
                if (checkConnection) b.AppendLine("if($.isConnected) $[index] = $.value;", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldName);
                else b.AppendLine("$[index] = $.value;", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), FieldName);
            }
        }

        public class FieldProcessorEnumList : FieldProcessor
        {
            public override string FieldType => BGCodeGeneratorA.GetListClass(EnumType);
            private string EnumType => BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumList)Field).EnumType);


            public override void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    BGExtensionClassesFieldEnumList.BuildGetter(b, EnumType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                });
            }

            public override void AddSetterMethod(BGCodeGenBuilder.BuilderI b, bool checkConnection)
            {
                if (checkConnection) b.AppendLine("if($.isConnected)", FieldName);
                using (b.Braces)
                {
                    var enumTypeName = BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumList)Field).EnumType);
                    b.AppendLine("var value = (List<$>) $.value;", enumTypeName, FieldName);
                    BGExtensionClassesFieldEnumList.BuildSetter(b, EnumType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), "index");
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

            public override void AddGetterMethod(BGFlowCanvasLocatorV1 locator)
            {
                locator.AddMethodWithKeyParameter(FlowCanvas, GetterMethodName(), FieldType, b =>
                {
                    if (HasCustomType) b.AppendLine("return ($) $[$];", FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                    else b.AppendLine("return $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), locator.KeyParameterToIndex());
                });
            }
        }

        public class BuildContext
        {
            public readonly string Category;

            public BuildContext(string category) => Category = category;
        }
    }
}