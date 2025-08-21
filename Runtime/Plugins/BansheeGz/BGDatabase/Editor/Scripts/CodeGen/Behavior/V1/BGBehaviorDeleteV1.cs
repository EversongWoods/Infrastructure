/*
<copyright file="BGBehaviorDeleteV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorDeleteV1 : BGBehaviorMetaAV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateByIndex();
        public BGBehaviorDeleteV1(BuildContext context) : base(context)
        {
        }

        protected override void OnStartMethodInternal(BGCodeGenBuilder.BuilderI b)
        {
            Locator.EnsureEntityIndex(b);
            b.AppendLine("$.GetEntity($).Delete();", BGExtensionClassesMeta.MetaPropertyName, IndexVarName);        }

    }
}