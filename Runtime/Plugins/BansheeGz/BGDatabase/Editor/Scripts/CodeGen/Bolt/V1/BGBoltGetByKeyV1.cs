/*
<copyright file="BGBoltGetByKeyV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltGetByKeyV1 : BGBoltMetaAV1
    {
        private const string EntityOutput = "_Entity";
        private const string EntitiesOutput = "_Entities";
        private const string GetEntityMethod = "__getEntity";
        private const string GetEntitiesMethod = "__getEntities";
        private readonly BGKey key;

        public BGBoltGetByKeyV1(BuildContext context, BGKey key) : base(context, "GetByKey" + key.Name)
        {
            this.key = key;
            key.ForEachField(field =>
            {
                AddInput(field.Name);
            });
            AddOutput(EntityOutput);
            AddOutput(EntitiesOutput);

            //key property
            Add(new BGExtensionClassesKey(key, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));
            var keyPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(key.Name);

            AddFlowMethod(GetEntityMethod, typeof(BGEntity).FullName, b =>
            {
                CheckFirstField(b, ClassName);
                if (key.CountFields == 1) b.AppendLine("return $.GetEntityByKey($);", keyPropertyName, FlowGetValue(GetFieldType(key.GetField(0)), key.GetField(0).Name));
                else
                {
                    BuildGetKeys(b);
                    b.AppendLine("return $.GetEntityByKey(_list.ToArray());", keyPropertyName);
                }
            });

            AddFlowMethod(GetEntitiesMethod, "List<" + typeof(BGEntity).FullName + ">", b =>
            {
                CheckFirstField(b, ClassName);
                if (key.CountFields == 1) b.AppendLine("return $.GetEntitiesByKey($);", keyPropertyName, FlowGetValue(GetFieldType(key.GetField(0)), key.GetField(0).Name));
                else
                {
                    BuildGetKeys(b);
                    b.AppendLine("return $.GetEntitiesByKey(_list.ToArray());", keyPropertyName);
                }
            });
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            key.ForEachField(field =>
            {
                NewInput(b, field.Name, GetFieldType(field));
            });
            NewOutput(b, EntityOutput, typeof(BGEntity).FullName, GetEntityMethod);
            NewOutput(b, EntitiesOutput, "List<" + typeof(BGEntity).FullName + ">", GetEntitiesMethod);

            key.ForEachField(field =>
            {
                Requirement(b, field.Name, EntityOutput);
                Requirement(b, field.Name, EntitiesOutput);
            });
        }

        private static string GetFieldType(BGField field)
        {
            if (field is BGFieldEnumI enumI) return BGCodeGeneratorA.GetTypeName(enumI.EnumType);
            return BGCodeGeneratorA.GetValueType(field.ValueType);
        }


        private void CheckFirstField(BGCodeGenBuilder.BuilderI b, string className)
        {
            b.AppendLine("if(!$.hasValidConnection) throw new Exception(\"$: Required field $ does not have a valid connection!\");", key.GetField(0).Name, "BGDatabase:" + className,
                key.GetField(0).Name);
        }

        private void BuildGetKeys(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("var _list = new  List<object>();");
            ProcessFieldKey(b, key, 0);
        }

        protected static void ProcessFieldKey(BGCodeGenBuilder.BuilderI b, BGKey key, int index)
        {
            if (key.CountFields <= index) return;
            var field = key.GetField(index);
            b.AppendLine("if($.hasValidConnection)", field.Name);
            using (b.Braces)
            {
                b.AppendLine("_list.Add($);", FlowGetValue(GetFieldType(field), field.Name));
                ProcessFieldKey(b, key, index + 1);
            }
        }
    }
}