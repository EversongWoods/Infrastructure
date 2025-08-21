/*
<copyright file="BGBehaviorGetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorGetByNameV1 : BGBehaviorGetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateByName();

        public BGBehaviorGetByNameV1(BuildContext context) : base(context)
        {
            
        }
    }
}