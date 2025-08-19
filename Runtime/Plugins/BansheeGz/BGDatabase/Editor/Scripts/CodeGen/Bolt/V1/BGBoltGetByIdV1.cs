/*
<copyright file="BGBoltGetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltGetByIdV1 : BGBoltGetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateById();

        public BGBoltGetByIdV1(BuildContext context) : base(context, "GetById") => AddOutput(IndexFieldName);

        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b) => NewOutputWithRequirement(b, IndexFieldName, "int", BGBoltLocatorV1.GetIndexMethod, Locator.FieldName);
    }
}