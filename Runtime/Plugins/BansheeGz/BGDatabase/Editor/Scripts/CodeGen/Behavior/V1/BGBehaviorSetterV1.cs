/*
<copyright file="BGBehaviorSetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBehaviorSetterV1 : BGBehaviorMetaAV1
    {
        protected BGBehaviorSetterV1(BuildContext context) : base(context)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen), true);
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            Locator?.EnsureEntityIndex(b);
            base.OnStartMethodInternal(b);
            ForEachField(processor => CheckInclude(b, processor.FieldName, () => processor.AddSetValue(b)), true);
        }

    }
}