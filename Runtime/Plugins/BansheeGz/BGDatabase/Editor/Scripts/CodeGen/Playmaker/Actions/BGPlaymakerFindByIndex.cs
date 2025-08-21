/*
<copyright file="BGPlaymakerFindByIndex.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerFindByIndex : BGPlaymakerActionA
    {
        private const string ResultListVar = "_ResultIndexes";

        //================================================================================================
        //                                              Static
        //================================================================================================

        protected BGIndex index;

        static BGPlaymakerFindByIndex()
        {
        }

        // public enum VariableType
        // {
        //     Unknown = -1, // 0xFFFFFFFF
        //     Float = 0,
        //     Int = 1,
        //     Bool = 2,
        //     GameObject = 3,
        //     String = 4,
        //     Vector2 = 5,
        //     Vector3 = 6,
        //     Color = 7,
        //     Rect = 8,
        //     Material = 9,
        //     Texture = 10, // 0x0000000A
        //     Quaternion = 11, // 0x0000000B
        //     Object = 12, // 0x0000000C
        //     Array = 13, // 0x0000000D
        //     Enum = 14, // 0x0000000E
        // }

        // internal enum BGIndexTypeEnum
        // {
        //     Bool,
        //     Byte,
        //     Decimal,
        //     Int,
        //     Long,
        //     Short,
        //     String,
        //     Float,
        //     Double,
        // }
        private static readonly Dictionary<Type, string> FieldValueType2PlaymakerVariableType = new Dictionary<Type, string>()
        {
            { typeof(bool), "FsmBool" },
            { typeof(int), "FsmInt" },
            { typeof(float), "FsmFloat" },
            { typeof(string), "FsmString" },
        };

        public static bool IsSupported(BGIndex index)
        {
            if (index.Field == null) return false;
            return FieldValueType2PlaymakerVariableType.ContainsKey(index.Field.ValueType);
        }

        //================================================================================================
        //                                              abstract
        //================================================================================================

        public BGPlaymakerFindByIndex(BGPlaymakerActionsGenerator generator, BGIndex index) : base(generator)
        {
            ClassName = generator.GetMetaClass(index.Meta) + "FindByIndex" + index.Name;
            this.index = index;
            IsPartial = true;
            Extends = "FsmStateAction";
            AddActionCategoryWithTooltip("\"Find list of entities  by index value range\"");

            //meta & index properties 
            Add(new BGExtensionClassesMetaProperty(index.Meta, generator.addonCodeGen, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));
            Add(new BGExtensionClassesIndex(index, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));
            BGPlaymakerActionWithFields.AddNotFoundEvent(this);

            //fields
            Add(GetFieldField(index.Field, "From"));
            Add(GetFieldField(index.Field, "To"));
            var field = new Property
            {
                VariableName = "FromInclusive",
                Type = "FsmBool",
                IsPublic = true
            };
            field.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", $"\"Should low value be included (true) or excluded (false)\""));
            Add(field);
            field = new Property
            {
                VariableName = "ToInclusive",
                Type = "FsmBool",
                IsPublic = true
            };
            field.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", $"\"Should upper value be included (true) or excluded (false)\""));
            Add(field);

            //result properties
            var resultIndexesProperty = new Property
            {
                VariableName = ResultListVar,
                Type = "FsmArray",
                IsPublic = true
            };
            resultIndexesProperty.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", "\"Result entities indexes\""));
            resultIndexesProperty.Attributes.Add(new Attribute("ArrayEditor", "VariableType.Int"));
            resultIndexesProperty.Attributes.Add(new Attribute("UIHint", "UIHint.Variable"));
            Add(resultIndexesProperty);


            //reset
            Add(new Method("Reset", "void", b =>
            {
                b.AppendLine("$=null;", "From");
                b.AppendLine("$=null;", "To");
                b.AppendLine("$=null;", "FromInclusive");
                b.AppendLine("$=null;", "ToInclusive");
                b.AppendLine("$=null;", ResultListVar);
            }) { IsOverride = true });

            //result
            Add(new Method("SetResult", "void", b =>
            {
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

                b.AppendLine("if(result == null || result.Count==0) ");
                using (b.Braces)
                {
                    BGPlaymakerActionWithFields.FireNotFoundEvent(b);
                }
            }, new[] { new MethodArg("result", "List<BGEntity>")}));

            //onEnter
            Add(new Method("OnEnter", "void", b =>
            {
                b.AppendLine("if(!$.IsNone)", ResultListVar);
                using (b.Braces)
                {
                    var indexProperty = BGExtensionClassesFieldProperty.GetFieldPropertyName(index.Name);
                    b.AppendLine("var result = $.FindEntitiesByIndex(new BGIndexOperatorBetween<$>($,$,$,$));",
                        indexProperty, index.Field.ValueType.FullName, "From.Value", "To.Value", "FromInclusive.Value", "ToInclusive.Value");
                    b.AppendLine("SetResult(result);");
                }

                b.AppendLine("Finish();");
            }) { IsOverride = true });
        }


        private Property GetFieldField(BGField field, string name)
        {
            FieldValueType2PlaymakerVariableType.TryGetValue(field.ValueType, out var playmakerType);
            var result = new Property
            {
                VariableName = name,
                Type = playmakerType,
                IsPublic = true
            };
            result.Attributes.Add(new Attribute("HutongGames.PlayMaker.Tooltip", $"\"{name} value for [" + field.Name + "] field\""));

            return result;
        }
    }
}