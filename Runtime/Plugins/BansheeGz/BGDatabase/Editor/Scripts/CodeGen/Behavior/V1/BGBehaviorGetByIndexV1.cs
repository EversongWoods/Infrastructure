/*
<copyright file="BGBehaviorGetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorGetByIndexV1 : BGBehaviorGetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateByIndex();

        public BGBehaviorGetByIndexV1(BuildContext context) : base(context)
        {
        }
    }
}