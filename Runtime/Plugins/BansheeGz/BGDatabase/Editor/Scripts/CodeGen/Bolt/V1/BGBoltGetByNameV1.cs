/*
<copyright file="BGBoltGetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltGetByNameV1 : BGBoltGetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateByName();

        public BGBoltGetByNameV1(BuildContext context) : base(context, "GetByName")
        {
            AddOutput(IdFieldName);
            AddOutput(IndexFieldName);
            AddGetIdMethod();
        }

        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b)
        {
            NewOutputWithRequirement(b, IndexFieldName, "int", BGBoltLocatorV1.GetIndexMethod, Locator.FieldName);
            NewOutputWithRequirement(b, IdFieldName, "string", GetIdMethod, Locator.FieldName);
        }
    }
}