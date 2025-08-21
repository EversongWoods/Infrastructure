using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlaymakerActionWithFields : BGPlaymakerActionA
    {
        public const string VarId = "as_dfa_fghsafa475_fasdfr3wetjr_id";
        public const string VarIndex = "as_dfa_fghsafa475_fasdfr3wetjr_index";
        private const string NotFoundEventName = "_NotFoundEvent";

        public const string IndexFieldName = "_Index";
        private const string IdFieldName = "_Id";
      
        
        protected bool UseCodeGenAddon => generator.UseCodeGenAddon;
        internal bool UsedWithCodeGenAddonOptimization(BGField field) => generator.UseCodeGenAddonOptimization(field);

        protected BGPlaymakerActionWithFields(BGMetaEntity meta,
            string className, 
            string tooltip,
            Action<BGCodeGenClass> beforeAddingFields,
            Action<BGCodeGenBuilder.BuilderI> reset,
            string beforeReset, 
            string afterReset,
            BGPlaymakerRegistry.CustomPlaymakerProcessor customProcessor,
            bool forSet,
            BGPlaymakerActionsGenerator generator
        )  : base(generator)
        {
            ClassName = className;
            IsPartial = true;
            Extends = "FsmStateAction";
            
            AddActionCategoryWithTooltip("\"" + tooltip + "\"");

            Add(new BGExtensionClassesMetaProperty(meta, generator.addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            //meta fields properties 
            ForEachField(meta,
                (field, playmakerType) => Add(new BGExtensionClassesFieldProperty(field, generator.GetFieldName(field), generator.addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand)
                    { ProperyName = GetFieldPropertyName(generator.GetFieldName(field)) }), forSet);

            beforeAddingFields?.Invoke(this);

            ForEachField(meta, (field, playmakerType) =>
            {
                var property = new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = generator.GetFieldName(field),
                    Type = playmakerType.Name
                };
                if (!forSet) property.Attributes = new List<BGCodeGenClass.Attribute>(new[] { new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable") });
                playmakerType.customPropertyProcessor?.Invoke(generator, field, property);
                if (playmakerType.castIsNeeded) property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + playmakerType.Type.FullName + ")"));
                Add(property);
            }, forSet);

            customProcessor?.Created(this);


            Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, beforeReset);

                if (!forSet)
                {
                    b.AppendLine("$ = null;", IdFieldName);
                    b.AppendLine("$ = null;", IndexFieldName);
                }

                reset?.Invoke(b);

                ForEachField(meta, (field, playmakerType) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    if (forSet) b.AppendLine("$ = new ${UseVariable = true};", fieldName, playmakerType.Name);
                    else b.AppendLine("$ = null;", fieldName);
                }, forSet);

                customProcessor?.Reset(b);

                AppendNotNull(b, afterReset);
            }) { IsOverride = true });
        }

        //================================================================================================
        //                                              Utils
        //================================================================================================
        private static void ForEachField(BGMetaEntity meta, Action<BGField, BGPlaymakerRegistry.PlaymakerType> action, bool forSet)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                if (forSet && (field.ReadonlyFinal || playmakerType.isReadonly)) return;
                action(field, playmakerType);
            });
        }

        private static void ForEachField(BGMetaEntity meta, Action<BGField, BGPlaymakerRegistry.PlaymakerType> action)
        {
            meta.ForEachField(field =>
            {
                var fieldType = BGReplacementUtils.GetFieldType(field);
                var playmakerType = BGPlaymakerRegistry.GetPlaymakerType(meta, field, fieldType);

                if (playmakerType == null) return;
                if (playmakerType.SupportedFields != null && !playmakerType.SupportedFields.Contains(fieldType)) return;
                action(field, playmakerType);
            });
        }


        protected void GetFields(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                var fieldName = generator.GetFieldName(field);
                b.AppendLine("if(!$.IsNone)", fieldName);
                using (b.Braces)
                {
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    if (playmakerType.customGetter != null) playmakerType.customGetter(generator, field, playmakerType, b);
                    else if (UsedWithCodeGenAddonOptimization(field)) b.AppendLine("$.Value = entity.$;", fieldName, generator.addonCodeGen.GetFieldName(field.Name));
                    else b.AppendLine("$.Value = $[$];", fieldName, metaFieldName, VarIndex);
                }
            });
        }

        protected void SetFields(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                var fieldName = generator.GetFieldName(field);
                var metaFieldName = GetFieldPropertyName(fieldName);
                b.AppendLine("if(!$.IsNone)", fieldName);
                using (b.Braces)
                {
                    if (playmakerType.customSetter != null) playmakerType.customSetter(generator, field, playmakerType, b);
                    else
                    {
                        if (playmakerType.castIsNeeded) b.AppendLine("$[$] = ($) $.Value;", metaFieldName, VarIndex, playmakerType.Type.FullName, fieldName);
                        else if (UsedWithCodeGenAddonOptimization(field)) b.AppendLine("entity.$ = $.Value;", generator.addonCodeGen.GetFieldName(field.Name), fieldName);
                        else b.AppendLine("$[$] = $.Value;", metaFieldName, VarIndex, fieldName);
                    }
                }
            }, true);
        }

        public static void FireNotFoundEvent(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("Fsm.Event($);", NotFoundEventName);
        }
        protected static void AddAdditionalIndexField(BGCodeGenClass builder)
        {
            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = IndexFieldName,
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                })
            });
        }
        
        protected static void GetAdditionalIndexField(BGCodeGenBuilder.BuilderI builder, string value)
        {
            builder.AppendLine("if(!$.IsNone)", IndexFieldName);
            using (builder.Braces)
            {
                builder.AppendLine("$.Value = $;", IndexFieldName, value);
            }
        }

        protected static void AddAdditionalIdField(BGCodeGenClass builder)
        {
            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = IdFieldName,
                Type = "FsmString",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity id\"")
                })
            });
        }

        protected static void GetAdditionalIdField(BGCodeGenBuilder.BuilderI builder)
        {
            builder.AppendLine("if(!$.IsNone)", IdFieldName);
            using (builder.Braces)
            {
                builder.AppendLine("$.Value = entity.Id.ToString();", IdFieldName);
            }
        }

        protected static void GetAdditionalIdFieldUsingMeta(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("if(!$.IsNone)", IdFieldName);
            using (b.Braces)
            {
                b.AppendLine("$.Value = $.GetEntity($).Id.ToString();", IdFieldName, BGExtensionClassesMeta.MetaPropertyName, VarIndex);
            }
        }
        public static void AddNotFoundEvent(BGCodeGenClass b)
        {
            b.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = NotFoundEventName,
                Type = "FsmEvent",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Event is fired if entity was not found\"")
                })
            });
        }
        //================================================================================================
        //                                              Helper methods
        //================================================================================================

        public static string GetFieldPropertyName(string fieldName) => "__generatedField__" + BGExtensionClassesFieldProperty.GetFieldPropertyName(fieldName);

    }
}