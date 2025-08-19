/*
<copyright file="BGBoltViewSetV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGBoltViewSetV1 : BGBoltViewAV1
    {
        public override Action<BGCodeGenBuilder.BuilderI> EnterMethod => Enter;

        public BGBoltViewSetV1(BuildContext context) : base(context)
        {
            ClassName = context.ClassNameProvider(context.View.Name) + "_Set";

            IterateFields(field => AddInput(field.Name));
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            IterateFields(field => NewInput(b, field.Name, field.ValueType.FullName));
        }

        private void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine($"var entity = {GetEntity};");
            IterateFields(field => b.AppendLine($"if({field.Name}.hasValidConnection) entity.Set<{field.ValueType.FullName}>(\"{field.Name}\", flow.GetValue<{field.ValueType.FullName}>({field.Name}));"));
        }

        private void IterateFields(Action<BGField> action) => view.DelegateMeta.ForEachField(action, field => !field.ReadonlyFinal);
    }
}