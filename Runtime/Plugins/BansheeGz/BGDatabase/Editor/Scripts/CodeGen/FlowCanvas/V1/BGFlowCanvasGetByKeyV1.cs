/*
<copyright file="BGFlowCanvasGetByKeyV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasGetByKeyV1 : BGFlowCanvasMetaAV1
    {
        private const string EntityOutput = "_Entity";
        private const string EntitiesOutput = "_Entities";
        private const string GetEntityMethod = "__getEntity";
        private const string GetEntitiesMethod = "__getEntities";
        private readonly BGKey key;

        public BGFlowCanvasGetByKeyV1(BuildContext context, BGKey key) : base(context, "GetByKey" + key.Name)
        {
            this.key = key;
            Add(new BGExtensionClassesKey(key, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            /*
key.ForEachField(field =>
{
    AddInput(builder, field.Name);
});
*/
            // AddOutput(builder, EntityOutput);
            // AddOutput(builder, EntitiesOutput);

            //key property


            /*
var keyPropertyName = BGExtensionClassesFieldMeta.GetFieldPropertyName(key.Name);

builder.Add(new BGCodeGenClass.Method(GetEntityMethod, typeof(BGEntity).FullName, b =>
{
    CheckFirstField(b, builder.ClassName);
    if (key.CountFields == 1)
    {
        b.AppendLine("return $.GetEntityByKey($);", keyPropertyName, FlowGetValue(GetFieldType(key.GetField(0)), key.GetField(0).Name));
    }
    else
    {
        BuildGetKeys(builder);
        b.AppendLine("return $.GetEntityByKey(_list.ToArray());", keyPropertyName);
    }
}));

builder.Add(new BGCodeGenClass.Method(GetEntitiesMethod, "List<" + typeof(BGEntity).FullName + ">", b =>
{
    CheckFirstField(b, builder.ClassName);
    if (key.CountFields == 1)
    {
        b.AppendLine("return $.GetEntitiesByKey($);", keyPropertyName, FlowGetValue(GetFieldType(key.GetField(0)), key.GetField(0).Name));
    }
    else
    {
        BuildGetKeys(builder);
        b.AppendLine("return $.GetEntitiesByKey(_list.ToArray());", keyPropertyName);
    }
}));
*/
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);

            key.ForEachField(field =>
            {
                NewInput(b, field.Name, GetFieldType(field));
            });

            var keyPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(key.Name);
            if (key.CountFields == 1)
            {
                b.AppendLine("ValueHandler<BGEntity> $ = () =>", GetEntityMethod);
                using (b.Braces)
                {
                    b.AppendLine("return $.GetEntityByKey($.value);", keyPropertyName, key.GetField(0).Name);
                }

                b.AppendLine(";");

                b.AppendLine("ValueHandler<List<BGEntity>> $ = () =>", GetEntitiesMethod);
                using (b.Braces)
                {
                    b.AppendLine("return $.GetEntitiesByKey($.value);", keyPropertyName, key.GetField(0).Name);
                }

                b.AppendLine(";");
            }
            else
            {
                b.AppendLine("ValueHandler<BGEntity> $ = () =>", GetEntityMethod);
                using (b.Braces)
                {
                    b.AppendLine("var _list = new  List<object>();");
                    ProcessFieldKey(b, key, 0);
                    b.AppendLine("return $.GetEntityByKey(_list.ToArray());", keyPropertyName);
                }

                b.AppendLine(";");

                b.AppendLine("ValueHandler<List<BGEntity>> $ = () =>", GetEntitiesMethod);
                using (b.Braces)
                {
                    b.AppendLine("var _list = new  List<object>();");
                    ProcessFieldKey(b, key, 0);
                    b.AppendLine("return $.GetEntitiesByKey(_list.ToArray());", keyPropertyName);
                }

                b.AppendLine(";");
            }

            NewOutput(b, EntityOutput, typeof(BGEntity).FullName, GetEntityMethod);
            NewOutput(b, EntitiesOutput, "List<" + typeof(BGEntity).FullName + ">", GetEntitiesMethod);
        }

        private static string GetFieldType(BGField field)
        {
            if (field is BGFieldEnumI enumI) return BGCodeGeneratorA.GetTypeName(enumI.EnumType);
            return BGCodeGeneratorA.GetValueType(field.ValueType);
        }


        /*
        private void CheckFirstField(BGCodeGenClass.BuilderI b, string className)
        {
            b.AppendLine("if(!$.hasValidConnection) throw new Exception(\"$: Required field $ does not have a valid connection!\");",  key.GetField(0).Name, "BGDatabase:" + className, key.GetField(0).Name);
        }
        */

        protected static void ProcessFieldKey(BGCodeGenBuilder.BuilderI b, BGKey key, int index)
        {
            if (key.CountFields <= index) return;
            var field = key.GetField(index);
            b.AppendLine("if($.isConnected)", field.Name);
            using (b.Braces)
            {
                b.AppendLine("_list.Add($.value);", field.Name);
                ProcessFieldKey(b, key, index + 1);
            }
        }
    }
}