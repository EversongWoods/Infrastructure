/*
<copyright file="BGBoltSetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltSetByIndexV1 : BGBoltSetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateByIndex();


        public BGBoltSetByIndexV1(BuildContext context) : base(context, "SetByIndex")
        {
        }
    }
}