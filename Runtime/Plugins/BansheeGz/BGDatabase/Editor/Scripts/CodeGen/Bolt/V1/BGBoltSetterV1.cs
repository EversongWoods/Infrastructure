/*
<copyright file="BGBoltSetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBoltSetterV1 : BGBoltMetaAV1
    {
        protected BGBoltSetterV1(BuildContext context, string postClassName) : base(context, postClassName)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen), true);

            ForEachField(processor => processor.AddInput(), true);
        }

        public override Action<BGCodeGenBuilder.BuilderI> EnterMethod => Enter;

        protected virtual void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("var index = $(flow);", BGBoltLocatorV1.GetIndexMethod);
            ForEachField(processor => processor.AddSetterMethod(b), true);
        }

        protected override void DefinitionMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            base.DefinitionMethodInternal(b);
            ForEachField(processor => processor.NewInput(b), true);
        }

    }
}