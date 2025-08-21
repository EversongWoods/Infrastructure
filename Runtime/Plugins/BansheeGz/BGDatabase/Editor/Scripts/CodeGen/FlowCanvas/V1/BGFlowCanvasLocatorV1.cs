/*
<copyright file="BGFlowCanvasLocatorV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFlowCanvasLocatorV1
    {
        public const string GetIndexMethod = "GetIndex";

        public abstract string FieldName { get; }
        public abstract string FieldType { get; }

        public abstract void AddGetIndexMethod(BGFlowCanvasV1 builder);

        public abstract void ExistMethod(BGCodeGenBuilder.BuilderI builderI);

        public string FunctionWithKeyParameter(string methodName)
        {
            return BGUtil.Format("() => $($)", methodName, FieldName);
        }


        public abstract BGCodeGenClass.Method AddMethodWithKeyParameter(BGFlowCanvasV1 builder, string name, string returnType, Action<BGCodeGenBuilder.BuilderI> body);
        public abstract string KeyParameterToIndex();

        public class LocateById : BGFlowCanvasLocatorV1
        {
            private const string IdVar = "_idVar";
            public override string FieldName => BGFlowCanvasV1.IdFieldName;

            public override string FieldType => "string";

            public override void AddGetIndexMethod(BGFlowCanvasV1 builder)
            {
                var lastIndexVar = "_lastIndex";
                var lastIdVar = "_lastId";
                builder.Add(new BGCodeGenClass.Property
                {
                    VariableName = lastIndexVar,
                    Type = "int",
                    VariableValue = "-1"
                    /*
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("DoNotSerialize"),
                    })
                */
                });
                builder.Add(new BGCodeGenClass.Property
                {
                    VariableName = lastIdVar,
                    Type = "BGId",
                    VariableValue = "BGId.NewId"
                    /*
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("DoNotSerialize"),
                    })
                */
                });

                AddMethodWithKeyParameter(builder, GetIndexMethod, "int", b =>
                {
                    b.AppendLine("BGEntity e;");
                    b.AppendLine("var id = BGId.Parse($.value);", IdVar);
                    b.AppendLine("if (id.IsEmpty) throw new Exception(\"required Id parameter is not set or invalid!\");");
                    b.AppendLine("if ($ >= 0 && id == $ && $ < $.CountEntities)", lastIndexVar, lastIdVar, lastIndexVar, BGExtensionClassesMeta.MetaPropertyName);
                    using (b.Braces)
                    {
                        b.AppendLine("e = $.GetEntity($);", BGExtensionClassesMeta.MetaPropertyName, lastIndexVar);
                        b.AppendLine("if (e.Id == id) return $;", lastIndexVar);
                    }

                    b.AppendLine("e = $.GetEntity(id);", BGExtensionClassesMeta.MetaPropertyName);
                    b.AppendLine("if (e == null) throw new Exception(\"Can not find entity with id=\" + id + \"!\");");
                    b.AppendLine("_lastIndex = e.Index;");
                    b.AppendLine("_lastId = id;");
                    b.AppendLine("return _lastIndex;");
                });
            }

            public override void ExistMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var id = BGId.Parse($.value);", IdVar);
                b.AppendLine("if (id.IsEmpty) return false;");
                b.AppendLine("var e = $.GetEntity(id);", BGExtensionClassesMeta.MetaPropertyName);
                b.AppendLine("return e != null;");
            }

            public override BGCodeGenClass.Method AddMethodWithKeyParameter(BGFlowCanvasV1 builder, string name, string returnType, Action<BGCodeGenBuilder.BuilderI> body)
            {
                var method = new BGCodeGenClass.Method(name, returnType, body, new BGCodeGenClass.MethodArg(IdVar, "ValueInput<string>"));
                builder.Add(method);
                return method;
            }

            public override string KeyParameterToIndex()
            {
                return BGUtil.Format("$($)", GetIndexMethod, IdVar);
            }
        }

        public class LocateByIndex : BGFlowCanvasLocatorV1
        {
            private const string IndexVar = "_indexVar";

            public override string FieldName => BGFlowCanvasV1.IndexFieldName;

            public override string FieldType => "int";

            public override void AddGetIndexMethod(BGFlowCanvasV1 builder)
            {
                AddMethodWithKeyParameter(builder, GetIndexMethod, "int", b =>
                {
                    b.AppendLine("var index = $;", KeyParameterToIndex());
                    b.AppendLine("if (index < 0 || index >= $.CountEntities) " +
                                 "throw new Exception(\"Can not find entity by index: index is out of range! " +
                                 "Valid range is (0, \"+($.CountEntities-1)+\"), index value is\" + index);", BGExtensionClassesMeta.MetaPropertyName, BGExtensionClassesMeta.MetaPropertyName);
                    b.AppendLine("return index;", FieldName);
                });
            }

            public override void ExistMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var index = $.value;", IndexVar);
                b.AppendLine("return index>=0 && index<$.CountEntities;", BGExtensionClassesMeta.MetaPropertyName);
            }

            public override BGCodeGenClass.Method AddMethodWithKeyParameter(BGFlowCanvasV1 builder, string name, string returnType, Action<BGCodeGenBuilder.BuilderI> body)
            {
                var method = new BGCodeGenClass.Method(name, returnType, body, new BGCodeGenClass.MethodArg(IndexVar, "ValueInput<int>"));
                builder.Add(method);
                return method;
            }

            public override string KeyParameterToIndex()
            {
                return BGUtil.Format("$.value", IndexVar);
            }
        }

        public class LocateByName : BGFlowCanvasLocatorV1
        {
            private const string NameVar = "_nameVar";

            public override string FieldName => BGFlowCanvasV1.NameFieldName;

            public override string FieldType => "string";

            public override void AddGetIndexMethod(BGFlowCanvasV1 builder)
            {
                AddMethodWithKeyParameter(builder, GetIndexMethod, "int", b =>
                {
                    b.AppendLine("var name = $.value;", NameVar);
                    b.AppendLine("var e = $.GetEntity(name);", BGExtensionClassesMeta.MetaPropertyName);
                    b.AppendLine("if (e == null) throw new Exception(\"Can not find entity with name=\" + name + \"!\");");
                    b.AppendLine("return e.Index;");
                });
            }

            public override void ExistMethod(BGCodeGenBuilder.BuilderI b)
            {
                b.AppendLine("var name = $;", KeyParameterToIndex());
                b.AppendLine("var e = $.GetEntity(name);", BGExtensionClassesMeta.MetaPropertyName);
                b.AppendLine("return e!=null;");
            }

            public override BGCodeGenClass.Method AddMethodWithKeyParameter(BGFlowCanvasV1 builder, string name, string returnType, Action<BGCodeGenBuilder.BuilderI> body)
            {
                var method = new BGCodeGenClass.Method(name, returnType, body, new BGCodeGenClass.MethodArg(NameVar, "ValueInput<string>"));
                builder.Add(method);
                return method;
            }

            public override string KeyParameterToIndex()
            {
                return BGUtil.Format("$($)", GetIndexMethod, NameVar);
            }
        }
    }
}