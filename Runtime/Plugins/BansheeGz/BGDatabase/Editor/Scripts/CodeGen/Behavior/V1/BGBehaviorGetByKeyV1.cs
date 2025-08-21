/*
<copyright file="BGBehaviorGetByKeyV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorGetByKeyV1 : BGBehaviorMetaAV1
    {
        private readonly BGKey key;

        public BGBehaviorGetByKeyV1(BuildContext context, BGKey key) : base(context)
        {
            this.key = key;
            key.ForEachField(field => AddVariable(field.Name, GetFieldType(field)));

            //key property
            Add(new BGExtensionClassesKey(key, BGAddonCodeGen.InitializationStrategyEnum.OnDemand));

            AddVariableWithInclude("Result", "int");
            AddVariableWithInclude("ResultList", "List<int>");
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            var keyPropertyName = BGExtensionClassesFieldProperty.GetFieldPropertyName(key.Name);
            CheckInclude(b, "Result", () =>
            {
                BuildGetKeys(b);
                b.AppendLine("var val = $.GetEntityByKey(_list.ToArray());", keyPropertyName );
                b.AppendLine("Result.Value = val == null ? -1 : val.Index;");
            });
            CheckInclude(b, "ResultList", () =>
            {
                BuildGetKeys(b);
                b.AppendLine("var val = $.GetEntitiesByKey(_list.ToArray());", keyPropertyName);
                b.AppendLine("ResultList.Value = val == null || val.Count == 0 ? null : val.ConvertAll<int>(e=>e.Index).ToList();");
            });
        }

        private static string GetFieldType(BGField field)
        {
            if (field is BGFieldEnumI enumI) return BGCodeGeneratorA.GetTypeName(enumI.EnumType);
            return BGCodeGeneratorA.GetValueType(field.ValueType);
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
            b.AppendLine("_list.Add($.Value);", field.Name);
            ProcessFieldKey(b, key, index + 1);

        }
    }
}