/*
<copyright file="BGBehaviorV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBehaviorV1 : BGCodeGenClass
    {
        public const string IndexFieldName = "_Index";
        public const string IndexVarName = "__index";
        public const string EntityVarName = "__e";
        public const string IdFieldName = "_Id";
        public const string NameFieldName = "_Name";
        public const string IncludePrefix = "__Include_";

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


        protected BGBehaviorV1(BuildContext context)
        {
            this.context = context;

            IsPartial = true;
            Extends = "Unity.Behavior.Action";

            Add(new BGCodeGenClass.Attribute("Serializable"));
            Add(new BGCodeGenClass.Attribute("GeneratePropertyBag"));


            // protected override Status OnStart()
            Add(new BGCodeGenClass.Method("OnStart", "Status", OnStartMethod)
            {
                IsOverride = true,
                AccessLevel = BGCodeGenClass.AccessLevel.Protected
            });
        }

        protected void AddNodeDescription(BuildContext context)
        {
            Add(new BGCodeGenClass.Attribute("NodeDescription", '\"' + context.Category + '\"')
            {
                ParameterName2Value = new Dictionary<string, string>
                {
                    { "name", BGCodeGeneratorA.AsString($"[{context.NodeBase}] {context.NodeName}")},
                    { "description", BGCodeGeneratorA.AsString(context.Description) },
                    { "story", BGCodeGeneratorA.AsString("DB " + context.NodeBase + "." + context.NodeName)},
                    { "category", BGCodeGeneratorA.AsString(context.Category) },
                    { "id", BGCodeGeneratorA.AsString(BGBehaviorNodeDescription.CalculateId( string.IsNullOrEmpty(Package) ? ClassName : (Package +"." + ClassName)))},
                }
            });
        }

        public void OnStartMethod(BGCodeGenBuilder.BuilderI b)
        {
            OnStartMethodInternal(b);
            b.AppendLine("return Status.Success;");
        }

        public void AddVariableWithInclude(string name, string type)
        {
            AddVariable(IncludePrefix + name, "bool");
            AddVariable(name, type);
        }

        public BGCodeGenClass.Property AddVariable(string name, string type, int index = -1)
        {
            // [SerializeReference] public BlackboardVariable<int> intValue2;
            var property = new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = name,
                Type = $"BlackboardVariable<{type}>",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("SerializeReference")
                })
            };

            if (index < 0) Add(property);
            else Add(property, index);

            return property;
        }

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

                processor.BehaviorClass = this;
                processor.Field = field;
                processor.FieldName = nameProvider(field);
                action(processor);
            });
        }

        //======================================== Static

        //======================================== Abstract
        protected abstract void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b);

        //======================================== Processors
        public class FieldProcessor
        {
            public BGBehaviorV1 BehaviorClass;
            public BGField Field;
            public string FieldName;

            public virtual bool DoNoSupportSetter => false;

            public virtual string FieldType => BGCodeGeneratorA.GetValueType(Field.ValueType);

            public virtual void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("$.Value = $[$];", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
            }

            public virtual void AddSetValue(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("$[$] = $.Value;", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName, FieldName);
            }

            public virtual void AddField(BGAddonCodeGen addonCodeGen)
            {
                AddBaseFields(addonCodeGen);
                BehaviorClass.AddVariable(FieldName, FieldType);
            }

            protected void AddBaseFields(BGAddonCodeGen addonCodeGen)
            {
                BehaviorClass.Add(new BGExtensionClassesFieldProperty(Field, FieldName, addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));
                BehaviorClass.AddVariable(IncludePrefix + FieldName, "bool");
            }
        }

        public void CheckInclude(BGCodeGenBuilder.BuilderI b, string fieldName, Action trueAction)
        {
            b.AppendLine("if($.Value)", IncludePrefix + fieldName);
            using (b.Braces) trueAction();
        }

        public class FieldProcessorRelationSingle : FieldProcessor
        {
            public override string FieldType => "int";

            public override void AddField(BGAddonCodeGen addonCodeGen)
            {
                AddBaseFields(addonCodeGen);
                BehaviorClass.AddVariable(FieldName, "int");
            }

            public override void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                using (b.Braces)
                {
                    b.AppendLine("var ___e = $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
                    b.AppendLine("$.Value = ___e == null ? -1 : ___e.Index;", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName),
                        IndexVarName);
                }
            }

            public override void AddSetValue(BGCodeGenBuilder.BuilderI b)
            {
                var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);
                b.AppendLine("var ___eIndex = $.Value;", FieldName);
                b.AppendLine("if(___eIndex < 0) $[$] = null;", fieldPropertyName, IndexVarName);
                b.AppendLine("else");
                using (b.Braces)
                {
                    b.AppendLine("var rel = (BGRelationI) $;", fieldPropertyName);
                    b.AppendLine("var relMeta = rel.RelatedMeta;");
                    b.AppendLine("if(___eIndex >= relMeta.CountEntities) throw new Exception(\"Can not set relation value because the index to set (\" + ___eIndex + \") is out of range!\");");
                    b.AppendLine("$[$] = relMeta.GetEntity(___eIndex);", fieldPropertyName, IndexVarName);
                }
            }
        }

        public class FieldProcessorRelationMultiple : FieldProcessor
        {
            public override string FieldType => "List<int>";

            public override void AddField(BGAddonCodeGen addonCodeGen)
            {
                AddBaseFields(addonCodeGen);
                BehaviorClass.AddVariable(FieldName, "List<int>");
            }
            
            public override void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                using (b.Braces)
                {
                    b.AppendLine("var ___e = $[$];", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
                    b.AppendLine("$.Value = ___e == null || ___e.Count == 0 ? null : ___e.ConvertAll<int>(e => e.Index).ToList();", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName),
                        IndexVarName);
                }
            }
            public override void AddSetValue(BGCodeGenBuilder.BuilderI b)
            {
                var fieldPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName);
                b.AppendLine("var ___list = $.Value;", FieldName);
                b.AppendLine("if(___list == null || ___list.Count == 0) $[$] = null;", fieldPropertyName, IndexVarName);
                b.AppendLine("else");
                using (b.Braces)
                {
                    b.AppendLine("var result = new List<BGEntity>();");
                    b.AppendLine("var rel = (BGRelationI) $;", fieldPropertyName);
                    b.AppendLine("var relMeta = rel.RelatedMeta;");
                    b.AppendLine("var count = relMeta.CountEntities;");
                    b.AppendLine("foreach(var eIndex in ___list)");
                    using (b.Braces)
                    {
                        b.AppendLine(
                            "if(eIndex >= count || eIndex < 0) throw new Exception(\"Can not set relation value because the index to set (\"+eIndex+\") is out of range\");");
                        b.AppendLine("result.Add(relMeta.GetEntity(eIndex));");
                    }

                    b.AppendLine("$[$]=result;", fieldPropertyName, IndexVarName);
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

            public override void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("$.Value = ($) $[$];", FieldName, FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
            }

            public override void AddSetValue(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("$[$] = $.Value;", BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName, FieldName);
            }
        }

        public class FieldProcessorEnumList : FieldProcessor
        {
            public override string FieldType => BGCodeGeneratorA.GetListClass(EnumType);
            private string EnumType => BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumList)Field).EnumType);

            public override void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                b.Append("$.Value = ", FieldName);
                BGExtensionClassesFieldEnumList.BuildGetter(b, EnumType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
            }

            public override void AddSetValue(BGCodeGenBuilder.BuilderI b)
            {
                var enumTypeName = EnumType;
                b.AppendLine("var value = $.Value;", FieldName);
                BGExtensionClassesFieldEnumList.BuildSetter(b, enumTypeName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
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

            public override void AddGetValue(BGCodeGenBuilder.BuilderI b)
            {
                if (HasCustomType) b.AppendLine("$.Value = ($) $[$];", FieldName, FieldType, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
                else b.AppendLine("$.Value = $[$];", FieldName, BGExtensionClassesFieldProperty.GetFieldPropertyName(FieldName), IndexVarName);
            }
        }

        public abstract class BuildContext
        {
            public abstract string NodeBase { get; }
            public abstract string NodeName { get; }
            public abstract string Description { get; }
            public abstract string Category { get; }
            public abstract string Package { get; }
        }

        public interface CustomProcessorI
        {
            void Definition(BGBehaviorV1 bolt, BGCodeGenBuilder.BuilderI builderI);
            void Build(BGBehaviorV1 bolt);
        }
    }
}