/*
<copyright file="BGBehaviorGetterV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBehaviorGetterV1 : BGBehaviorMetaAV1
    {
        protected BGBehaviorGetterV1(BuildContext context) : base(context)
        {
            ForEachField(processor => processor.AddField(context.AddonCodeGen));
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            Locator?.EnsureEntityIndex(b);
            base.OnStartMethodInternal(b);
            ForEachField(processor => CheckInclude(b, processor.FieldName, () => processor.AddGetValue(b)));
        }
    }
}