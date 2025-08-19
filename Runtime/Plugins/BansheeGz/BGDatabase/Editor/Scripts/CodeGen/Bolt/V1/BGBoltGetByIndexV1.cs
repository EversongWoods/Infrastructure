/*
<copyright file="BGBoltGetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltGetByIndexV1 : BGBoltGetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateByIndex();

        public BGBoltGetByIndexV1(BuildContext context) : base(context, "GetByIndex")
        {
            AddOutput(IdFieldName);
            AddGetIdMethod();
        }

        protected override void AdditionalDefinitionMethod(BGCodeGenBuilder.BuilderI b) => NewOutputWithRequirement(b, IdFieldName, "string", GetIdMethod, Locator.FieldName);
    }
}