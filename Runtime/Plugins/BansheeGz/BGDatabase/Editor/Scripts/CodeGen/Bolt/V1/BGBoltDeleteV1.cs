/*
<copyright file="BGBoltDeleteV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGBoltDeleteV1 : BGBoltMetaAV1
    {
        public BGBoltDeleteV1(BuildContext context) : base(context, "Delete")
        {
        }

        public override Action<BGCodeGenBuilder.BuilderI> EnterMethod => Enter;

        private void Enter(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("var index = $(flow);", BGBoltLocatorV1.GetIndexMethod);
            b.AppendLine("$.GetEntity(index).Delete();", BGExtensionClassesMeta.MetaPropertyName);
        }

        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateByIndex();
    }
}