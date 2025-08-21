/*
<copyright file="BGBehaviorGetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorGetByIdV1 : BGBehaviorGetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateById();

        public BGBehaviorGetByIdV1(BuildContext context) : base(context)
        {
        }
    }
}